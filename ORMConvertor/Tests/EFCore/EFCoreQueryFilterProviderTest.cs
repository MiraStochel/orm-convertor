using Microsoft.EntityFrameworkCore;

namespace Tests.EFCore;

/// <summary>
/// What a global query filter of EF Core 10.0.10 does to the SQL of a query, measured by its
/// own query pipeline without a connection (the third level of decision 027) - the facts the
/// refusal of a query over a filtered entity rests on (decision 222): the filter stands in every
/// query over the entity, in a subquery too; IgnoreQueryFilters() without arguments switches
/// every filter of the query off; with the names of filters, only those.
/// </summary>
public class EFCoreQueryFilterProviderTest
{
    public class FilteredCustomer
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
    }

    public class FilteredOrder
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public int CompanyId { get; set; }

        public bool IsDeleted { get; set; }
    }

    private sealed class FilteringContext(DbContextOptions<FilteringContext> options, bool named) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FilteredCustomer>();
            if (named)
            {
                modelBuilder.Entity<FilteredOrder>()
                    .HasQueryFilter("Tenant", o => o.CompanyId == 7)
                    .HasQueryFilter("SoftDelete", o => !o.IsDeleted);
            }
            else
            {
                modelBuilder.Entity<FilteredOrder>().HasQueryFilter(o => o.CompanyId == 7);
            }
        }
    }

    private static string Sql(Func<FilteringContext, IQueryable> query, bool named = false)
    {
        var options = new DbContextOptionsBuilder<FilteringContext>()
            .UseSqlServer()
            .EnableServiceProviderCaching(false)
            .Options;
        using var context = new FilteringContext(options, named);
        return query(context).ToQueryString();
    }

    [Fact]
    public void TheFilterStandsInEveryQueryOverTheEntity()
    {
        var sql = Sql(ctx => ctx.Set<FilteredOrder>().Where(o => o.Id > 5));

        Assert.Contains("[CompanyId] = 7", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void TheFilterStandsInASubqueryOverTheEntity()
    {
        var sql = Sql(ctx => ctx.Set<FilteredCustomer>().Where(c => ctx.Set<FilteredOrder>().Any(o => o.CustomerId == c.Id)));

        Assert.Contains("[CompanyId] = 7", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void IgnoreQueryFiltersSwitchesEveryFilterOff()
    {
        Assert.DoesNotContain("[CompanyId] = 7", Sql(ctx => ctx.Set<FilteredOrder>().IgnoreQueryFilters().Where(o => o.Id > 5)), StringComparison.Ordinal);
        Assert.DoesNotContain("[CompanyId] = 7", Sql(ctx => ctx.Set<FilteredCustomer>().IgnoreQueryFilters().Where(c => ctx.Set<FilteredOrder>().Any(o => o.CustomerId == c.Id))), StringComparison.Ordinal);
    }

    [Fact]
    public void IgnoreQueryFiltersWithANameSwitchesOnlyThatOneOff()
    {
        var sql = Sql(ctx => ctx.Set<FilteredOrder>().IgnoreQueryFilters(["Tenant"]).Where(o => o.Id > 5), named: true);

        Assert.DoesNotContain("[CompanyId] = 7", sql, StringComparison.Ordinal);
        Assert.Contains("[IsDeleted] = CAST(0 AS bit)", sql, StringComparison.Ordinal);
    }
}
