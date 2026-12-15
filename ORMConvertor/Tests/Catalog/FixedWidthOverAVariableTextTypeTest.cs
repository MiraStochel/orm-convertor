using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DatabaseCatalog;
using Model;
using Model.AbstractRepresentation.Enums;
using OrmConvertor;

namespace Tests.Catalog;

/// <summary>
/// A source that binds a fixed-width column as variable text - NHibernate's <c>AnsiString</c>
/// over <c>CHAR(5)</c> - receives the value padded, because the column pads it, whatever the
/// type the source names (decision 224). The fixed width of the catalog therefore stands
/// against the source's variable text type, said as a conflict, and the targets are held to
/// the padded value as decision 169 holds them: EclipseLink, which trims it, says so for a key,
/// where Jakarta Persistence applies no converter.
/// </summary>
public class FixedWidthOverAVariableTextTypeTest
{
    private const string Entity = """
        namespace Shop;

        public class Currency
        {
            public virtual string Code { get; set; }
            public virtual string Name { get; set; }
        }
        """;

    private const string Mapping = """
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
          <class name="Currency" table="Currencies">
            <id name="Code" type="AnsiString"><generator class="assigned" /></id>
            <property name="Name" type="AnsiString" />
          </class>
        </hibernate-mapping>
        """;

    private static FakeCatalogReader Catalog() => new(new TableImage
    {
        Schema = "dbo",
        Name = "Currencies",
        Columns =
        [
            new ColumnImage { Name = "Code", Type = DatabaseType.Char, IsUnicode = false, Length = 5, IsNullable = false, IsIdentity = false },
            new ColumnImage { Name = "Name", Type = DatabaseType.Char, IsUnicode = false, Length = 20, IsNullable = false, IsIdentity = false },
        ],
        PrimaryKeyColumns = ["Code"],
        ForeignKeys = [],
    });

    private static ConversionResult Convert(ORMEnum target)
        => ConversionHandler.Convert(ORMEnum.NHibernate, target,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Entity, Name = "Currency.cs" },
            new ConversionSource { ContentType = ConversionContentType.XML, Content = Mapping, Name = "Currency.hbm.xml" },
        ],
        Catalog());

    [Fact]
    public void TheFixedWidthOfTheCatalogStandsAndIsSaid()
    {
        var result = Convert(ORMEnum.EclipseLink);

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Conflict
            && r.Category == MappingFactCategory.DatabaseType
            && r.Property == "Code"
            && r.Reason.Contains("the fixed width of the catalog stands", StringComparison.Ordinal));
    }

    [Fact]
    public void EclipseLinkSaysItTrimsTheKey()
    {
        var result = Convert(ORMEnum.EclipseLink);

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss
            && r.Reason.Contains("The key column 'Code' is fixed-width and Jakarta Persistence applies no converter to an identifier", StringComparison.Ordinal));
    }

    [Fact]
    public void EclipseLinkPadsTheOtherColumn()
    {
        var entity = ConvertEntity(ORMEnum.EclipseLink);

        Assert.Contains("@Convert(converter = Currency.FixedWidth20.class)", entity, StringComparison.Ordinal);
    }

    /// <summary>The conflict the catalog decides does not go on to say that the source value is kept.</summary>
    [Fact]
    public void TheConflictSaysWhichSideStands()
    {
        var conflict = Assert.Single(Convert(ORMEnum.EclipseLink).Records, r => r.Kind == ConversionRecordKind.Conflict && r.Property == "Code");

        Assert.DoesNotContain("the source value is kept", conflict.Reason, StringComparison.Ordinal);
    }

    /// <summary>
    /// The fixed width the source itself states in sql-type is read (decision 248): with the
    /// type attribute binding variable text, or without one, and with no catalog at all, the
    /// column is fixed-width - EclipseLink says it trims the key and pads the other column to
    /// the width the literal states.
    /// </summary>
    [Theory]
    [InlineData("type=\"AnsiString\"")]
    [InlineData("")]
    public void TheFixedWidthOfSqlTypeIsReadWithoutACatalog(string type)
    {
        var result = ConvertStated(type, catalog: null);

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss
            && r.Reason.Contains("The key column 'Code' is fixed-width and Jakarta Persistence applies no converter to an identifier", StringComparison.Ordinal));

        var entity = result.Sources.Single(s => s.ContentType == ConversionContentType.JavaEntity && s.Content.Contains("class Currency", StringComparison.Ordinal)).Content;
        Assert.Contains("@Convert(converter = Currency.FixedWidth20.class)", entity, StringComparison.Ordinal);
        Assert.Contains("columnDefinition = \"char(5)\"", entity, StringComparison.Ordinal);
    }

    /// <summary>A source that states the fixed width agrees with the catalog about it, and no conflict is said.</summary>
    [Fact]
    public void ASourceThatStatesTheFixedWidthAgreesWithTheCatalog()
    {
        var result = ConvertStated("type=\"AnsiString\"", Catalog());

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Conflict);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss
            && r.Reason.Contains("The key column 'Code' is fixed-width", StringComparison.Ordinal));
    }

    /// <summary>A literal of variable length beside a variable text type changes nothing: the column is not fixed-width.</summary>
    [Fact]
    public void AVariableLengthSqlTypeIsNoFixedWidth()
    {
        var result = ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.EclipseLink,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Entity, Name = "Currency.cs" },
            new ConversionSource { ContentType = ConversionContentType.XML, Content = Stated("type=\"AnsiString\"").Replace("char(", "varchar(", StringComparison.Ordinal), Name = "Currency.hbm.xml" },
        ]);

        Assert.DoesNotContain(result.Records, r => r.Reason.Contains("fixed-width", StringComparison.Ordinal));
        Assert.DoesNotContain(result.Sources, s => s.Content.Contains("FixedWidth", StringComparison.Ordinal));
    }

    private static string Stated(string type) => $"""
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
          <class name="Currency" table="Currencies">
            <id name="Code" {type}><column name="Code" sql-type="char(5)" /><generator class="assigned" /></id>
            <property name="Name" {type}><column name="Name" sql-type="char(20)" not-null="true" /></property>
          </class>
        </hibernate-mapping>
        """;

    private static ConversionResult ConvertStated(string type, FakeCatalogReader? catalog)
        => ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.EclipseLink,
        [
            new ConversionSource { ContentType = ConversionContentType.CSharp, Content = Entity, Name = "Currency.cs" },
            new ConversionSource { ContentType = ConversionContentType.XML, Content = Stated(type), Name = "Currency.hbm.xml" },
        ],
        catalog);

    private static string ConvertEntity(ORMEnum target)
        => Convert(target).Sources.Single(s => s.ContentType == ConversionContentType.JavaEntity && s.Content.Contains("class Currency", StringComparison.Ordinal)).Content;
}
