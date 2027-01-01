using Experiments.Drivers;

namespace Experiments.Drivers.Tests;

public class CoreTests
{
    /// <summary>The identifier of a cell is `c` and ten hexadecimal digits of the SHA-256 of `input|target|variant`. The value was computed with sha256sum.</summary>
    [Fact]
    public void CellIdIsTheHashOfInputTargetAndVariant()
    {
        Assert.Equal("c8dca64efe7", Cell.IdOf("shop/Filtering-Dapper", "EFCore", "schema"));
        Assert.NotEqual(Cell.IdOf("shop/Filtering-Dapper", "EFCore", "schema"), Cell.IdOf("shop/Filtering-Dapper", "EFCore", "no-schema"));
        Assert.Equal("c8dca64efe7-model-a-2", Ledger.AttemptId("c8dca64efe7", "model-a", 2));
    }

    /// <summary>SplitMix64 gives its published first values for the seed 0.</summary>
    [Fact]
    public void GeneratorIsSplitMix64()
    {
        var random = new Prng(0);
        Assert.Equal(0xE220A8397B1DCDAFUL, random.Next());
        Assert.Equal(0x6E789E6AA1B965F4UL, random.Next());
        Assert.Equal(0x06C45D188009454FUL, random.Next());
    }

    /// <summary>The shuffle and the bounded draw give the values a second implementation in another runtime gave for the same seeds.</summary>
    [Fact]
    public void ShuffleAndBoundedDrawAreReproducible()
    {
        var items = Enumerable.Range(0, 20).ToList();
        Prng.From("test").Shuffle(items);
        Assert.Equal([8, 5, 16, 6, 1, 17, 14, 12, 9, 11, 4, 10, 15, 0, 19, 2, 7, 3, 13, 18], items);

        var random = Prng.From("20261208|bootstrap");
        Assert.Equal([1, 4, 0, 6, 0, 3, 4, 6, 5, 0], Enumerable.Range(0, 10).Select(_ => random.Below(7)).ToList());
    }

    [Fact]
    public void QuantileInterpolatesBetweenOrderStatistics()
    {
        double[] values = [10, 20, 30];
        Assert.Equal(20, Stats.Quantile(values, 0.5));
        Assert.Equal(15, Stats.Quantile(values, 0.25));
        Assert.Equal(25, Stats.Quantile(values, 0.75));
        Assert.Equal(12.5, Stats.Quantile([10, 15], 0.5));
    }

    /// <summary>A table is read by its header with CRLF or LF, keeps a column the tool does not know, and is written with LF.</summary>
    [Fact]
    public void TableKeepsUnknownColumnsAndWritesLf()
    {
        var table = Tsv.Parse("attempt\textra\tstatus\r\na-1\tkept\t\r\na-2\r\n", "test");
        Assert.Equal(2, table.Rows.Count);
        Assert.Equal("kept", table.Rows[0]["extra"]);
        Assert.Equal(string.Empty, table.Rows[1]["status"]);

        table.Rows[1]["status"] = "ok";
        table.Rows[1]["note"] = "a\ttab and\r\na line break";
        Assert.Equal("attempt\textra\tstatus\tnote\na-1\tkept\t\t\na-2\t\tok\ta tab and a line break\n", table.ToString());

        var folder = Path.Combine(Path.GetTempPath(), "exp-tests-" + Guid.NewGuid().ToString("N"));
        try
        {
            var file = Path.Combine(folder, "table.tsv");
            table.Write(file);
            Assert.DoesNotContain((byte)'\r', File.ReadAllBytes(file));
            Assert.Equal([Path.GetFileName(file)], Directory.GetFiles(folder).Select(Path.GetFileName));
            Assert.Equal(table.ToString(), Tsv.Read(file).ToString());
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>The hash of a prompt is taken over LF, whatever line endings the checkout gave the file.</summary>
    [Fact]
    public void HashIsTakenOverLf()
    {
        Assert.Equal(Text.Sha256("a\nb\n"), Text.Sha256("a\r\nb\r\n"));
        Assert.Equal(Text.Sha256("a\nb\n"), Text.Sha256("﻿a\nb\n"));
        Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", Text.Sha256("abc"));
    }

    [Fact]
    public void ReplyIsReadWithToleratedMarkers()
    {
        var reply = Reply.Parse(string.Join("\r\n",
            "**FILE: Product.cs | CSharpEntity**",
            "```csharp",
            "class Product { }",
            "// REPORT: inside a block is code",
            "```",
            "> `FILE: Query.cs | CSharpQuery`",
            "~~~~",
            "```",
            "~~~~",
            "## REPORT:",
            "```json",
            "{ \"model\": \"m\", \"toolsUsed\": [], \"sourcesConsulted\": [\"a page\"], \"assumptions\": [\"keys are integers\", \"\"], }",
            "```",
            string.Empty));
        Assert.Equal([("Product.cs", "CSharpEntity"), ("Query.cs", "CSharpQuery")], reply.Files);
        Assert.True(reply.HasReportLine);
        Assert.False(reply.EndsInsideFence);
        Assert.NotNull(reply.Report);
        Assert.Empty(reply.ReportList("toolsUsed"));
        Assert.Equal(["a page"], reply.ReportList("sourcesConsulted"));
        Assert.Equal(["keys are integers"], reply.ReportList("assumptions"));

        var cut = Reply.Parse("FILE: Product.cs | CSharpEntity\n```csharp\nclass Product {");
        Assert.True(cut.EndsInsideFence);
        Assert.False(cut.HasReportLine);
    }

    [Theory]
    [InlineData("agrees", "", "correct")]
    [InlineData("agrees", "no", "correct")]
    [InlineData("failed", "", "rejected")]
    [InlineData("missing", "yes", "not delivered")]
    [InlineData("differs", "", "")]
    [InlineData("differs", "yes", "unresolved")]
    [InlineData("differs", "yes,yes", "flagged error")]
    [InlineData("differs", "no", "unresolved")]
    [InlineData("differs", "no,no", "silent error")]
    [InlineData("differs", "yes,no", "unresolved")]
    [InlineData("differs", "yes,no,yes", "flagged error")]
    [InlineData("differs", "yes,no,no", "silent error")]
    [InlineData("differs", "no,no,yes", "silent error")]
    [InlineData("differs", "yes,yes,no,no", "unresolved")]
    [InlineData("", "", "")]
    public void OutcomeFollowsTheTableOfTheMethod(string status, string named, string outcome) =>
        Assert.Equal(outcome, Items.Outcome(status, Arguments.Split(named)));
}
