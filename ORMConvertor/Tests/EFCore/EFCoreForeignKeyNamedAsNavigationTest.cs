using AbstractWrappers.Descriptors;
using Microsoft.EntityFrameworkCore;
using Model;
using OrmConvertor;
using Tests.Verification;

namespace Tests.EFCore;

/// <summary>
/// A foreign key column named as the navigation that holds it - NHibernate's default for a
/// many-to-one without a column, written out here - is not a scalar property of the entity: the EF Core builder
/// declares the foreign key property for it (decision 012) instead of naming the navigation in
/// its own [ForeignKey], which EF Core refuses, and the query names that property.
/// </summary>
public class EFCoreForeignKeyNamedAsNavigationTest
{
    private const string Classes = """
        namespace Shop;

        public class Category
        {
            public virtual int CategoryId { get; set; }
            public virtual string Name { get; set; }
            public virtual Category? Parent { get; set; }
        }
        """;

    private const string Mapping = """
        <?xml version="1.0" encoding="utf-8"?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
          <class name="Category" table="Categories">
            <id name="CategoryId">
              <generator class="assigned" />
            </id>
            <property name="Name" length="50" not-null="true" />
            <many-to-one name="Parent" class="Category" column="Parent" />
          </class>
        </hibernate-mapping>
        """;

    private const string Query = """
        select c.CategoryId as CategoryId, c.Name as Name, p.Name as ParentName
        from Category c
            left join c.Parent p
        """;

    private static ConversionResult Converted() => ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.EFCore,
    [
        new ConversionSource { Name = "Shop.cs", ContentType = ConversionContentType.CSharp, Content = Classes },
        new ConversionSource { Name = "Shop.hbm.xml", ContentType = ConversionContentType.XML, Content = Mapping },
        new ConversionSource { Name = "FindCategoryParents.hql", ContentType = ConversionContentType.HqlQuery, Content = Query },
    ]);

    [Fact]
    public void TheForeignKeyPropertyIsDeclaredBesideTheNavigation()
    {
        var result = Converted();

        var category = Assert.Single(result.Sources, s => s.Entity == "Category").Content.Replace("\r\n", "\n");
        Assert.Contains("[Column(\"Parent\")]\n    public int? ParentCategoryId { get; set; }", category, StringComparison.Ordinal);
        Assert.Contains("[ForeignKey(\"ParentCategoryId\")]\n    public Category? Parent { get; set; }", category, StringComparison.Ordinal);

        var compiled = GeneratedEntityCompiler.CompileOrFail(
            "EFCoreForeignKeyNamedAsNavigation",
            result.Sources.Where(s => s.ContentType == ConversionContentType.CSharpEntity).Select(s => s.Content),
            GeneratedEntityCompiler.EFCoreConsumerReferences);
        var entity = EFCoreAcceptance.BuildModel(compiled).FindEntityType("Shop.Category")!;
        var foreignKey = Assert.Single(entity.GetForeignKeys());
        Assert.Equal("Parent", Assert.Single(foreignKey.Properties).GetColumnName());
    }

    [Fact]
    public void TheQueryNamesTheDeclaredProperty()
    {
        var query = Assert.Single(Converted().Sources, s => s.ContentType == ConversionContentType.CSharpQuery).Content;

        Assert.Contains("c => c.ParentCategoryId, p => p.CategoryId", query, StringComparison.Ordinal);
    }
}
