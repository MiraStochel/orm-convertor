using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;
using Tests.Database;
using Tests.Differential;

namespace Tests.NHibernate;

/// <summary>
/// A range variable spelled like its entity, read inside a correlated subquery whose own range
/// variable is of the same entity - the shape of the SEDE query "users by type of first post":
/// <c>from Posting Posting where Posting.PostedAt = (select min(p.PostedAt) from Posting p where
/// p.OwnerId = Posting.OwnerId)</c>. The HQL the tool writes is the source's query: NHibernate
/// 5.7.0 correlates it wherever the class behind the entity name loads by name, as it does in a
/// consumer's application (<c>NHibernate/NHibernateHqlProviderTest</c>), and the fourth level
/// runs it with the entities resolvable (<c>NHibernateAcceptance.WithEntities</c>). Without
/// that the subquery came out uncorrelated and returned the one earliest row of the table.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class NHibernateOuterAliasRunTest(TestSchemaFixture fixture)
{
    private static int assemblies;

    private string Table => $"{fixture.SchemaName}.Posting";

    private static readonly ConversionSource Entity = new()
    {
        Name = "Posting.cs",
        ContentType = ConversionContentType.CSharp,
        Content = "namespace Shop;\n\npublic class Posting\n{\n    public int PostingId { get; set; }\n\n    public int? OwnerId { get; set; }\n\n    public DateTime PostedAt { get; set; }\n}\n",
    };

    private string Sql => $"SELECT Posting.PostingId FROM {Table} Posting WHERE Posting.PostedAt = (SELECT MIN(p.PostedAt) FROM {Table} p WHERE p.OwnerId = Posting.OwnerId)";

    /// <summary>The first posting of each owner is 1 and 3; the posting without an owner matches none, and is the earliest of the table.</summary>
    [Theory]
    [InlineData(ORMEnum.Dapper, ConversionContentType.CSharpQuery)]
    [InlineData(ORMEnum.NHibernate, ConversionContentType.CSharpQuery)]
    [InlineData(ORMEnum.NHibernate, ConversionContentType.CSharpLinqQuery)]
    [InlineData(ORMEnum.EFCore, ConversionContentType.CSharpQuery)]
    public void TheSubqueryIsCorrelatedWithTheOuterRangeVariable(ORMEnum target, ConversionContentType form)
    {
        fixture.SkipIfUnavailable();

        Execute($"""
            IF OBJECT_ID('{Table}') IS NOT NULL DROP TABLE {Table};
            CREATE TABLE {Table} (PostingId int NOT NULL PRIMARY KEY, OwnerId int NULL, PostedAt datetime2(3) NOT NULL);
            INSERT INTO {Table} VALUES (1, 1, '2011-01-01'), (2, 1, '2012-01-01'), (3, 2, '2013-01-01'), (4, 2, '2014-01-01'), (5, NULL, '2009-01-01');
            """);
        try
        {
            var query = new ConversionSource { Name = "first-posting.sql", ContentType = ConversionContentType.SqlQuery, Content = Sql };
            var result = ConversionHandler.Convert(ORMEnum.Dapper, target, [Entity, query], fixture.CatalogReader);

            Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
            if (target == ORMEnum.NHibernate)
            {
                Assert.Contains("from Posting p where p.OwnerId = Posting.OwnerId", DotNetQueryRunner.QueryMethod(result), StringComparison.Ordinal);
            }

            using var prepared = PreparedQuery.Prepare(
                $"OuterAlias{Interlocked.Increment(ref assemblies)}", target, result, TestDatabase.ConnectionString!, form: form);
            var ids = prepared.Run("first-posting", [], ["PostingId"], projection: true).Select(row => Convert.ToInt32(row[0])).Order();

            Assert.Equal([1, 3], ids);
        }
        finally
        {
            Execute($"IF OBJECT_ID('{Table}') IS NOT NULL DROP TABLE {Table};");
        }
    }

    private void Execute(string sql)
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
