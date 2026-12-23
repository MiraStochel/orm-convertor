using AbstractWrappers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Model;
using OrmConvertor;
using System.Text.RegularExpressions;
using Tests.Database;
using Tests.Verification;

namespace Tests.Combined;

/// <summary>
/// A query as a whole file (decision 267). The .NET files of every category are compiled as
/// they are, with nothing around them but the implicit usings of a project; the Java files are
/// compiled by the Java suite and only read here.
/// </summary>
public class WholeFileTest
{
    public static TheoryData<ORMEnum, ORMEnum> Directions()
    {
        var data = new TheoryData<ORMEnum, ORMEnum>();
        foreach (var source in Enum.GetValues<ORMEnum>())
        {
            foreach (var target in Enum.GetValues<ORMEnum>())
            {
                data.Add(source, target);
            }
        }

        return data;
    }

    private static bool IsMethod(ConversionContentType type)
        => type is ConversionContentType.CSharpQuery or ConversionContentType.CSharpLinqQuery or ConversionContentType.JavaQuery;

    /// <summary>Every category the source states, in one conversion: a project of one set of entities and many queries.</summary>
    private static ConversionResult Convert(ORMEnum source, ORMEnum target, bool wholeFiles)
        => ConversionHandler.Convert(
            source,
            target,
            [
                .. QueryShapeInputs.MappingUnits(source),
                .. QueryShapeInputs.Categories.Where(shape => shape.Sources.ContainsKey(source)).SelectMany(shape => shape.Sources[source]),
            ],
            QueryShapeInputs.CatalogFor(source, target),
            wholeFiles: wholeFiles);

    [Theory]
    [MemberData(nameof(Directions))]
    public void TheFilesOfEveryCategoryStandAlone(ORMEnum source, ORMEnum target)
    {
        var bare = Convert(source, target, wholeFiles: false);
        var whole = Convert(source, target, wholeFiles: true);

        // The choice wraps the methods and changes nothing else.
        Assert.Equal(bare.Records.Select(record => record.Reason), whole.Records.Select(record => record.Reason));
        Assert.Equal(bare.Sources.Select(unit => (unit.Name, unit.ContentType)), whole.Sources.Select(unit => (unit.Name, unit.ContentType)));
        var entities = new List<string>();
        var files = new List<string>();
        foreach (var (method, file) in bare.Sources.Zip(whole.Sources))
        {
            if (IsMethod(method.ContentType))
            {
                Assert.Contains(method.Content.TrimEnd(), file.Content);
                files.Add(file.Content);
                continue;
            }

            Assert.Equal(method.Content, file.Content);
            if (method.ContentType is ConversionContentType.CSharpEntity or ConversionContentType.JavaEntity)
            {
                entities.Add(file.Content);
            }
        }

        Assert.NotEmpty(files);
        var names = files.Select(TypeOf).ToList();
        Assert.Equal(names.Count, names.Distinct().Count());

        IReadOnlyList<MetadataReference>? references = target switch
        {
            ORMEnum.Dapper => GeneratedQueryCompiler.DapperConsumerReferences,
            ORMEnum.EFCore => GeneratedQueryCompiler.EFCoreConsumerReferences,
            ORMEnum.NHibernate => GeneratedQueryCompiler.NHibernateConsumerReferences,
            _ => null,
        };
        if (references is null)
        {
            var packages = entities.Concat(files).Select(file => Regex.Match(file, @"(?m)^package ([\w.]+);").Groups[1].Value).Distinct();
            Assert.Single(packages);
            return;
        }

        var result = Common.Compilation.CSharpSourceCompiler.Compile(
            "WholeFiles", entities.Concat(files).Prepend(GeneratedQueryCompiler.ConsumerPreamble), references);
        Assert.True(result.Success, string.Join(Environment.NewLine, result.Errors.Take(8)));
    }

    /// <summary>The name of the one type the file declares at its top level, which is the name of its file.</summary>
    private static string TypeOf(string file)
        => file.Contains("public static class ", StringComparison.Ordinal)
            ? Assert.Single(CSharpSyntaxTree.ParseText(file).GetCompilationUnitRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>(), type => type.Parent is not BaseTypeDeclarationSyntax).Identifier.Text
            : Assert.Single(Regex.Matches(file, @"(?m)^public (?:final class|interface) (\w+) \{")).Groups[1].Value;

    [Fact]
    public void TheTypeStepsAsideForAnEntityOfItsName()
    {
        const string source = """
            namespace Shop;
            public class FindAllQuery { public int Id { get; set; } }
            """;
        var result = ConversionHandler.Convert(
            ORMEnum.Dapper,
            ORMEnum.Dapper,
            [
                new ConversionSource { Name = "FindAllQuery.cs", ContentType = ConversionContentType.CSharp, Content = source },
                new ConversionSource { Name = "FindAll.sql", ContentType = ConversionContentType.SqlQuery, Content = "SELECT Id FROM FindAllQuery" },
            ],
            wholeFiles: true);

        var file = Assert.Single(result.Sources, unit => unit.ContentType == ConversionContentType.CSharpQuery).Content;
        Assert.Contains("namespace Shop;", file);
        Assert.True(file.Contains("public static class FindAllQuery02", StringComparison.Ordinal), file);
    }

    /// <summary>An entity spelled like a type of the library is what its name means in the file, so the library type is not imported over it.</summary>
    [Fact]
    public void AnEntityNamedLikeALibraryTypeIsNotHidden()
    {
        const string method = "public static TypedQuery<Duration> q(EntityManager em) { return em.createQuery(\"select d from Duration d\", Duration.class); }";
        string[] library = ["jakarta.persistence.EntityManager", "jakarta.persistence.TypedQuery", .. AbstractWrappers.QueryFile.JavaTypes];

        var same = AbstractWrappers.QueryFile.Java(method, "public final class", "Q", "shop", library, ["shop.Duration"]);
        Assert.DoesNotContain("Duration;", same, StringComparison.Ordinal);

        var other = AbstractWrappers.QueryFile.Java(method, "public final class", "Q", "shop", library, ["shop.Order", "plan.Duration"]);
        Assert.Contains("import plan.Duration;", other, StringComparison.Ordinal);
        Assert.DoesNotContain("java.time.Duration", other, StringComparison.Ordinal);
    }
}
