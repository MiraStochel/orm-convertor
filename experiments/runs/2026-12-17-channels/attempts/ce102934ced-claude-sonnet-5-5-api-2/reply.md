FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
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

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

public class PaymentRow : Payment
{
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
        const string sql =
            "SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4] " +
            "FROM [{{schema}}].[Payments] " +
            "WHERE [Discriminator] = N'CardPayment' AND [Amount] >= @minAmount";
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
        const string sql =
            "SELECT [CustomerId], [Name], [Email] " +
            "FROM [{{schema}}].[ShopCustomers] " +
            "WHERE [Name] = @name OR (@name IS NULL AND [Name] IS NULL)";
        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
```csharp
using System;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        if (size <= 0)
        {
            return new List<ShopProduct>();
        }

        int offset = (int)Math.Max(0L, ((long)page - 1L) * size);

        const string sql =
            "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] " +
            "FROM [{{schema}}].[ShopProducts] " +
            "ORDER BY [ProductName], [ProductId] " +
            "OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";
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
    // Value of PricingPolicy.PremiumThreshold (its source is not part of the input; assumed 100).
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql =
            "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] " +
            "FROM [{{schema}}].[ShopProducts] " +
            "WHERE [IsDiscontinued] = 0 AND [UnitPrice] >= @threshold";
        return connection.Query<ShopProduct>(sql, new { threshold = PremiumThreshold }).ToList();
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
        const string sql =
            "SELECT [PaymentId], [CustomerId], [Amount], [PaidAt] " +
            "FROM [{{schema}}].[Payments] " +
            "WHERE [CustomerId] = @customerId " +
            "ORDER BY [PaidAt], [PaymentId]";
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
        string? pattern = domain == null
            ? null
            : domain.Replace("\\", "\\\\")
                    .Replace("%", "\\%")
                    .Replace("_", "\\_")
                    .Replace("[", "\\[");

        const string sql =
            "SELECT [CustomerId] " +
            "FROM [{{schema}}].[ShopCustomers] " +
            "WHERE [Email] LIKE N'%' + @pattern ESCAPE N'\\'";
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
        const string sql =
            "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] " +
            "FROM [{{schema}}].[ShopProducts] " +
            "WHERE [IsDiscontinued] = 1";
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs produce no file: with Dapper there is no context or model configuration. Their mapping facts (default schema, table names ShopCustomers/Payments/ShopProducts, key columns, max lengths, IsUnicode(false), precision 18,4) are carried by the entity classes and the SQL text. Each class name in the query files is the method name plus 'Query', because a C# class cannot hold a member with its own name.",
    "ShopCustomer maps the table ShopCustomers. The column DisplayName exists in the table but not in the input entity, so I left it out, and no query reads it. Name is nullable (string?). Non-nullable string properties are initialised to string.Empty.",
    "The table Payments is TPH with the column Discriminator. I assumed the EF Core default discriminator values 'CardPayment' and 'BankTransfer', the class names. FindCardPayments filters on Discriminator = N'CardPayment'.",
    "Payment is abstract and Dapper cannot instantiate it. FindPaymentsOfCustomer therefore returns the row class PaymentRow (a subclass of Payment with no extra members), which carries only the members of Payment, as the task describes. CardLast4 and Iban are not returned by that query. I added PaymentId as a second sort key after PaidAt to make the order deterministic.",
    "The extension method Page(page, size) from Shop.Infrastructure is not in the input. I assumed the usual 1-based paging, Skip((page - 1) * size).Take(size). It is translated to OFFSET/FETCH, with a negative offset clamped to 0 and an empty list returned when size <= 0.",
    "PricingPolicy.PremiumThreshold is not in the input. I assumed the value 100 and put it in a private constant in FindPremiumProductsQuery. If the real value differs, the result differs.",
    "FindCustomersByName keeps the EF null semantics: a null name matches rows whose Name IS NULL.",
    "FindCustomerIdsByEmail translates EndsWith as a literal suffix match: LIKE '%' + the escaped domain with ESCAPE '\\', where \\ % _ [ are escaped in C#. A null domain returns no rows. Edge cases involving trailing spaces in the domain may differ from EF's translation. The method returns List<dynamic> with the single column CustomerId.",
    "String comparison and sorting rely on the database collation, as they do in EF Core. Decimal and DateTime values are read as they are, with no conversion."
  ]
}
```