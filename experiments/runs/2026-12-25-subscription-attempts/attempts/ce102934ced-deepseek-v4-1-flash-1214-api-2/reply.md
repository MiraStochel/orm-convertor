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
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
            FROM [{{schema}}].[Payments]
            WHERE [Discriminator] = N'CardPayment'
              AND [Amount] >= CAST(@minAmount AS decimal(18, 2));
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
            SELECT [CustomerId], [Name], [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE ([Name] = @name OR ([Name] IS NULL AND @name IS NULL));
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
        if (size <= 0)
        {
            return new List<ShopProduct>();
        }

        var offset = (page - 1) * size;

        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductName], [ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY;
            """;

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
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 0
              AND [UnitPrice] >= 1000.00;
            """;

        return connection.Query<ShopProduct>(sql).ToList();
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
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [PaymentId], [CustomerId], [Amount], [PaidAt],
                   [Discriminator], [CardLast4], [Iban]
            FROM [{{schema}}].[Payments]
            WHERE [CustomerId] = @customerId
              AND [Discriminator] IN (N'CardPayment', N'BankTransfer')
            ORDER BY [PaidAt];
            """;

        return connection.Query<Payment>(sql, new { customerId }).ToList();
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
        var pattern = domain is null
            ? null
            : "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

        const string sql = """
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE @domain ESCAPE N'\';
            """;

        return connection.Query<dynamic>(sql, new { domain = pattern }).ToList();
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
            SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = 1;
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Anthropic Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PricingPolicy.PremiumThreshold is not defined in the supplied input; its value was assumed to be 1000m.",
    "The Shop.Infrastructure Page extension was assumed to be one-based and equivalent to Skip((page - 1) * size).Take(size).",
    "Payment was made concrete so Dapper can materialize the Payment members required by FindPaymentsOfCustomer while CardPayment and BankTransfer retain their inheritance.",
    "EF Core's default TPH discriminator column name Discriminator and short type-name discriminator values CardPayment and BankTransfer were assumed.",
    "ShopCustomer.DisplayName was not mapped because the supplied ShopCustomer entity does not contain that property.",
    "The minAmount comparison casts the parameter to decimal(18, 2) to match the default EF Core SQL Server decimal parameter precision and scale.",
    "EF Core null-compensated equality was used for the nullable Name column, and EndsWith was translated to an escaped LIKE pattern."
  ]
}
```