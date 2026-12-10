using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EFCoreWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;

namespace Tests.Combined;

/// <summary>
/// The generated method holds the query alone, its values parameters; what the member around
/// a LINQ query does besides handing it over moves to the caller and is said: a local the
/// member computes before the query, which becomes a parameter, a guard that may return
/// before the query, and a condition the query stands under - each a <c>Loss</c> by name.
/// </summary>
public class WorkAroundTheQueryTest
{
    private static EntityMap Products()
    {
        var id = new Property { Name = "ProductId", Type = LangType.Scalar(ScalarType.Int) };
        var name = new Property { Name = "ProductName", Type = LangType.Scalar(ScalarType.String) };
        return new EntityMap
        {
            Entity = new Entity { Name = "Product", Properties = [id, name] },
            Table = "Products",
            PropertyMaps = [new PropertyMap { Property = id, ColumnName = "ProductId" }, new PropertyMap { Property = name, ColumnName = "ProductName" }],
        };
    }

    private static IReadOnlyList<ConversionRecord> Losses(string member)
    {
        var builder = new DapperSqlQueryBuilder { EntityMaps = [Products()] };
        new EFCoreLinqQueryParser(() => builder).Parse(ConversionContentType.CSharpQuery, member, [Products()]);
        var artifacts = builder.Build();

        Assert.NotEmpty(artifacts);
        Assert.DoesNotContain(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
        return [.. builder.Records.Where(r => r.Kind == ConversionRecordKind.Loss)];
    }

    [Fact]
    public void AGuardAndALocalComputedBeforeTheQueryAreSaid()
    {
        var losses = Losses("""
            public List<Product> Query(string text)
            {
                if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
                    return new List<Product>();
                var pattern = "%" + text.Trim() + "%";
                return ctx.Set<Product>().Where(p => EF.Functions.Like(p.ProductName, pattern)).ToList();
            }
            """);

        Assert.Contains(losses, r => r.Feature == QueryFeature.QueryParameter
            && r.Reason.Contains("'pattern', a local the member computes before the query as '\"%\" + text.Trim() + \"%\"'"));
        Assert.Contains(losses, r => r.Reason.Contains("runs 'if (string.IsNullOrWhiteSpace(text) || text.Length < 3) return") && r.Reason.Contains("before the query, which may return or throw without running it"));
    }

    [Fact]
    public void AValueComputedFromAServiceIsSaid()
    {
        var losses = Losses("""
            public List<Product> Query()
            {
                var cutoff = clock.GetUtcNow().UtcDateTime.AddDays(-30).Year;
                return ctx.Set<Product>().Where(p => p.ProductId < cutoff).ToList();
            }
            """);

        Assert.Contains(losses, r => r.Feature == QueryFeature.QueryParameter && r.Reason.Contains("'cutoff', a local the member computes before the query"));
    }

    [Fact]
    public void AQueryUnderAConditionIsSaid()
    {
        var losses = Losses("""
            public List<Product> Query(bool all, int id)
            {
                if (!all)
                {
                    return ctx.Set<Product>().Where(p => p.ProductId == id).ToList();
                }

                return new List<Product>();
            }
            """);

        Assert.Contains(losses, r => r.Reason.Contains("The query stands under 'if (!all)'"));
    }

    [Fact]
    public void AQueryOverTheParametersOfItsMemberAloneSaysNothing()
    {
        var losses = Losses("""
            public List<Product> Query(string pattern)
            {
                logger.LogInformation("searching");
                return ctx.Set<Product>().Where(p => EF.Functions.Like(p.ProductName, pattern)).ToList();
            }
            """);

        Assert.Empty(losses);
    }
}
