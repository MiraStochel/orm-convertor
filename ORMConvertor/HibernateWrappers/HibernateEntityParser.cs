using AbstractWrappers;
using JakartaPersistence;
using JavaEntityParsing;

namespace HibernateWrappers;

/// <summary>
/// Reads a Hibernate entity: the shared JPA reading plus Hibernate's own annotations - the
/// third hook of decision 076. @Nationalized has a place in the model (the unicode facet
/// of decision 019); every other org.hibernate.annotations annotation - @Formula,
/// @NaturalId, @JdbcTypeCode, @ColumnDefault, @Type - has none and is reported as
/// dropped, as it would be between NHibernate and EF Core. Of those, the ones that leave
/// rows out of what the entity or a collection reads - @SQLRestriction, @SoftDelete, @Filter
/// and @Filters, and @TenantId on an attribute - are also kept as a fact for the queries
/// (decision 225). @JdbcType(LocalTimeJdbcType.class), which the builder writes on a time of
/// day, is read without a record (decision 236).
/// </summary>
public sealed class HibernateEntityParser(AbstractEntityBuilder entityBuilder, JpaReadingContext context)
    : JpaEntityParser(entityBuilder, context, new HibernateAnnotationReader());

public sealed class HibernateAnnotationReader : JpaAnnotationReader
{
    protected override bool ReadVendorAnnotation(JavaAnnotation annotation, JpaEntityFacts? entity, JpaAttributeFacts? attribute)
    {
        if (attribute is not null && annotation.SimpleName == "Nationalized"
            && (annotation.Qualifier is null || annotation.Qualifier == HibernateDescriptor.Profile.VendorAnnotationPackage))
        {
            attribute.Nationalized = true;
            return true;
        }

        // @Formula reads the attribute from a SQL expression in place of a column: the
        // attribute has no column the model could name and leaves it like a member of an
        // excluded construct, with the one loss that says so (decisions 177 and 230).
        if (attribute is not null && annotation.SimpleName == "Formula"
            && (annotation.Qualifier is null || annotation.Qualifier == HibernateDescriptor.Profile.VendorAnnotationPackage))
        {
            attribute.ExcludedConstruct ??= $"{Spelling(annotation)}, a SQL expression in place of a column";
            return true;
        }

        // A restriction of the rows (decision 225): @SQLRestriction and @SoftDelete leave rows
        // out of every query over the entity or through the collection, @Filter once a session
        // enables it (RowRestrictionClaimsTest of the Java suite). None is carried: the
        // annotation stays unread, with its loss, and the fact goes to the queries.
        if (RowRestrictions.Contains(annotation.SimpleName)
            && (annotation.Qualifier is null || annotation.Qualifier == HibernateDescriptor.Profile.VendorAnnotationPackage))
        {
            var filter = annotation.SimpleName is "Filter" or "Filters"
                ? $"{Spelling(annotation)}, which applies whenever a session enables it"
                : Spelling(annotation);

            if (entity is not null)
            {
                entity.RowFilter ??= filter;
            }

            // A collection is restricted by @SQLRestriction and by a filter; @SoftDelete on an
            // attribute is about a collection table, which the model does not carry at all.
            if (attribute is not null && annotation.SimpleName != "SoftDelete")
            {
                attribute.RowFilter ??= filter;
            }
        }

        // The tenant (decision 225): a query over an entity with a @TenantId attribute - at the
        // root and in an entity join - reads the rows of the tenant the consumer's resolver
        // names and of no other, and without a tenant no session opens (TenantIdClaimsTest of
        // the Java suite). The annotation stands on an attribute and filters its entity.
        if (attribute is not null && annotation.SimpleName == "TenantId"
            && (annotation.Qualifier is null || annotation.Qualifier == HibernateDescriptor.Profile.VendorAnnotationPackage))
        {
            attribute.EntityRowFilter ??= Spelling(annotation);
        }

        // The JDBC type that reads a time of day whole (decision 236): it says how Hibernate
        // reads the column, which the model's time of day already says, so it is taken without
        // a record. Any other @JdbcType stays unread with its loss.
        if (attribute is not null && annotation.SimpleName == "JdbcType"
            && (annotation.Qualifier is null || annotation.Qualifier == HibernateDescriptor.Profile.VendorAnnotationPackage)
            && annotation["value"] is { Kind: JavaAnnotationValueKind.ClassLiteral } type
            && (type.Text == HibernateDescriptor.WholeTimeOfDayJdbcType || type.Text == HibernateDescriptor.WholeTimeOfDayJdbcType.Split('.')[^1]))
        {
            return true;
        }

        return false;
    }

    private static readonly HashSet<string> RowRestrictions = ["SQLRestriction", "SoftDelete", "Filter", "Filters"];
}
