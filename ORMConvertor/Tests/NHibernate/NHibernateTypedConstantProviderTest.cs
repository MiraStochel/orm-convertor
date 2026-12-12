using Tests.Verification;

namespace Tests.NHibernate;

/// <summary>
/// What NHibernate 5.7.0 makes of a constant of a date and time with an offset, a GUID and a
/// duration (decision 233), measured by its own query plan over a mapped model without a
/// connection: HQL hands the quoted constant to SQL as written, so SQL Server converts it as it
/// converted the source (Combined/TypedConstantServerTest) - against a duration stored as ticks
/// too, where the server then refuses it, and a moment in the form with a T (decision 234) -,
/// and the LINQ provider binds a parsed constant as a parameter of the property's own type,
/// whatever the column stores.
/// </summary>
public class NHibernateTypedConstantProviderTest
{
    private const string Entities = """
        namespace Typed;

        public class Customer
        {
            public virtual int CustomerId { get; set; }
            public virtual System.DateTimeOffset Stamp { get; set; }
            public virtual System.TimeSpan Elapsed { get; set; }
            public virtual System.TimeSpan Waited { get; set; }
            public virtual System.Guid Token { get; set; }
            public virtual System.DateTime Placed { get; set; }
        }
        """;

    private const string Mapping = """
        <?xml version="1.0" encoding="utf-8" ?>
        <hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Typed">
          <class name="Customer" table="Customers">
            <id name="CustomerId" type="Int32"><generator class="assigned" /></id>
            <property name="Stamp" type="DateTimeOffset" />
            <property name="Elapsed" type="TimeSpan" />
            <property name="Waited" type="TimeAsTimeSpan" />
            <property name="Token" type="Guid" />
            <property name="Placed" type="DateTime" />
          </class>
        </hibernate-mapping>
        """;

    [Theory]
    [InlineData("c.Stamp > '2025-03-31 10:20:30 +01:00'", "where customer0_.Stamp>'2025-03-31 10:20:30 +01:00'")]
    [InlineData("c.Token = '6f9619ff-8b86-d011-b42d-00c04fc964ff'", "where customer0_.Token='6f9619ff-8b86-d011-b42d-00c04fc964ff'")]
    [InlineData("c.Waited > '01:30:00'", "where customer0_.Waited>'01:30:00'")]
    [InlineData("c.Elapsed > '01:30:00'", "where customer0_.Elapsed>'01:30:00'")]
    [InlineData("c.Placed > '2025-03-31T10:20:30'", "where customer0_.Placed>'2025-03-31T10:20:30'")]
    public void HqlHandsTheQuotedConstantToSqlAsWritten(string predicate, string sql)
    {
        var compiled = GeneratedEntityCompiler.CompileOrFail(
            "NHibernateTypedConstantHql_" + string.Concat(predicate.Where(char.IsLetterOrDigit)),
            [Entities],
            GeneratedEntityCompiler.NHibernateConsumerReferences);

        Assert.Contains(sql, NHibernateQueryAcceptance.Sql(compiled, [Mapping], $"select c.CustomerId from Customer c where {predicate}"), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("c => c.Stamp > DateTimeOffset.Parse(\"2025-03-31 10:20:30 +01:00\")", "where customer0_.Stamp>?")]
    [InlineData("c => c.Token == Guid.Parse(\"6f9619ff-8b86-d011-b42d-00c04fc964ff\")", "where customer0_.Token=?")]
    [InlineData("c => c.Elapsed > TimeSpan.Parse(\"01:30:00\")", "where customer0_.Elapsed>?")]
    [InlineData("c => c.Waited > TimeSpan.Parse(\"01:30:00\")", "where customer0_.Waited>?")]
    public void LinqBindsTheParsedConstantAsAParameter(string predicate, string sql)
    {
        var method = $$"""
            public static IQueryable Query(ISession session)
            {
                return session.Query<Customer>().Where({{predicate}}).Select(c => c.CustomerId);
            }
            """;

        var compiled = GeneratedQueryCompiler.CompileOrFail(
            "NHibernateTypedConstantLinq_" + string.Concat(predicate.Where(char.IsLetterOrDigit)),
            method,
            [Entities],
            GeneratedQueryCompiler.NHibernateConsumerReferences,
            "using System; using NHibernate; using NHibernate.Linq; using Typed;");

        Assert.Contains(sql, NHibernateLinqAcceptance.Sql(compiled, [Mapping]), StringComparison.Ordinal);
    }
}
