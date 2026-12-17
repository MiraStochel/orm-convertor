using System.Text.RegularExpressions;
using Model;
using OrmConvertor;

namespace Tests.Combined;

/// <summary>
/// The name of a generated query (decision 258): the name the source's framework gives it,
/// unchanged; else the method of code it is handed over in, numbered where one method hands
/// over several; else the name of the bare query unit it is the text of; else the fixed
/// fallback with the position in the unit. A name the tool gave is unique in the output.
/// Each target spells the name in its own case, and the records of a query carry it.
/// </summary>
public class QueryMethodNameTest
{
    private static ConversionSource Unit(string? name, ConversionContentType type, string content)
        => new() { Name = name, ContentType = type, Content = content };

    /// <summary>The names of the generated query methods, in the order of the output.</summary>
    private static List<string> MethodNames(ConversionResult result)
    {
        var names = new List<string>();
        foreach (var artifact in result.Sources.Where(s => s.ContentType is ConversionContentType.CSharpQuery or ConversionContentType.JavaQuery))
        {
            var match = Regex.Match(artifact.Content, @"public static [^\(]*?\b(\w+)\((IDbConnection|DbContext|ISession|EntityManager)\b");
            if (match.Success)
            {
                names.Add(match.Groups[1].Value);
            }
        }

        return names;
    }

    /* ---- a method of code ----------------------------------------------------------- */

    private const string EfEntities = """
        namespace Shop;

        public class Customer
        {
            public int CustomerId { get; set; }

            public string Name { get; set; } = null!;

            public decimal Credit { get; set; }
        }

        public class ShopContext : DbContext
        {
            public DbSet<Customer> Customers { get; set; } = null!;
        }
        """;

    private const string EfQueries = """
        public class CustomerQueries(ShopContext ctx)
        {
            public List<Customer> FindRich() => ctx.Customers.Where(c => c.Credit > 1000).ToList();

            public List<string> FindCheap()
            {
                var names = ctx.Customers.Where(c => c.Credit < 10).Select(c => c.Name).ToList();
                var more = ctx.Customers.Where(c => c.Credit < 20).Select(c => c.Name).ToList();
                return names;
            }
        }
        """;

    [Theory]
    [InlineData(ORMEnum.Dapper, new[] { "FindRich", "FindCheap01", "FindCheap02" })]
    [InlineData(ORMEnum.EFCore, new[] { "FindRich", "FindCheap01", "FindCheap02" })]
    [InlineData(ORMEnum.NHibernate, new[] { "FindRich", "FindCheap01", "FindCheap02" })]
    [InlineData(ORMEnum.Hibernate, new[] { "findRich", "findCheap01", "findCheap02" })]
    [InlineData(ORMEnum.EclipseLink, new[] { "findRich", "findCheap01", "findCheap02" })]
    public void AQueryOfCodeTakesTheNameOfItsMethodNumberedWithinIt(ORMEnum target, string[] expected)
    {
        var result = ConversionHandler.Convert(ORMEnum.EFCore, target,
        [
            Unit("Shop.cs", ConversionContentType.CSharp, EfEntities),
            Unit("CustomerQueries.cs", ConversionContentType.CSharp, EfQueries),
        ]);

        Assert.Equal(expected, MethodNames(result).Distinct());
    }

    [Fact]
    public void MyBatisNamesTheStatementAndTheMapperAfterTheMethod()
    {
        var result = ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.MyBatis,
        [
            Unit("Shop.cs", ConversionContentType.CSharp, EfEntities),
            Unit("CustomerQueries.cs", ConversionContentType.CSharp, EfQueries),
        ]);

        var mappers = string.Join("\n", result.Sources.Select(s => s.Content));
        Assert.Contains("<select id=\"findRich\"", mappers, StringComparison.Ordinal);
        Assert.Contains("<select id=\"findCheap02\"", mappers, StringComparison.Ordinal);
        Assert.Contains("namespace=\"Shop.FindRichMapper\"", mappers, StringComparison.Ordinal);
        Assert.Contains("List<Customer> findRich();", mappers, StringComparison.Ordinal);
    }

    /// <summary>
    /// A query named like an entity - here the bare unit Product.jpql over the entity Product -
    /// would put its mapper in the namespace of the entity's own mapper document,
    /// Shop.ProductMapper; the query's mapper takes the lowest free number instead, and the
    /// statement keeps its name and the entity's result map.
    /// </summary>
    [Fact]
    public void AMyBatisQueryNamedLikeAnEntityKeepsItsMapperApartFromTheEntitysMapper()
    {
        var result = ConversionHandler.Convert(ORMEnum.Hibernate, ORMEnum.MyBatis,
        [
            Unit("Product.java", ConversionContentType.Java, """
                package Shop;

                import jakarta.persistence.Entity;
                import jakarta.persistence.Id;
                import jakarta.persistence.Table;

                @Entity
                @Table(name = "Products")
                public class Product {
                    @Id
                    private Integer ProductId;

                    private String ProductName;
                }
                """),
            Unit("Product.jpql", ConversionContentType.JpqlQuery, "select p from Product p where p.ProductId > 100"),
        ]);

        var documents = result.Sources.Where(s => s.ContentType == ConversionContentType.XML).Select(s => s.Content).ToList();
        var entityMapper = Assert.Single(documents, d => d.Contains("<resultMap", StringComparison.Ordinal));
        var queryMapper = Assert.Single(documents, d => d.Contains("<select", StringComparison.Ordinal));

        Assert.Contains("namespace=\"Shop.ProductMapper\"", entityMapper, StringComparison.Ordinal);
        Assert.Contains("namespace=\"Shop.ProductMapper02\"", queryMapper, StringComparison.Ordinal);
        Assert.Contains("<select id=\"product\" resultMap=\"Shop.ProductMapper.Product\"", queryMapper, StringComparison.Ordinal);
        Assert.Equal("List<Product> product();", Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.JavaQuery).Content);
    }

    [Fact]
    public void AQueryOutsideEveryMethodKeepsItsPositionAndItsRecordsCarryTheName()
    {
        var result = ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper,
        [
            Unit("Shop.cs", ConversionContentType.CSharp, EfEntities),
            Unit("CustomerQueries.cs", ConversionContentType.CSharp, """
                public class CustomerQueries(ShopContext ctx)
                {
                    private readonly List<Customer> all = ctx.Customers.ToList();

                    public List<Customer> FindRich() => ctx.Customers.Where(c => c.Credit > 1000).ToList();

                    public object FindRest() => ctx.Customers.SkipWhile(c => c.Credit > 1).ToList();
                }
                """),
        ]);

        Assert.Equal(["Query01", "FindRich"], MethodNames(result));
        Assert.Contains(result.Records, r => r.Query == "FindRest" && r.Kind == AbstractWrappers.Diagnostics.ConversionRecordKind.Failure);
    }

    [Fact]
    public void ADapperCallTakesTheNameOfItsMethod()
    {
        var result = ConversionHandler.Convert(ORMEnum.Dapper, ORMEnum.EFCore,
        [
            Unit("Customer.cs", ConversionContentType.CSharp, "namespace Shop;\n\npublic class Customer\n{\n    public int CustomerId { get; set; }\n\n    public string Name { get; set; }\n}\n"),
            Unit("CustomerQueries.cs", ConversionContentType.CSharp, """
                public class CustomerQueries(IDbConnection connection)
                {
                    public IEnumerable<Customer> FindNamed()
                        => connection.Query<Customer>("SELECT c.CustomerId, c.Name FROM Customers c");
                }
                """),
        ]);

        Assert.Equal(["FindNamed"], MethodNames(result));
    }

    private const string JpaEntity = """
        package Shop;

        import jakarta.persistence.*;
        import java.math.BigDecimal;

        @Entity
        @Table(name = "Customers")
        public class Customer {
            @Id
            private Integer customerId;

            private String name;

            private BigDecimal credit;
        }
        """;

    [Theory]
    [InlineData(ORMEnum.EFCore, new[] { "FindRich", "FindCheap01", "FindCheap02", "Query04" })]
    [InlineData(ORMEnum.EclipseLink, new[] { "findRich", "findCheap01", "findCheap02", "query04" })]
    public void ACreateQueryOfJavaTakesTheNameOfItsMethod(ORMEnum target, string[] expected)
    {
        var result = ConversionHandler.Convert(ORMEnum.Hibernate, target,
        [
            Unit("Customer.java", ConversionContentType.Java, JpaEntity),
            Unit("CustomerReports.java", ConversionContentType.Java, """
                package Shop;

                import jakarta.persistence.*;
                import java.util.List;

                public class CustomerReports {
                    private final EntityManager em;

                    public CustomerReports(EntityManager em) {
                        this.em = em;
                    }

                    public List<Customer> findRich() throws IllegalStateException, RuntimeException {
                        return em.createQuery("select c from Customer c where c.credit > 1000", Customer.class).getResultList();
                    }

                    public List<?> findCheap() {
                        if (em != null) {
                            var first = em.createQuery("select c.name from Customer c where c.credit < 10").getResultList();
                        }
                        Runnable later = () -> {
                            em.createQuery("select c.name from Customer c where c.credit < 20").getResultList();
                        };
                        return List.of();
                    }

                    private final Object eager = new Object() {
                        Object all() { return null; }
                    };

                    private final List<?> everyone = em.createQuery("select c.name from Customer c").getResultList();
                }
                """),
        ]);

        Assert.Equal(expected, MethodNames(result));
    }

    /* ---- a bare query unit ---------------------------------------------------------- */

    [Fact]
    public void ABareUnitTakesTheNameOfItsFileWhereItIsAnIdentifier()
    {
        var result = ConversionHandler.Convert(ORMEnum.Hibernate, ORMEnum.Dapper,
        [
            Unit("Customer.java", ConversionContentType.Java, JpaEntity),
            Unit("queries/FindA.jpql", ConversionContentType.JpqlQuery, "select c.name from Customer c where c.credit > 1"),
            Unit("FindB.jpql", ConversionContentType.JpqlQuery, "select c.name from Customer c where c.credit > 2"),
            Unit("find-c.jpql", ConversionContentType.JpqlQuery, "select c.name from Customer c where c.credit > 3"),
            Unit(null, ConversionContentType.JpqlQuery, "select c.name from Customer c where c.credit > 4"),
        ]);

        // A name that is no identifier and no name at all leave the fallback, unique in the output.
        Assert.Equal(["FindA", "FindB", "Query", "Query02"], MethodNames(result));
    }

    [Fact]
    public void AScriptTakesTheNameOfItsFileNumberedByPosition()
    {
        var result = ConversionHandler.Convert(ORMEnum.Dapper, ORMEnum.NHibernate,
        [
            Unit("Customer.cs", ConversionContentType.CSharp, "namespace Shop;\n\npublic class Customer\n{\n    public virtual int CustomerId { get; set; }\n\n    public virtual string Name { get; set; }\n}\n"),
            Unit("Report.sql", ConversionContentType.SqlQuery, "SELECT c.Name FROM Customers c WHERE c.CustomerId = 1;\nSELECT c.Name FROM Customers c WHERE c.CustomerId = 2;"),
        ]);

        Assert.Equal(["Report01", "Report02"], MethodNames(result).Distinct());
    }

    /* ---- unique in the output --------------------------------------------------------- */

    [Fact]
    public void TwoMethodsOfOneNameInTwoUnitsAreNumberedInTheOrderOfTheUnits()
    {
        var result = ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper,
        [
            Unit("Shop.cs", ConversionContentType.CSharp, EfEntities),
            Unit("A.cs", ConversionContentType.CSharp, "public class A(ShopContext ctx)\n{\n    public object Find() => ctx.Customers.Where(c => c.Credit > 1).ToList();\n}\n"),
            Unit("B.cs", ConversionContentType.CSharp, "public class B(ShopContext ctx)\n{\n    public object Find() => ctx.Customers.Where(c => c.Credit > 2).ToList();\n}\n"),
        ]);

        Assert.Equal(["Find", "Find02"], MethodNames(result));
    }

    [Fact]
    public void ANameTheFrameworkGivesStaysAndTheToolsNameMakesWay()
    {
        var result = ConversionHandler.Convert(ORMEnum.NHibernate, ORMEnum.Dapper,
        [
            Unit("Customer.cs", ConversionContentType.CSharp, "namespace Shop;\n\npublic class Customer\n{\n    public virtual int CustomerId { get; set; }\n\n    public virtual string Name { get; set; }\n}\n"),
            Unit("Customer.hbm.xml", ConversionContentType.XML, """
                <?xml version="1.0" encoding="utf-8"?>
                <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
                  <class name="Customer" table="Customers">
                    <id name="CustomerId"><generator class="assigned" /></id>
                    <property name="Name" />
                  </class>
                  <query name="FindById">select c.Name from Customer c where c.CustomerId = 1</query>
                </hibernate-mapping>
                """),
            Unit("FindById.hql", ConversionContentType.HqlQuery, "select c.Name from Customer c where c.CustomerId = 2"),
        ]);

        Assert.Equal(["FindById", "FindById02"], MethodNames(result));
    }

    /* ---- a name the framework keeps unique in a namespace (decision 263) ------------- */

    private const string MyBatisCustomer = """
        package shop.model;

        public class Customer {
            private Integer customerId;
            private String name;
        }
        """;

    private static ConversionSource MyBatisMapper(string unit, string mapperNamespace, string statements)
        => Unit(unit, ConversionContentType.XML, $"""
            <?xml version="1.0" encoding="UTF-8"?>
            <!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
                    "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
            <mapper namespace="{mapperNamespace}">
            {statements}
            </mapper>
            """);

    private static ConversionResult FromTwoNamespaces(ORMEnum target, string first, string second, string secondId = "findAll")
        => ConversionHandler.Convert(ORMEnum.MyBatis, target,
        [
            Unit("Customer.java", ConversionContentType.Java, MyBatisCustomer),
            MyBatisMapper("First.xml", first, "<select id=\"findAll\" resultType=\"map\">SELECT c.CustomerId FROM Customers c WHERE c.CustomerId = 1</select>"),
            MyBatisMapper("Second.xml", second, $"<select id=\"{secondId}\" resultType=\"map\">SELECT c.CustomerId FROM Customers c WHERE c.CustomerId = 2</select>"),
        ]);

    private static List<AbstractWrappers.Diagnostics.ConversionRecord> NamespaceRecords(ConversionResult result)
        => [.. result.Records.Where(r => r.Kind == AbstractWrappers.Diagnostics.ConversionRecordKind.Convention && r.Reason.Contains("decision 263", StringComparison.Ordinal))];

    /// <summary>
    /// MyBatis 3.5.19 keeps two statements of one id in two namespaces apart
    /// (mybatis/StatementNamespaceClaimsTest); the output, whose queries share one scope, names
    /// each after the last segment of its namespace, in every target, and records it.
    /// </summary>
    [Theory]
    [InlineData(ORMEnum.Dapper, new[] { "OrderMapperFindAll", "CustomerMapperFindAll" })]
    [InlineData(ORMEnum.EFCore, new[] { "OrderMapperFindAll", "CustomerMapperFindAll" })]
    [InlineData(ORMEnum.NHibernate, new[] { "OrderMapperFindAll", "CustomerMapperFindAll" })]
    [InlineData(ORMEnum.Hibernate, new[] { "orderMapperFindAll", "customerMapperFindAll" })]
    [InlineData(ORMEnum.EclipseLink, new[] { "orderMapperFindAll", "customerMapperFindAll" })]
    public void OneIdInTwoNamespacesIsQualifiedByTheLastSegmentOfEach(ORMEnum target, string[] expected)
    {
        var result = FromTwoNamespaces(target, "shop.orders.OrderMapper", "shop.customers.CustomerMapper");

        Assert.Equal(expected, MethodNames(result));

        var records = NamespaceRecords(result);
        Assert.Equal(["OrderMapper.findAll", "CustomerMapper.findAll"], records.Select(r => r.Query));
        Assert.Equal(["First.xml", "Second.xml"], records.Select(r => r.Unit));
        Assert.Contains("'shop.customers.CustomerMapper'", records[0].Reason, StringComparison.Ordinal);
        Assert.Contains("after the last segment", records[0].Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void AMyBatisTargetWritesOneMapperPerQualifiedName()
    {
        var result = FromTwoNamespaces(ORMEnum.MyBatis, "shop.orders.OrderMapper", "shop.customers.CustomerMapper");

        var statements = result.Sources.Where(s => s.ContentType == ConversionContentType.XML && s.Content.Contains("<select", StringComparison.Ordinal)).Select(s => s.Content).ToList();
        Assert.Equal(2, statements.Count);
        Assert.Contains("namespace=\"shop.model.OrderMapperFindAllMapper\"", statements[0], StringComparison.Ordinal);
        Assert.Contains("<select id=\"orderMapperFindAll\"", statements[0], StringComparison.Ordinal);
        Assert.Contains("namespace=\"shop.model.CustomerMapperFindAllMapper\"", statements[1], StringComparison.Ordinal);
        Assert.Contains("<select id=\"customerMapperFindAll\"", statements[1], StringComparison.Ordinal);
        Assert.Equal(
            ["List<Map<String, Object>> orderMapperFindAll();", "List<Map<String, Object>> customerMapperFindAll();"],
            result.Sources.Where(s => s.ContentType == ConversionContentType.JavaQuery).Select(s => s.Content));
    }

    /// <summary>Where the last segments agree, as many segments as tell the namespaces apart.</summary>
    [Fact]
    public void NamespacesOfOneLastSegmentAreToldApartByMoreSegments()
    {
        var result = FromTwoNamespaces(ORMEnum.Dapper, "shop.a.CustomerMapper", "shop.b.CustomerMapper");

        Assert.Equal(["ACustomerMapperFindAll", "BCustomerMapperFindAll"], MethodNames(result));
        Assert.All(NamespaceRecords(result), r => Assert.Contains("after the last 2 segments", r.Reason, StringComparison.Ordinal));
    }

    /// <summary>A name only one namespace states stays the framework's name, and nothing is recorded.</summary>
    [Fact]
    public void AnIdNoOtherNamespaceStatesKeepsItsName()
    {
        var result = FromTwoNamespaces(ORMEnum.Dapper, "shop.orders.OrderMapper", "shop.customers.CustomerMapper", secondId: "findOne");

        Assert.Equal(["FindAll", "FindOne"], MethodNames(result));
        Assert.Empty(NamespaceRecords(result));
    }

    /// <summary>The annotated form states its namespace by the interface, and takes part the same way.</summary>
    [Fact]
    public void AnAnnotatedStatementIsQualifiedByItsInterface()
    {
        var result = ConversionHandler.Convert(ORMEnum.MyBatis, ORMEnum.Dapper,
        [
            Unit("Customer.java", ConversionContentType.Java, MyBatisCustomer),
            Unit("OrderMapper.java", ConversionContentType.Java, """
                package shop.orders;

                import java.util.List;
                import java.util.Map;
                import org.apache.ibatis.annotations.Select;

                public interface OrderMapper {
                    @Select("SELECT c.CustomerId FROM Customers c WHERE c.CustomerId = 1")
                    List<Map<String, Object>> findAll();
                }
                """),
            MyBatisMapper("Second.xml", "shop.customers.CustomerMapper", "<select id=\"findAll\" resultType=\"map\">SELECT c.CustomerId FROM Customers c WHERE c.CustomerId = 2</select>"),
        ]);

        Assert.Equal(["OrderMapperFindAll", "CustomerMapperFindAll"], MethodNames(result));
    }

    /// <summary>
    /// What a .NET target needs to keep both: one class cannot declare two methods of one name
    /// and parameter list (CS0111), and the two qualified methods compile side by side.
    /// </summary>
    [Fact]
    public void TheTwoQualifiedMethodsCompileInOneClass()
    {
        var result = FromTwoNamespaces(ORMEnum.Dapper, "shop.orders.OrderMapper", "shop.customers.CustomerMapper");
        var methods = result.Sources.Where(s => s.ContentType == ConversionContentType.CSharpQuery).Select(s => s.Content).ToList();
        var entities = result.Sources.Where(s => s.ContentType == ConversionContentType.CSharpEntity).Select(s => s.Content).ToList();

        var apart = Verification.GeneratedQueryCompiler.Compile(
            "NamespaceApart", string.Join("\n\n", methods), entities, Verification.GeneratedQueryCompiler.DapperConsumerReferences, "using System.Data;\nusing Dapper;");
        Assert.True(apart.Success, string.Join("\n", apart.Errors));

        var twice = Verification.GeneratedQueryCompiler.Compile(
            "NamespaceTwice", methods[0] + "\n\n" + methods[0], entities, Verification.GeneratedQueryCompiler.DapperConsumerReferences, "using System.Data;\nusing Dapper;");
        Assert.False(twice.Success);
        Assert.Contains(twice.Errors, error => error.Id == "CS0111");
    }
}
