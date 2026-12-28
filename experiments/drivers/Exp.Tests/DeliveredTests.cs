using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

public class DeliveredTests
{
    [Fact]
    public void TheSourceIsReadWithoutItsKeysValuesContextsAndRepositories()
    {
        using var workspace = new Workspace();
        var files = Directory.CreateDirectory(workspace.PathOf("inputs", "u", "A", "files")).FullName;
        void Source(string name, string text) => File.WriteAllText(Path.Combine(files, name), text);
        Source("Shop.cs", """
            // class Commented { }
            public class Order { public string Brace = "}"; public class Nested { } }
            [Owned] public class Address { }
            public class ShopContext : DbContext { }
            """);
        Source("OrderQueries.cs", """
            public class OrderQueries
            {
                public List<Order> FindAll() { return cn.Query<Order>("SELECT 1"); }
                public Order One(int id) => connection.QuerySingle<Order>("SELECT 2");
                public string Helper(int id) { return "text"; }
            }
            """);
        Source("Item.java", """
            @Entity @IdClass(ItemKey.class) @NamedQuery(name = "Item.all", query = "FROM Item") public class Item { }
            class ItemKey { }
            """);
        Source("FindOne.sql", "SELECT 1");
        Source("ItemMapper.query.java", "interface ItemMapper { }");
        Source("ItemMapper.xml", """<mapper><select id="findItem" resultType="Item">SELECT 1</select></mapper>""");

        var units = SourceUnits.Of(workspace.PathOf("inputs", "u", "A"))!;
        Assert.Equal(["Item", "Order"], units.Classes.Order());
        Assert.Equal(["FindAll", "FindOne", "Item.all", "One", "findItem"], units.Queries.Order(StringComparer.Ordinal));
        Assert.Null(SourceUnits.Of(workspace.PathOf("inputs", "u", "none")));

        Assert.Equal(0, workspace.Exp("inputs", "units", "u/A"));
        Assert.Contains("u/A\tclass\tOrder\n", workspace.Out.ToString());
        Assert.Contains("u/A\tquery\tfindItem\n", workspace.Out.ToString());
    }

    private static readonly SourceUnits Source = new(["Order", "Item"], ["FindAll", "FindOne", "Count"]);

    private static Reply Of(params (string Name, string Role, string Text)[] files) =>
        Reply.Parse(string.Concat(files.Select(file => $"FILE: {file.Name} | {file.Role}\n```\n{file.Text}\n```\n")) + "REPORT:\n```json\n{ \"assumptions\": [\"class Item\"] }\n```\n");

    [Fact]
    public void AnItemTheJudgeFoundIsDeliveredAndAQueryWithoutAnItemIsFoundByName()
    {
        var reply = Of(("Order.cs", "CSharpEntity", "public class Order { }"), ("Q.cs", "CSharpQuery", "public int CountAsync() => 1;"));
        Assert.Equal(new Delivered(1, 2, 2, 3), Delivered.Of(Source, reply, [("FindAll", Items.Differs), ("FindOne_1", Items.Missing)]));
        // A reply without a file delivers nothing, whatever the judge calls the failure.
        Assert.Equal(new Delivered(0, 2, 0, 3), Delivered.Of(Source, Of(), [("FindAll", Items.Failed), ("FindOne", Items.Failed)]));
    }

    [Fact]
    public void WithoutItemsTheFilesAreCountedAndTwoFormsOfAQueryOnce()
    {
        var pair = Of(("Order.cs", "CSharpEntity", "public class Order { }\npublic class Item { }"),
            ("A01Query.cs", "CSharpQuery", "x"), ("A01LinqQuery.cs", "CSharpLinqQuery", "x"), ("B.cs", "CSharpLinqQuery", "x"));
        Assert.Equal(new Delivered(2, 2, 2, 3), Delivered.Of(Source, pair, []));
        // One file with every query is not one query, and more files than queries are no more than all.
        Assert.Equal(3, Delivered.Of(Source, Of(("All.java", "JavaQuery", "FindAll() FindOne() Count()")), []).Queries);
        Assert.True(Delivered.Of(Source, Of([("E.cs", "CSharpEntity", "record Order; class Item { }"), .. Enumerable.Range(0, 5).Select(i => ($"F{(char)('a' + i)}.cs", "CSharpQuery", "x"))]), []).Complete);
    }

    [Fact]
    public void ABlockCutByTheEndOfTheReplyCountsAsFarAsItGoes()
    {
        var reply = Reply.Parse("FILE: Order.cs | CSharpEntity\n```csharp\npublic class Order\n{");
        Assert.Equal(["public class Order\n{"], reply.Contents);
        Assert.Equal(1, Delivered.Of(Source, reply, []).Classes);
    }
}
