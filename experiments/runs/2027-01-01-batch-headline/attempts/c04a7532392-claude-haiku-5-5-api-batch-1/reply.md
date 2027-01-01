FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public abstract class Payment
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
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

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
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
            FROM {{schema}}.Payments
            WHERE Discriminator = N'CardPayment' AND Amount >= @minAmount
            """;

        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query<CardPayment>(sql, parameters).ToList();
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
            FROM {{schema}}.ShopCustomers
            WHERE Name = @name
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
            FROM {{schema}}.ShopProducts
            ORDER BY ProductName, ProductId
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        int offset = (page - 1) * size;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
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
    private const decimal PremiumThreshold = 100.00m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            WHERE IsDiscontinued = 0 AND UnitPrice >= @threshold
            """;

        var parameters = new DynamicParameters();
        parameters.Add("threshold", PremiumThreshold, DbType.Decimal, precision: 18, scale: 4);

        return connection.Query<ShopProduct>(sql, parameters).ToList();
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
            FROM {{schema}}.Payments
            WHERE CustomerId = @customerId
            ORDER BY PaidAt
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
            FROM {{schema}}.ShopCustomers
            WHERE Email LIKE @pattern ESCAPE '!'
            """;

        string escaped = domain
            .Replace("!", "!!")
            .Replace("%", "!%")
            .Replace("_", "!_")
            .Replace("[", "![");
        string pattern = "%" + escaped;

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
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow EF Core conventions: ShopCustomers and ShopProducts are the DbSet property names; Payment, CardPayment and BankTransfer share the table Payments of the root type Payment (table-per-hierarchy).",
    "The hierarchy uses the EF default discriminator column Discriminator with the values 'CardPayment' and 'BankTransfer'. FindCardPayments filters on Discriminator = N'CardPayment'; FindPaymentsOfCustomer has no discriminator filter, as the source has none.",
    "Column nullability follows the input: non-nullable string properties map to NOT NULL columns; CardLast4 and Iban are nullable because they are TPH-derived properties. Entity properties therefore use string for non-null columns and string? for the nullable ones.",
    "Payment.Amount has no configuration in the input, so its column is decimal(18,2) by EF default. ShopProduct.UnitPrice is decimal(18,4) from HasPrecision(18, 4). Decimal parameters are sent with DbType.Decimal and precision and scale matching the column, so that the comparison is done at the column's scale as EF does it. This departs from the new { ... } form given in the task.",
    "ShopContext.cs and ShopProductConfiguration.cs produce no translated file: their effect is the table, column and key mapping, which the SQL text carries, and the schema placeholder is written into every SQL text. Nothing is needed at run time for the configuration (max lengths, unicode flag, key, generated-never) beyond what the database already has.",
    "The Page extension in Shop.Infrastructure is not part of the input. It is assumed to be 1-based with Skip((page - 1) * size).Take(size), translated to ORDER BY with OFFSET and FETCH NEXT. Any other page convention would change the rows returned. Page values below 1 or size values of 0 or less are not handled and fail in SQL Server.",
    "PricingPolicy.PremiumThreshold is not part of the input and its value is unknown. FindPremiumProducts uses a private constant of 100.00 in its query class. The constant must be replaced with the real threshold before the results can match the source.",
    "FindPaymentsOfCustomer returns PaymentRow, which carries the four members of Payment (PaymentId, CustomerId, Amount, PaidAt). Payment is abstract and cannot be instantiated by Dapper, so it is not the row type. CardLast4 and Iban are not carried.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId, as the task specifies for this projection. EndsWith(domain) is translated to LIKE with a pattern built in C# that escapes '!', '%', '_' and '[' with the escape character '!'. Case-insensitivity comes from the CI_AS collation, as it does in EF.",
    "FindCustomersByName compares with Name = @name, as EF does for a non-null parameter against a NOT NULL column. A null name is not handled specially.",
    "Unordered queries carry no ORDER BY, as in the source. FindProductPage orders by ProductName and ProductId, and FindPaymentsOfCustomer orders by PaidAt only, as the source does.",
    "Each query class is named <MethodName>Query, because a member cannot have the name of its enclosing class in C#. Each query file has the using directives System.Data and Dapper. Entity files need no using directives, since DateTime and string come from the implicit System using.",
    "Lists are produced with .ToList(), which depends on the implicit System.Linq using supplied by the caller. No command timeout is set in the code, as the caller provides the environment.",
    "The Shop.Infrastructure using of the source was dropped, because the Page helper it names is replaced by explicit OFFSET and FETCH."
  ]
}
```