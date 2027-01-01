FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
}
```
FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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

    [Column(TypeName = "decimal(18, 4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```
FILE: Payment.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Payments", Schema = "{{schema}}")]
public abstract class Payment
{
    [Key]
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    public DateTime PaidAt { get; set; }
}
```
FILE: CardPayment.cs | CSharpEntity
```csharp
namespace Shop;

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}
```
FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT PaymentId, CustomerId, Amount, PaidAt, CardLast4
            FROM {{schema}}.Payments
            WHERE Discriminator = N'CardPayment' AND Amount >= @minAmount
            """;
        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```
FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT CustomerId, Name, Email
            FROM {{schema}}.ShopCustomers
            WHERE Name = @name
            """;
        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```
FILE: FindProductPage.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            ORDER BY ProductName, ProductId
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;
        return connection.Query<ShopProduct>(sql, new { offset = (page - 1) * size, size }).ToList();
    }
}
```
FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // Assumed value: PricingPolicy.PremiumThreshold is not part of the input.
    private const decimal PremiumThreshold = 100.00m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            WHERE IsDiscontinued = 0 AND UnitPrice >= @premiumThreshold
            """;
        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PremiumThreshold }).ToList();
    }
}
```
FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT PaymentId, CustomerId, Amount, PaidAt
            FROM {{schema}}.Payments
            WHERE CustomerId = @customerId
            ORDER BY PaidAt, PaymentId
            """;
        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
    }
}
```
FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = """
            SELECT CustomerId
            FROM {{schema}}.ShopCustomers
            WHERE RIGHT(Email, LEN(@domain)) = @domain
            """;
        return connection.Query<dynamic>(sql, new { domain }).ToList();
    }
}
```
FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            WHERE IsDiscontinued = 1
            """;
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as {{schema}}.<table>, which is replaced with the real schema before compilation.",
    "Table names follow the DbSet names: ShopCustomers, ShopProducts and Payments. Payment, CardPayment and BankTransfer form one TPH hierarchy in table Payments, with a Discriminator nvarchar(13) column holding 'CardPayment' or 'BankTransfer' (EF default convention). Payment is abstract, so it has no discriminator value.",
    "Column types follow EF Core SQL Server defaults where the input does not configure them: Amount decimal(18,2), PaidAt datetime2, nullable nvarchar(max) for string properties, and CardLast4 and Iban nullable in Payments. Keys are int identity by convention.",
    "ShopProductConfiguration is carried by attributes on ShopProduct: ProductId not generated, ProductName max length 100, Sku varchar(32), UnitPrice decimal(18,4). ShopContext and ShopProductConfiguration have no output file of their own, since only entity and query roles are allowed.",
    "Entity string properties are nullable reference types (string?), because the columns are nullable under EF conventions. Payment is kept abstract, so Dapper maps it through the row class PaymentRow.",
    "Query class names carry a Query suffix (for example FindCardPaymentsQuery) so that they do not clash with their method names.",
    "FindProductPage: the input's Shop.Infrastructure Page extension is not provided. I assumed 1-based pages, with offset (page - 1) * size and fetch size, and ordering by ProductName then ProductId. If the real helper is 0-based or differs, the rows will differ.",
    "FindPremiumProducts: PricingPolicy.PremiumThreshold is not provided. I assumed the value 100.00 as a private constant in the query class. This value is a guess and must be replaced with the real threshold, or the rows will differ.",
    "FindPaymentsOfCustomer: ORDER BY PaidAt was extended with PaymentId as a tie-breaker, because the source order of payments with equal PaidAt is undefined. The row class PaymentRow carries the four members of Payment only, without CardLast4 or Iban.",
    "FindCardPayments: the discriminator filter uses the literal N'CardPayment', which restricts the query to CardPayment rows, as EF does for DbSet<CardPayment>. FindPaymentsOfCustomer reads the root table without a discriminator filter, as EF does for DbSet<Payment>.",
    "FindCustomerIdsByEmail: EndsWith with a non-constant pattern is translated as RIGHT(Email, LEN(@domain)) = @domain, which I assume matches EF Core's SQL Server translation. If EF uses LIKE instead, rows may differ for domains with wildcard characters or trailing spaces. The result is a projection returned as List<dynamic> with the column CustomerId, not List<int>.",
    "Filters and comparisons use the default SQL Server collation SQL_Latin1_General_CP1_CI_AS, as in EF. Unordered queries have no ORDER BY, as in the source.",
    "Parameters are passed with anonymous objects whose member names match the SQL parameter names. Decimal, string and int parameters are sent with Dapper's default mappings."
  ]
}
```