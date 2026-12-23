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

    public string? Name { get; set; }

    public string? Email { get; set; }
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
    public string? ProductName { get; set; }

    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string? Sku { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class PaymentRow
{
    public int PaymentId { get; set; }

    public int CustomerId { get; set; }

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
    private const string Sql = """
        SELECT PaymentId, CustomerId, Amount, PaidAt, CardLast4
        FROM [{{schema}}].[Payments]
        WHERE Discriminator = N'CardPayment'
          AND Amount >= @minAmount
        """;

    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(Sql, new { minAmount }).ToList();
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
    private const string Sql = """
        SELECT CustomerId, Name, Email
        FROM [{{schema}}].[ShopCustomers]
        WHERE (Name = @name OR (Name IS NULL AND @name IS NULL))
        """;

    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        return connection.Query<ShopCustomer>(Sql, new { name }).ToList();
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
    private const string Sql = """
        SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
        FROM [{{schema}}].[ShopProducts]
        ORDER BY ProductName, ProductId
        OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
        """;

    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        return connection.Query<ShopProduct>(Sql, new { offset = (page - 1) * size, size }).ToList();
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
    private const decimal PremiumThreshold = 100m;

    private const string Sql = """
        SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
        FROM [{{schema}}].[ShopProducts]
        WHERE IsDiscontinued = 0
          AND UnitPrice >= @threshold
        """;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql, new { threshold = PremiumThreshold }).ToList();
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
    private const string Sql = """
        SELECT PaymentId, CustomerId, Amount, PaidAt
        FROM [{{schema}}].[Payments]
        WHERE Discriminator IN (N'CardPayment', N'BankTransfer')
          AND CustomerId = @customerId
        ORDER BY PaidAt
        """;

    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<PaymentRow>(Sql, new { customerId }).ToList();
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
    private const string Sql = """
        SELECT CustomerId
        FROM [{{schema}}].[ShopCustomers]
        WHERE Email LIKE N'%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE '\'
        """;

    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        return connection.Query<dynamic>(Sql, new { domain }).ToList();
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
    private const string Sql = """
        SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
        FROM [{{schema}}].[ShopProducts]
        WHERE IsDiscontinued = 1
        """;

    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow EF Core conventions: ShopCustomers, ShopProducts and Payments (the DbSet property names). Payment, CardPayment and BankTransfer form one TPH table, Payments, with discriminator column Discriminator holding 'CardPayment' and 'BankTransfer' (EF default values). All columns are named after their properties.",
    "The schema {{schema}} is written in every SQL text and in every [Table] attribute of the entity classes.",
    "Shop.Infrastructure.Page is not in the input. It is assumed to be a 1-based page extension: Skip((page - 1) * size).Take(size), translated to OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY. This is the largest unverified assumption; if Page is 0-based, the offset must become page * size.",
    "PricingPolicy.PremiumThreshold is not in the input. It is assumed to be 100m and is declared as a private constant of FindPremiumProductsQuery, so the file compiles on its own. The real value must be substituted if it differs.",
    "ShopContext.cs and ShopProductConfiguration.cs are EF Core configuration only and produce no translated file. Their mapping information (table names, keys, identity and none-generated keys, maximum lengths, column types, the varchar Sku, the decimal precisions) is carried by attributes on the entity classes, as required by the rule that forbids configuration files.",
    "Payment stays abstract as in the input. FindPaymentsOfCustomer returns PaymentRow, a concrete row class carrying the four members of Payment (PaymentId, CustomerId, Amount, PaidAt); it does not carry CardLast4 or Iban. FindCardPayments returns CardPayment, which Dapper maps through its inherited Payment members plus CardLast4.",
    "The base queries over Payment filter on Discriminator IN ('CardPayment', 'BankTransfer'), as EF Core does for an abstract root. FindCardPayments filters on Discriminator = 'CardPayment'.",
    "Query class names carry the suffix Query (for example FindCardPaymentsQuery), because a class and a method cannot share a name inside the same namespace. Method names, parameter names and the return types of the source are kept.",
    "FindCustomerIdsByEmail returns List<dynamic> with the column CustomerId, as the task specifies for projections. EF Core's EndsWith on a parameter is assumed to escape the LIKE wildcards (backslash, percent, underscore, left bracket) with ESCAPE '\\'; the SQL performs the same escaping. The comparison follows the collation SQL_Latin1_General_CP1_CI_AS, so it is case-insensitive, as in EF Core.",
    "FindCustomersByName uses a null-safe equality, (Name = @name OR (Name IS NULL AND @name IS NULL)), to mirror EF Core's null semantics for == on a nullable column with a string parameter. For non-null names it is the same as a plain equality.",
    "FindCardPayments, FindCustomersByName, FindPremiumProducts, FindCustomerIdsByEmail and FindDiscontinuedProducts have no ORDER BY, because the source has none. FindPaymentsOfCustomer orders by PaidAt only; ties are unspecified in both EF Core and this translation.",
    "The offset (page - 1) * size is computed in C# and passed as a 32-bit integer; the translation does not guard against overflow or against page values below 1, which EF Core would also reject.",
    "Nullable reference types are on in the caller, so text columns that may be NULL (Name, Email, ProductName, Sku, CardLast4, Iban) are typed string?. Amount is decimal(18,2) (EF Core default for decimal), UnitPrice is decimal(18,4), PaidAt is datetime2 (EF Core default for DateTime).",
    "Dapper matches columns to properties case-insensitively, using the default settings; every SQL statement selects the columns of its row class explicitly."
  ]
}
```