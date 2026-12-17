using AbstractWrappers.Descriptors;
using Model;
using OrmConvertor;
using Tests.Catalog;

namespace Tests.Combined;

/// <summary>
/// T-SQL tests a BIT column against 0 or 1, so a query read from SQL compares a Boolean
/// property with a whole number. Hibernate 7.4.5 refuses a Boolean beside an Integer and both
/// Jakarta Persistence implementations read the truth value in its place
/// (BooleanComparedWithANumberClaimsTest of the Java suite, both packages), so the JPQL
/// visitor writes the number as the truth value it stands for, as the LINQ visitor does for
/// C#; NHibernate reads the number (NHibernateHqlProviderTest) and its HQL keeps it.
/// The catalog states the key a Dapper class does not, without which the two languages over
/// entities would get no entity to name (decision 259).
/// </summary>
public class BooleanAgainstNumberTest
{
    private const string Users = """
        namespace Shop;

        public class User
        {
            public int UserId { get; set; }
            public string Name { get; set; }
            public bool IsActive { get; set; }
            public bool? IsLocked { get; set; }
        }
        """;

    private const string Filtered = "SELECT u.UserId, u.Name FROM Users AS u WHERE u.IsActive = 1 AND u.IsLocked <> 1";

    private const string InASetOperation = "SELECT u.Name FROM Users AS u WHERE u.UserId = 2 UNION SELECT u.Name FROM Users AS u WHERE 0 = u.IsActive";

    private static string Query(ORMEnum target, string sql, ConversionContentType type)
        => ConversionHandler.Convert(ORMEnum.Dapper, target,
            [
                new ConversionSource { Name = "Users.cs", ContentType = ConversionContentType.CSharp, Content = Users },
                new ConversionSource { Name = "Query.sql", ContentType = ConversionContentType.SqlQuery, Content = sql },
            ],
            KeyOnlyCatalog.Of(("dbo", "Users", ["UserId"])))
            .Sources.Single(s => s.ContentType == type).Content;

    [Theory]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void JpqlComparesABooleanAttributeWithTheTruthValue(ORMEnum target)
    {
        Assert.Contains("where u.IsActive = true and u.IsLocked <> true", Query(target, Filtered, ConversionContentType.JpqlQuery), StringComparison.Ordinal);
        Assert.Contains("where false = u.IsActive", Query(target, InASetOperation, ConversionContentType.JpqlQuery), StringComparison.Ordinal);
    }

    [Fact]
    public void HqlOfNHibernateKeepsTheNumber()
    {
        Assert.Contains("where u.IsActive = 1 and u.IsLocked <> 1", Query(ORMEnum.NHibernate, Filtered, ConversionContentType.HqlQuery), StringComparison.Ordinal);
    }

    [Fact]
    public void SqlKeepsTheNumber()
    {
        Assert.Contains("u.IsActive = 1", Query(ORMEnum.Dapper, Filtered, ConversionContentType.SqlQuery), StringComparison.Ordinal);
    }
}
