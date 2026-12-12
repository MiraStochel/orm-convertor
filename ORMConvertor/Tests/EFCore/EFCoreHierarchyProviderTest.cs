using Microsoft.EntityFrameworkCore;

namespace Tests.EFCore;

/// <summary>
/// What EF Core 10.0.10 reads for a class that derives from another, measured by its own query
/// pipeline without a connection (the third level of decision 027) - the facts the refusal of a
/// query over a subclass rests on (decision 230). Where the base class is an entity type of the
/// model, the two are one hierarchy in one table: a query over the derived class reads the
/// rows of the base class's table its discriminator names, and IgnoreQueryFilters() does not
/// lift that. Where the model does not hold the base class - no set and no configuration
/// names it -, there is no hierarchy: the derived class reads its own table with the members
/// it inherits as its own columns.
/// </summary>
public class EFCoreHierarchyProviderTest
{
    public class Party
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
    }

    public class Buyer : Party
    {
        public int CreditLimit { get; set; }
    }

    private sealed class HierarchyContext(DbContextOptions<HierarchyContext> options, bool withBase) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            if (withBase)
            {
                modelBuilder.Entity<Party>();
            }

            modelBuilder.Entity<Buyer>();
        }
    }

    private static string Sql(Func<HierarchyContext, IQueryable> query, bool withBase)
    {
        var options = new DbContextOptionsBuilder<HierarchyContext>()
            .UseSqlServer()
            .EnableServiceProviderCaching(false)
            .Options;
        using var context = new HierarchyContext(options, withBase);
        return query(context).ToQueryString();
    }

    [Fact]
    public void ADerivedClassOfAnEntityTypeReadsTheRowsOfItsDiscriminatorFromTheBaseTable()
    {
        var sql = Sql(ctx => ctx.Set<Buyer>().Where(b => b.CreditLimit > 5), withBase: true);

        Assert.Contains("FROM [Party] AS [p]", sql, StringComparison.Ordinal);
        Assert.Contains("[p].[Discriminator] = N'Buyer'", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void IgnoreQueryFiltersDoesNotLiftTheDiscriminator()
    {
        var sql = Sql(ctx => ctx.Set<Buyer>().IgnoreQueryFilters().Where(b => b.CreditLimit > 5), withBase: true);

        Assert.Contains("[p].[Discriminator] = N'Buyer'", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void TheBaseClassOfTheHierarchyReadsEveryRow()
    {
        var sql = Sql(ctx => ctx.Set<Party>().Where(p => p.Id > 5), withBase: true);

        Assert.Contains("FROM [Party] AS [p]", sql, StringComparison.Ordinal);
        Assert.DoesNotContain("[Discriminator] =", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void ADerivedClassOfAClassTheModelDoesNotHoldReadsItsOwnTableWithTheInheritedMembers()
    {
        var sql = Sql(ctx => ctx.Set<Buyer>().Where(b => b.Name == "a"), withBase: false);

        Assert.Contains("FROM [Buyer] AS [b]", sql, StringComparison.Ordinal);
        Assert.Contains("[b].[Name] = N'a'", sql, StringComparison.Ordinal);
        Assert.DoesNotContain("Discriminator", sql, StringComparison.Ordinal);
    }
}
