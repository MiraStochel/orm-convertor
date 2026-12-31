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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = """
            SELECT
                p.[PaymentId],
                p.[CustomerId],
                p.[Amount],
                p.[PaidAt],
                p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Discriminator] = N'CardPayment'
              AND p.[Amount] >= CAST(@minAmount AS DECIMAL(18, 2));
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT
                c.[CustomerId],
                c.[Name],
                c.[Email]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE (
                c.[Name] = @name
                OR (c.[Name] IS NULL AND @name IS NULL)
            );
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

        var offset = page <= 1 ? 0 : (page - 1) * size;

        const string sql = """
            SELECT
                p.[ProductId],
                p.[ProductName],
                p.[Sku],
                p.[UnitPrice],
                p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            ORDER BY p.[ProductName], p.[ProductId]
            OFFSET @offset ROWS
            FETCH NEXT @size ROWS ONLY;
            """;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT
                p.[ProductId],
                p.[ProductName],
                p.[Sku],
                p.[UnitPrice],
                p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[IsDiscontinued] = CAST(0 AS BIT)
              AND p.[UnitPrice] >= CAST(1000 AS DECIMAL(18, 4));
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT
                p.[PaymentId],
                p.[CustomerId],
                p.[Amount],
                p.[PaidAt]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[CustomerId] = @customerId
              AND p.[Discriminator] IN (N'CardPayment', N'BankTransfer')
            ORDER BY p.[PaidAt];
            """;

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = """
            SELECT c.[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Email] LIKE N'%' + @domain;
            """;

        return connection.Query<dynamic>(sql, new { domain }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT
                p.[ProductId],
                p.[ProductName],
                p.[Sku],
                p.[UnitPrice],
                p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[IsDiscontinued] = CAST(1 AS BIT);
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5 (version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PricingPolicy was not included in the input, so PricingPolicy.PremiumThreshold is assumed to be 1000m; the comparison uses decimal(18,4) to match the ShopProduct.UnitPrice model precision.",
    "The Page extension is assumed to mean Skip((page - 1) * size).Take(size), with page numbers starting at 1; non-positive size returns an empty list and page values at or below 1 use offset zero.",
    "EF Core TPH discriminator values are assumed to be the simple CLR type names CardPayment and BankTransfer.",
    "FindPaymentsOfCustomer is mapped to a concrete PaymentRow carrying the four members of Payment because Payment is abstract and cannot be instantiated by Dapper.",
    "FindCustomerIdsByEmail returns dynamic rows containing a single CustomerId column, as required for a projection.",
    "Name equality includes SQL null compensation so that a null name matches a null Name column.",
    "Email.EndsWith is translated using SQL LIKE N'%' + @domain, matching EF Core's SQL translation and database collation semantics.",
    "ShopCustomer.DisplayName is not mapped because the input entity does not expose it.",
    "ShopContext and ShopProductConfiguration are not emitted because the answer roles provide only entity and query files, and the database tables already exist."
  ]
}
```