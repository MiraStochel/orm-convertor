using NHibernate.Dialect;
using Tests.Verification;

namespace Tests.NHibernate;

/// <summary>
/// What NHibernate 5.7.0 makes of a database name in the mapping that is no regular
/// identifier or a reserved word of T-SQL, measured by its own SQL without a connection - the
/// plan of an HQL query and the creation script of the schema. A name written bare goes into
/// every statement bare: <c>Unit Price</c> splits into a column and an alias, <c>Order</c> as a
/// schema is refused by the server. In backticks it is delimited by the dialect in the table,
/// the schema of a class and of a collection table, a column, a column element, a join column
/// and the name of a sequence. These are the facts the builder's delimiting of every table and
/// column name rests on (architecture §5). The schema a sequence takes from its class is the
/// exception: NHibernate writes it as the class states it with the backticks dropped and
/// undelimited (<c>create sequence Order.[Line Key]</c>), so a sequence has no delimited form
/// of its schema.
/// </summary>
public class NHibernateDelimitedNameProviderTest
{
    private const string Entities = """
        using System.Collections.Generic;

        namespace NameProbe;

        public class Line
        {
            public virtual int LineId { get; set; }
            public virtual decimal UnitPrice { get; set; }
            public virtual Product Product { get; set; }
            public virtual ISet<Tag> Tags { get; set; } = new HashSet<Tag>();
        }

        public class Product
        {
            public virtual int ProductId { get; set; }
            public virtual string Name { get; set; }
        }

        public class Tag
        {
            public virtual int TagId { get; set; }
        }
        """;

    private static string Mapping(Func<string, string> name) => $$"""
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="NameProbe">
          <class name="Line" table="{{name("Order Lines")}}" schema="{{name("Order")}}">
            <id name="LineId" column="{{name("Line No")}}" type="Int32">
              <generator class="sequence"><param name="sequence">{{name("Line Key")}}</param></generator>
            </id>
            <property name="UnitPrice" type="Decimal"><column name="{{name("Unit Price")}}" /></property>
            <many-to-one name="Product" class="Product" column="{{name("Product Ref")}}" />
            <set name="Tags" table="{{name("Line Tags")}}" schema="{{name("Order")}}">
              <key column="{{name("Line Ref")}}" />
              <many-to-many class="Tag" column="{{name("Tag Ref")}}" />
            </set>
          </class>
          <class name="Product" table="Products">
            <id name="ProductId" type="Int32"><generator class="assigned" /></id>
            <property name="Name" type="String" />
          </class>
          <class name="Tag" table="Tags">
            <id name="TagId" type="Int32"><generator class="assigned" /></id>
          </class>
        </hibernate-mapping>
        """;

    private const string Hql = "select l.LineId, l.UnitPrice, p.Name, t.TagId from Line l join l.Product p join l.Tags t";

    private static byte[] Compiled(string name)
        => GeneratedEntityCompiler.CompileOrFail("NHibernateDelimitedName_" + name, [Entities], GeneratedEntityCompiler.NHibernateConsumerReferences);

    private static string CreationScript(byte[] compiled, string mapping)
    {
        string[] script = [];
        NHibernateAcceptance.UseConfiguration(compiled, [mapping], configuration => script = configuration.GenerateSchemaCreationScript(new MsSql2012Dialect()));
        return string.Join(Environment.NewLine, script);
    }

    [Fact]
    public void ABareNameGoesIntoTheSqlBare()
    {
        var mapping = Mapping(name => name);
        var compiled = Compiled("Bare");

        var sql = NHibernateQueryAcceptance.Sql(compiled, [mapping], Hql);
        Assert.Contains(".Unit Price as", sql, StringComparison.Ordinal);
        Assert.Contains("from Order.Order Lines line0_", sql, StringComparison.Ordinal);

        var script = CreationScript(compiled, mapping);
        Assert.Contains("create sequence Order.Line Key", script, StringComparison.Ordinal);
    }

    [Fact]
    public void ABacktickedNameIsDelimitedByTheDialectInEveryPosition()
    {
        var mapping = Mapping(name => $"`{name}`");
        var compiled = Compiled("Backticked");

        var sql = NHibernateQueryAcceptance.Sql(compiled, [mapping], Hql);
        Assert.Contains("from [Order].[Order Lines] line0_", sql, StringComparison.Ordinal);
        Assert.Contains("line0_.[Line No]", sql, StringComparison.Ordinal);
        Assert.Contains("line0_.[Unit Price]", sql, StringComparison.Ordinal);
        Assert.Contains("line0_.[Product Ref]", sql, StringComparison.Ordinal);
        Assert.Contains("[Order].[Line Tags]", sql, StringComparison.Ordinal);
        Assert.Contains(".[Line Ref]", sql, StringComparison.Ordinal);
        Assert.Contains(".[Tag Ref]", sql, StringComparison.Ordinal);
        Assert.DoesNotContain("`", sql, StringComparison.Ordinal);

        var script = CreationScript(compiled, mapping);
        Assert.Contains("create sequence Order.[Line Key]", script, StringComparison.Ordinal);
        Assert.DoesNotContain("create sequence [Order]", script, StringComparison.Ordinal);
    }
}
