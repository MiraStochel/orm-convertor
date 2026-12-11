using Microsoft.EntityFrameworkCore;

namespace Tests.EFCore;

/// <summary>
/// What <c>HasPrincipalKey</c> of EF Core 10.0.10 does to the join a navigation makes, measured
/// by its own query pipeline without a connection (the third level of decision 027) - the fact
/// the refusal of a query that navigates such a relation rests on (decision 226): the join
/// compares the foreign key with the property the call names, not with the primary key, from
/// the reference as from the collection.
/// </summary>
public class EFCorePrincipalKeyProviderTest
{
    public class Payer
    {
        public int Id { get; set; }

        public string Code { get; set; } = "";

        public string Name { get; set; } = "";

        public List<Bill> Bills { get; set; } = [];
    }

    public class Bill
    {
        public int Id { get; set; }

        public string PayerCode { get; set; } = "";

        public Payer Payer { get; set; } = null!;
    }

    private sealed class BillingContext(DbContextOptions<BillingContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payer>();
            modelBuilder.Entity<Bill>().HasOne(b => b.Payer).WithMany(p => p.Bills).HasForeignKey(b => b.PayerCode).HasPrincipalKey(p => p.Code);
        }
    }

    private static BillingContext Context()
        => new(new DbContextOptionsBuilder<BillingContext>().UseSqlServer().EnableServiceProviderCaching(false).Options);

    [Fact]
    public void TheReferenceJoinsOntoThePrincipalKey()
    {
        using var context = Context();

        var sql = context.Set<Bill>().Select(b => new { b.Id, b.Payer.Name }).ToQueryString();

        Assert.Contains("ON [b].[PayerCode] = [p].[Code]", sql, StringComparison.Ordinal);
    }

    [Fact]
    public void TheCollectionJoinsOntoThePrincipalKey()
    {
        using var context = Context();

        var sql = context.Set<Payer>().SelectMany(p => p.Bills).ToQueryString();

        Assert.Contains("ON [p].[Code] = [b].[PayerCode]", sql, StringComparison.Ordinal);
    }
}
