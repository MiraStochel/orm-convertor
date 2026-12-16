using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using Model;
using OrmConvertor;

namespace Tests.EFCore;

/// <summary>
/// A context that applies configurations the input does not hold (decision 251):
/// <c>ApplyConfigurationsFromAssembly</c> applies every configuration of the application's
/// assembly, and an <c>ApplyConfiguration</c> of a class the input lacks applies one the
/// reading cannot see. Either may state the table, a column, a filter or a conversion of an
/// entity, so the mapping of such an entity carries what the input states with an
/// incompleteness record, and a query over it is refused; an entity whose configuration the
/// input holds is read from it as before.
/// </summary>
public class EFCoreConfigurationOutsideTheInputTest
{
    private static readonly ConversionSource Entities = new()
    {
        Name = "Shop.cs",
        ContentType = ConversionContentType.CSharp,
        Content = """
            namespace Shop;

            public class ShopCustomer
            {
                public int CustomerId { get; set; }
                public string Name { get; set; }
            }

            public class ShopProduct
            {
                public int ProductId { get; set; }
                public string ProductName { get; set; }
            }
            """,
    };

    private static readonly ConversionSource ProductConfiguration = new()
    {
        Name = "ShopProductConfiguration.cs",
        ContentType = ConversionContentType.CSharp,
        Content = """
            using Microsoft.EntityFrameworkCore;
            using Microsoft.EntityFrameworkCore.Metadata.Builders;

            namespace Shop;

            public class ShopProductConfiguration : IEntityTypeConfiguration<ShopProduct>
            {
                public void Configure(EntityTypeBuilder<ShopProduct> builder)
                {
                    builder.HasKey(p => p.ProductId);
                    builder.Property(p => p.ProductName).HasMaxLength(100);
                }
            }
            """,
    };

    private static readonly ConversionSource Queries = new()
    {
        Name = "Queries.cs",
        ContentType = ConversionContentType.CSharp,
        Content = """
            public List<ShopCustomer> FindCustomersByName(string name)
            {
                return ctx.ShopCustomers.Where(c => c.Name == name).ToList();
            }

            public List<ShopProduct> FindProductsByName(string name)
            {
                return ctx.ShopProducts.Where(p => p.ProductName == name).ToList();
            }
            """,
    };

    private static ConversionSource Context(string registration) => new()
    {
        Name = "ShopContext.cs",
        ContentType = ConversionContentType.CSharp,
        Content = $$"""
            using Microsoft.EntityFrameworkCore;

            namespace Shop;

            public class ShopContext : DbContext
            {
                public DbSet<ShopCustomer> ShopCustomers => Set<ShopCustomer>();
                public DbSet<ShopProduct> ShopProducts => Set<ShopProduct>();

                protected override void OnModelCreating(ModelBuilder modelBuilder)
                {
                    modelBuilder.Entity<ShopCustomer>().HasKey(c => c.CustomerId);
                    {{registration}}
                }
            }
            """,
    };

    private static ConversionResult Translate(string registration, bool customerConfiguredInline = false)
    {
        var context = Context(registration);
        if (!customerConfiguredInline)
        {
            context = new ConversionSource
            {
                Name = context.Name,
                ContentType = context.ContentType,
                Content = context.Content.Replace("modelBuilder.Entity<ShopCustomer>().HasKey(c => c.CustomerId);", string.Empty, StringComparison.Ordinal),
            };
        }

        return ConversionHandler.Convert(ORMEnum.EFCore, ORMEnum.Dapper, [Entities, context, ProductConfiguration, Queries]);
    }

    private static bool Refuses(ConversionResult result, string entity)
        => result.Records.Any(r => r.Kind == ConversionRecordKind.Failure
            && r.Feature == QueryFeature.Filtering
            && r.Reason.Contains($"reads the entity '{entity}', whose model the source may complete by a configuration the input does not hold", StringComparison.Ordinal));

    [Fact]
    public void FromTheAssemblyAnEntityWithoutAConfigurationInTheInputIsRefused()
    {
        var result = Translate("modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopContext).Assembly);");

        Assert.True(Refuses(result, "ShopCustomer"));
        Assert.False(Refuses(result, "ShopProduct"));
        Assert.Contains(result.Records, r => r.Kind == ConversionRecordKind.Incompleteness
            && r.Entity == "ShopCustomer"
            && r.Reason.Contains("ApplyConfigurationsFromAssembly in 'ShopContext'", StringComparison.Ordinal));
        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Incompleteness && r.Entity == "ShopProduct");
        Assert.Single(result.Sources, s => s.ContentType == ConversionContentType.SqlQuery);
    }

    [Fact]
    public void AnEntityTheContextConfiguresItselfIsRead()
    {
        var result = Translate("modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopContext).Assembly);", customerConfiguredInline: true);

        Assert.False(Refuses(result, "ShopCustomer"));
        Assert.False(Refuses(result, "ShopProduct"));
    }

    [Fact]
    public void AConfigurationClassTheInputLacksStandsForEveryEntityWithoutOne()
    {
        var result = Translate("modelBuilder.ApplyConfiguration(new ShopCustomerConfiguration());");

        Assert.True(Refuses(result, "ShopCustomer"));
        Assert.False(Refuses(result, "ShopProduct"));
    }

    [Fact]
    public void ATypeArgumentNamesTheEntityAnOutsideConfigurationCompletes()
    {
        var result = Translate("modelBuilder.ApplyConfiguration<ShopProduct>(new ShopProductPricing());", customerConfiguredInline: true);

        Assert.True(Refuses(result, "ShopProduct"));
        Assert.False(Refuses(result, "ShopCustomer"));
    }

    [Fact]
    public void AConfigurationClassTheInputHoldsIsRead()
    {
        var result = Translate("modelBuilder.ApplyConfiguration(new ShopProductConfiguration());", customerConfiguredInline: true);

        Assert.DoesNotContain(result.Records, r => r.Kind == ConversionRecordKind.Failure);
        Assert.Equal(2, result.Sources.Count(s => s.ContentType == ConversionContentType.SqlQuery));
    }
}
