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

    private static string ConvertEntity(ORMEnum target)
        => Convert(target).Sources.Single(s => s.ContentType == ConversionContentType.JavaEntity && s.Content.Contains("class Currency", StringComparison.Ordinal)).Content;
}
