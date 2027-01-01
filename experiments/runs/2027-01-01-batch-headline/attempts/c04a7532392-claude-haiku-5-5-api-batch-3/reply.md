FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}

[Table("Payments", Schema = "{{schema}}")]
public abstract class Payment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PaymentId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime PaidAt { get; set; }
}

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

public class PaymentRow
{
    public int PaymentId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime PaidAt { get; set; }
}
```

FILE: FindCardPayments.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT PaymentId, CustomerId, Amount, PaidAt, CardLast4
            FROM [{{schema}}].[Payments]
            WHERE Discriminator = N'CardPayment'
              AND Amount >= CAST(@minAmount AS decimal(18, 2))
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT CustomerId, Name, Email
            FROM [{{schema}}].[ShopCustomers]
            WHERE Name = @name OR (Name IS NULL AND @name IS NULL)
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM [{{schema}}].[ShopProducts]
            ORDER BY ProductName, ProductId
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        return connection.Query<ShopProduct>(sql, new { offset = (page - 1) * size, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    private static class PricingPolicy
    {
        // Assumed value: the input does not contain PricingPolicy.PremiumThreshold.
        public const decimal PremiumThreshold = 100.00m;
    }

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM [{{schema}}].[ShopProducts]
            WHERE IsDiscontinued = 0
              AND UnitPrice >= CAST(@threshold AS decimal(18, 4))
            """;

        return connection.Query<ShopProduct>(sql, new { threshold = PricingPolicy.PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT PaymentId, CustomerId, Amount, PaidAt
            FROM [{{schema}}].[Payments]
            WHERE CustomerId = @customerId
            ORDER BY PaidAt, PaymentId
            """;

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = """
            SELECT CustomerId
            FROM [{{schema}}].[ShopCustomers]
            WHERE Email LIKE '%' + @pattern ESCAPE '\'
            """;

        string pattern = domain
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");

        return connection.Query(sql, new { pattern }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM [{{schema}}].[ShopProducts]
            WHERE IsDiscontinued = 1
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version string not verified",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow the DbSet property names: ShopCustomers, ShopProducts and Payments. The three payment types form one TPH hierarchy in table Payments, with the default discriminator column Discriminator and values 'CardPayment' and 'BankTransfer'. FindCardPayments filters on Discriminator = 'CardPayment'; FindPaymentsOfCustomer does not filter on it, since ctx.Payments returns all subtypes.",
    "Column names equal property names. Payment.Amount has no configuration in the input, so it is decimal(18,2), the EF default. ShopProduct.UnitPrice is decimal(18,4) from HasPrecision(18,4).",
    "Nullability: ShopCustomer.Name, ShopCustomer.Email, ShopProduct.ProductName and ShopProduct.Sku are assumed NOT NULL, because the source is assumed to have nullable reference types enabled. CardPayment.CardLast4 and BankTransfer.Iban are nullable, as TPH derived-type columns always are. Dapper does not depend on this choice.",
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart and produce no file, as the output forbids configuration and repository classes. Their mappings (table and schema, key, identity or none, max length 100 and 32, varchar(32), decimal(18,4)) are carried as data annotation attributes on the entity classes. Dapper ignores these attributes.",
    "The Page(page, size) extension in Shop.Infrastructure is not in the input. It is assumed to be one-based: Skip((page - 1) * size).Take(size), translated to OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY. If the real helper is zero-based, the offset must become page * size. The using directive for Shop.Infrastructure is dropped because no code from it is available.",
    "PricingPolicy.PremiumThreshold is not in the input. It is replaced by a private nested class with an assumed value of 100.00. This value must be replaced by the real threshold, otherwise FindPremiumProducts may return different rows.",
    "Decimal parameters are compared through CAST(@param AS decimal(18, 2)) for Amount and decimal(18, 4) for UnitPrice. This mirrors EF Core, which sends the parameter with the column's store type and therefore rounds the value to the column scale before comparing.",
    "FindPaymentsOfCustomer returns the row class PaymentRow, which carries the members of Payment. The abstract Payment class cannot be instantiated by Dapper, so it stays only as the entity class with the table annotation. Its ORDER BY is PaidAt with a PaymentId tiebreaker, added so that the order is deterministic. EF itself leaves ties unordered.",
    "FindCustomersByName uses WHERE Name = @name OR (Name IS NULL AND @name IS NULL), so that a null name matches NULL names as EF Core's null semantics do. With a NOT NULL column this clause has no effect.",
    "FindCustomerIdsByEmail translates EndsWith to LIKE '%' + escaped pattern ESCAPE '\\'. The domain is escaped in C# for \\, %, _ and [. Matching is case-insensitive through the collation, as in EF Core. The query returns List<dynamic> with one column CustomerId, as the task specifies.",
    "Each query class is named with a Query suffix (for example FindCardPaymentsQuery), because a class and its method cannot share a name in C#.",
    "The SQL text uses raw string literals with the [{{schema}}] placeholder. No column is renamed with a Column attribute, so Dapper's default name mapping is used.",
    "Edge cases are not matched exactly: page < 1 or size <= 0 in FindProductPage, and null domain in FindCustomerIdsByEmail, may raise different errors than the source."
  ]
}
```