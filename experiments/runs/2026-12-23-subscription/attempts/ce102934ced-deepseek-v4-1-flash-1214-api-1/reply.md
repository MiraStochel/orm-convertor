FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = null!;
}

public class Payment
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
            FROM [{{schema}}].[Payments]
            WHERE [Discriminator] = N'CardPayment'
              AND [Amount] >= @minAmount
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT [CustomerId], [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Name] = @name
               OR ([Name] IS NULL AND @name IS NULL)
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductName], [ProductId]
            OFFSET ((@page - 1) * @size) ROWS
            FETCH NEXT @size ROWS ONLY
            """;

        return connection.Query<ShopProduct>(sql, new { page, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPremiumProductsQuery
{
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 0
              AND [UnitPrice] >= @threshold
            """;

        return connection.Query<ShopProduct>(sql, new { threshold = 1000m }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
            FROM [{{schema}}].[Payments]
            WHERE [CustomerId] = @customerId
            ORDER BY [PaidAt]
            """;

        return connection.Query<Payment>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = """
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE N'%' + @domain
            """;

        return connection.Query<dynamic>(sql, new { domain }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 1
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EF Core uses TPH for the Payment hierarchy, with short CLR type names such as 'CardPayment' as the Discriminator values.",
    "Payment was made concrete because Dapper must instantiate the row type for FindPaymentsOfCustomer; it retains the members of the source Payment class.",
    "The missing Shop.Infrastructure Page extension is treated as one-based paging: Skip((page - 1) * size).Take(size), with valid positive arguments.",
    "PricingPolicy.PremiumThreshold is absent from the supplied input and is assumed to be 1000m.",
    "The missing PricingPolicy and Shop.Infrastructure declarations are not emitted; their effects are expressed in the SQL and method bodies.",
    "Equality against the nullable Name column includes null-safe compensation to match EF Core's C# null semantics.",
    "String.EndsWith(domain) is translated using SQL Server LIKE with a leading wildcard, matching EF Core's relational translation for ordinary domain values."
  ]
}
```