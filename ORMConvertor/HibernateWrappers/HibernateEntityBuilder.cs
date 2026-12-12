using AbstractWrappers.Descriptors;
using JakartaPersistence;
using Model.AbstractRepresentation;

namespace HibernateWrappers;

/// <summary>
/// Emits a Hibernate entity: the shared JPA output with Hibernate's profile (decision 077).
/// Hibernate spells two things differently from the specification, each with an annotation
/// of its own: national character data - @Nationalized from org.hibernate.annotations, the
/// second hook of decision 076 - and a time of day read whole, which it reads at
/// milliseconds unless the attribute names the JDBC type that reads java.time directly
/// (decision 236).
/// </summary>
public sealed class HibernateEntityBuilder : AbstractJpaEntityBuilder
{
    public override TargetFrameworkDescriptor Descriptor => HibernateDescriptor.Instance;

    protected override JpaImplementationProfile Profile => HibernateDescriptor.Profile;

    protected override void AppendNationalization(
        EntityMap entityMap, PropertyMap propertyMap, List<string> arguments, List<string> annotations)
    {
        Import($"{Profile.VendorAnnotationPackage}.Nationalized");
        annotations.Add("    @Nationalized");
    }

    protected override void AppendWholeTimeOfDay(EntityMap entityMap, PropertyMap propertyMap, List<string> annotations)
    {
        Import($"{Profile.VendorAnnotationPackage}.JdbcType");
        Import(HibernateDescriptor.WholeTimeOfDayJdbcType);
        annotations.Add($"    @JdbcType({HibernateDescriptor.WholeTimeOfDayJdbcType.Split('.')[^1]}.class)");
    }
}
