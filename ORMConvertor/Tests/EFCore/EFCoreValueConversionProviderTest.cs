using Microsoft.EntityFrameworkCore;

namespace Tests.EFCore;

/// <summary>
/// What a value converter of EF Core 10.0.10 does to the SQL of a query over the property,
/// measured by its own query pipeline without a connection (the third level of decision 027) -
/// the fact the refusal of a query reading a converted property rests on (decision 223): the
/// provider compares the column with the converted value, so the query works with the value
/// the converter makes of the object's, not with the object's - 10 becomes 1000 cents.
/// </summary>
public class EFCoreValueConversionProviderTest
{
    public class ConvertedProduct
    {
        public int Id { get; set; }

        public decimal Price { get; set; }
    }

    private sealed class ConvertingContext(DbContextOptions<ConvertingContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
            => modelBuilder.Entity<ConvertedProduct>().Property(p => p.Price).HasConversion(v => (long)(v * 100), v => v / 100m);
    }

    [Fact]
    public void TheColumnIsComparedWithTheConvertedValue()
    {
        var options = new DbContextOptionsBuilder<ConvertingContext>()
            .UseSqlServer()
            .EnableServiceProviderCaching(false)
            .Options;
        using var context = new ConvertingContext(options);

        var sql = context.Set<ConvertedProduct>().Where(p => p.Price > 10m).ToQueryString();

        Assert.Contains("[Price] > CAST(1000 AS bigint)", sql, StringComparison.Ordinal);
    }
}
