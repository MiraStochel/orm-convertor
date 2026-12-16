using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Microsoft.Data.SqlClient;
using Model;
using OrmConvertor;
using Tests.Database;

namespace Tests.Combined;

/// <summary>
/// An ordering and a slice inside an operand of a set operation (decision 240), measured over
/// the SQL Server of the suite. T-SQL takes an ORDER BY of a set operation only after its last
/// operand and reads it there as the ordering of the composed rows - it resolves its keys
/// against the names of the first operand -, so a TOP beside it takes its rows in no order;
/// before an operator the clause is a syntax error, and parentheses around the operand do not
/// admit it either. As the rows of a derived table the operand keeps its own ordering and
/// slice, OFFSET and FETCH included. The second half runs what the tool writes for a Hibernate
/// source, whose HQL slices an operand in place (hibernate/SetOperationChainClaimsTest of the
/// Java suite holds what Hibernate returns for the same queries).
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class SetOperandSliceTest(TestSchemaFixture fixture)
{
    private string Table => $"{fixture.SchemaName}.SetOperandValues";

    /// <summary>The rows 1 to 4, as in the Java claims test.</summary>
    private void CreateTheTable()
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"""
            IF OBJECT_ID('{Table}') IS NOT NULL DROP TABLE {Table};
            CREATE TABLE {Table} (id int NOT NULL PRIMARY KEY);
            INSERT INTO {Table} VALUES (1), (2), (3), (4);
            """;
        command.ExecuteNonQuery();
    }

    /// <summary>The ids a statement returns, sorted - a set operation promises no order.</summary>
    private string Rows(string sql)
    {
        CreateTheTable();
        try
        {
            using var connection = fixture.OpenConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            using var reader = command.ExecuteReader();

            var ids = new List<int>();
            while (reader.Read())
            {
                ids.Add(reader.GetInt32(0));
            }

            return string.Join(",", ids.Order());
        }
        finally
        {
            DropTheTable();
        }
    }

    /// <summary>The table leaves the schema with the test, which other tests of the collection read as the fixture left it.</summary>
    private void DropTheTable()
    {
        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"IF OBJECT_ID('{Table}') IS NOT NULL DROP TABLE {Table};";
        command.ExecuteNonQuery();
    }

    private string Four => $"SELECT v.id FROM {Table} AS v WHERE v.id = 4";

    private string UpToThree => $"SELECT v.id FROM {Table} AS v WHERE v.id <= 3";

    private string Two => $"SELECT v.id FROM {Table} AS v WHERE v.id = 2";

    // ---- the server ----------------------------------------------------------------------

    [Fact]
    public void AnOrderByAfterTheLastOperandOrdersTheComposedRows()
    {
        fixture.SkipIfUnavailable();

        // The key is resolved against the names of the first operand: a name only the last
        // operand gives its column is unknown to the clause that stands after it.
        Assert.Equal("1,2,3,4", Rows($"SELECT v.id AS a FROM {Table} AS v WHERE v.id = 4 UNION SELECT v.id AS b FROM {Table} AS v WHERE v.id <= 3 ORDER BY a"));
        var error = Assert.Throws<SqlException>(() => Rows($"SELECT v.id AS a FROM {Table} AS v WHERE v.id = 4 UNION SELECT v.id AS b FROM {Table} AS v WHERE v.id <= 3 ORDER BY b"));
        Assert.Equal(207, error.Number);
    }

    [Fact]
    public void AnOrderByBeforeAnOperatorIsASyntaxError()
    {
        fixture.SkipIfUnavailable();

        var bare = Assert.Throws<SqlException>(() => Rows($"SELECT TOP (2) v.id FROM {Table} AS v WHERE v.id <= 3 ORDER BY v.id DESC EXCEPT {Two}"));
        Assert.Equal(156, bare.Number);

        var parenthesized = Assert.Throws<SqlException>(() => Rows($"(SELECT TOP (2) v.id FROM {Table} AS v WHERE v.id <= 3 ORDER BY v.id DESC) EXCEPT {Two}"));
        Assert.Equal(156, parenthesized.Number);

        var last = Assert.Throws<SqlException>(() => Rows($"{Four} UNION (SELECT TOP (1) v.id FROM {Table} AS v WHERE v.id <= 3 ORDER BY v.id DESC)"));
        Assert.Equal(156, last.Number);
    }

    [Fact]
    public void ADerivedTableKeepsTheOrderingAndTheSliceOfTheOperand()
    {
        fixture.SkipIfUnavailable();

        Assert.Equal("3,4", Rows($"{Four} UNION SELECT sliced.* FROM (SELECT TOP (1) v.id FROM {Table} AS v WHERE v.id <= 3 ORDER BY v.id DESC) AS sliced"));
        Assert.Equal("3", Rows($"SELECT sliced.* FROM (SELECT TOP (2) v.id FROM {Table} AS v WHERE v.id <= 3 ORDER BY v.id DESC) AS sliced EXCEPT {Two}"));
        Assert.Equal("2,4", Rows($"{Four} UNION SELECT sliced.* FROM (SELECT v.id FROM {Table} AS v WHERE v.id <= 3 ORDER BY v.id DESC OFFSET 1 ROWS FETCH NEXT 1 ROWS ONLY) AS sliced"));
        Assert.Equal("1,2,4", Rows($"SELECT sliced.* FROM (SELECT v.id FROM {Table} AS v WHERE v.id <= 3 ORDER BY v.id DESC OFFSET 1 ROWS) AS sliced UNION {Four}"));
        Assert.Equal("1,3", Rows($"SELECT v.id FROM {Table} AS v WHERE v.id = 1 UNION (SELECT sliced.* FROM (SELECT TOP (1) v.id FROM {Table} AS v WHERE v.id <= 3 ORDER BY v.id DESC) AS sliced INTERSECT SELECT v.id FROM {Table} AS v WHERE v.id >= 2)"));
        Assert.Equal("3,4", Rows($"SELECT w.id FROM {Table} AS w WHERE w.id IN ({Four} UNION SELECT sliced.* FROM (SELECT TOP (1) v.id FROM {Table} AS v WHERE v.id <= 3 ORDER BY v.id DESC) AS sliced)"));
    }

    // ---- what the tool writes ------------------------------------------------------------

    private ConversionSource Entity => new()
    {
        Name = "SetOperandValue.java",
        ContentType = ConversionContentType.Java,
        Content = $$"""
            package shop;

            import jakarta.persistence.Column;
            import jakarta.persistence.Entity;
            import jakarta.persistence.Id;
            import jakarta.persistence.Table;

            @Entity
            @Table(name = "SetOperandValues", schema = "{{fixture.SchemaName}}")
            public class SetOperandValue {
                @Id
                @Column(name = "id")
                private Integer id;
            }
            """,
    };

    private const string HqlFour = "select v.id as id from SetOperandValue v where v.id = 4";

    private const string HqlUpToThree = "select v.id as id from SetOperandValue v where v.id <= 3";

    private const string HqlTwo = "select v.id as id from SetOperandValue v where v.id = 2";

    private ConversionResult Translate(ORMEnum target, string hql)
        => ConversionHandler.Convert(ORMEnum.Hibernate, target,
            [Entity, new ConversionSource { Name = "set-operand.jpql", ContentType = ConversionContentType.JpqlQuery, Content = hql }]);

    private static string Sql(ConversionResult result)
    {
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        return result.Sources.Single(s => s.ContentType == ConversionContentType.SqlQuery).Content;
    }

    /// <summary>The rows are those Hibernate 7.4.5 returns for the same HQL (the Java claims test).</summary>
    [Theory]
    [InlineData(HqlFour + " union " + HqlUpToThree + " order by v.id desc limit 1", "3,4")]
    [InlineData(HqlFour + " union (" + HqlUpToThree + " order by v.id desc limit 1)", "3,4")]
    [InlineData("(" + HqlUpToThree + " order by v.id desc limit 1) union " + HqlTwo, "2,3")]
    [InlineData(HqlUpToThree + " order by v.id desc limit 2 except " + HqlTwo, "3")]
    [InlineData(HqlFour + " union (" + HqlUpToThree + " order by v.id desc limit 1) union " + HqlTwo, "2,3,4")]
    [InlineData(HqlFour + " union (" + HqlUpToThree + " order by v.id desc limit 1 offset 1)", "2,4")]
    [InlineData("select w.id as id from SetOperandValue w where w.id in (" + HqlFour + " union " + HqlUpToThree + " order by v.id desc limit 1)", "3,4")]
    [InlineData(HqlFour + " union all " + HqlUpToThree + " order by 1 desc limit 1", "3,4")]
    [InlineData("select v.id from SetOperandValue v where v.id = 4 union all select v.id from SetOperandValue v where v.id <= 3 order by 1 desc limit 1", "3,4")]
    public void TheSqlTheToolWritesReturnsTheSliceOfTheOperand(string hql, string ids)
    {
        fixture.SkipIfUnavailable();

        // The SQL of a target whose language is SQL, and the native SQL a target writes where
        // its own language has no slice in an operand (decision 113): one builder writes both.
        Assert.Equal(ids, Rows(Sql(Translate(ORMEnum.Dapper, hql))));
        Assert.Equal(ids, Rows(Sql(Translate(ORMEnum.EclipseLink, hql))));
    }

    [Fact]
    public void AnOrderedSliceInAnOperandIsWrittenAsADerivedTable()
    {
        var sql = Sql(Translate(ORMEnum.Dapper, HqlFour + " union " + HqlUpToThree + " order by v.id desc limit 1"));

        Assert.Equal($"""
            SELECT v.id AS id
            FROM {fixture.SchemaName}.SetOperandValues AS v
            WHERE v.id = 4

            UNION

            SELECT sliced.*
            FROM (
                SELECT TOP (1) v.id AS id
                FROM {fixture.SchemaName}.SetOperandValues AS v
                WHERE v.id <= 3
                ORDER BY v.id DESC
            ) AS sliced
            """, sql, ignoreLineEndingDifferences: true);
    }

    [Fact]
    public void ALimitWithoutAnOrderingStaysInTheBareOperand()
    {
        var sql = Sql(Translate(ORMEnum.Dapper, HqlFour + " union " + HqlUpToThree + " limit 1"));

        Assert.Contains("SELECT TOP (1) v.id AS id", sql, StringComparison.Ordinal);
        Assert.DoesNotContain("sliced", sql, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(ORMEnum.Dapper)]
    [InlineData(ORMEnum.Hibernate)]
    [InlineData(ORMEnum.EclipseLink)]
    public void AnOrderingWithoutASliceInAnOperandIsDropped(ORMEnum target)
    {
        var result = Translate(target, HqlFour + " union " + HqlUpToThree + " order by v.id desc");

        Assert.DoesNotContain(result.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Fallback);
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss
            && r.Feature == QueryFeature.Ordering
            && r.Reason.Contains("The ordering of an operand of a set operation has no slice to decide", StringComparison.Ordinal));
        Assert.All(
            result.Sources.Where(s => s.ContentType is ConversionContentType.SqlQuery or ConversionContentType.JpqlQuery),
            s => Assert.DoesNotContain("order by", s.Content, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// A position is the item of the select list it names (hibernate/SetOperationChainClaimsTest),
    /// carried as the ordering by that item - the projected value, or its alias.
    /// </summary>
    [Theory]
    [InlineData("select v.id from SetOperandValue v order by 1 desc limit 1", "4")]
    [InlineData("select v.id as id from SetOperandValue v order by 1 desc limit 2", "3,4")]
    [InlineData("select 0 - v.id as negated, v.id as id from SetOperandValue v order by 2 desc limit 1", "-4")]
    public void APositionOrdersAPlainQueryByTheItemItNames(string hql, string first)
    {
        fixture.SkipIfUnavailable();

        Assert.Equal(first, Rows(Sql(Translate(ORMEnum.Dapper, hql))));
    }

    [Fact]
    public void APositionIsTheSelectItemItNames()
    {
        var sql = Sql(Translate(ORMEnum.Dapper, "select v.id from SetOperandValue v where v.id = 4 union all select v.id from SetOperandValue v where v.id <= 3 order by 1 desc limit 1"));

        Assert.Contains("ORDER BY v.id DESC", sql, StringComparison.Ordinal);
        Assert.Contains("sliced", sql, StringComparison.Ordinal);
    }

    /// <summary>
    /// A position that names nothing the representation orders by decides, under a slice,
    /// which rows are kept: the query is refused - in the text and on the query object alike -,
    /// and without a slice the key is the loss it was.
    /// </summary>
    [Theory]
    [InlineData("select v.id from SetOperandValue v order by 2 desc limit 1", true)]
    [InlineData(HqlFour + " union all " + HqlUpToThree + " order by 3 desc limit 1", true)]
    [InlineData("select v from SetOperandValue v order by 1 desc limit 1", true)]
    [InlineData("select v.id from SetOperandValue v order by 2 desc", false)]
    public void APositionThatNamesNothingIsRefusedUnderASlice(string hql, bool sliced)
    {
        var result = Translate(ORMEnum.Dapper, hql);

        if (sliced)
        {
            Assert.DoesNotContain(result.Sources, s => s.ContentType == ConversionContentType.SqlQuery);
            Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure
                && r.Feature == QueryFeature.Ordering
                && r.Reason.Contains("so without the key it would keep other rows", StringComparison.Ordinal));
        }
        else
        {
            Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
            Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Loss
                && r.Feature == QueryFeature.Ordering
                && r.Reason.Contains("the position '2'", StringComparison.Ordinal));
        }
    }

    /// <summary>The slice set on the query object decides which rows a lost key leaves as much as limit does.</summary>
    [Fact]
    public void ALostKeyUnderTheSliceOfTheQueryObjectIsRefused()
    {
        var repository = new ConversionSource
        {
            Name = "Values.java",
            ContentType = ConversionContentType.Java,
            Content = """
                package shop;

                import jakarta.persistence.EntityManager;
                import java.util.List;

                public class Values {
                    public static List<?> top(EntityManager em) {
                        return em.createQuery("select v.id from SetOperandValue v order by 2 desc").setMaxResults(1).getResultList();
                    }
                }
                """,
        };

        var result = ConversionHandler.Convert(ORMEnum.Hibernate, ORMEnum.Dapper, [Entity, repository]);

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure
            && r.Feature == QueryFeature.Ordering
            && r.Reason.Contains("setFirstResult or setMaxResults", StringComparison.Ordinal));
    }

    [Fact]
    public void AnOperandWhoseColumnsShareANameIsRefused()
    {
        var result = Translate(ORMEnum.Dapper,
            "select v.id as id, w.id as id from SetOperandValue v, SetOperandValue w where v.id <= 3 order by v.id desc limit 1 union select v.id as id, v.id as other from SetOperandValue v where v.id = 4");

        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Failure
            && r.Feature == QueryFeature.Pagination
            && r.Reason.Contains("two columns of the operand are named 'id'", StringComparison.Ordinal));
    }
}
