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
              AND p.[Amount] >= @minAmount
            """;

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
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
            WHERE c.[Name] = @name
               OR (c.[Name] IS NULL AND @name IS NULL)
            """;

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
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
        const string sql = """
            SELECT
                p.[ProductId],
                p.[ProductName],
                p.[Sku],
                p.[UnitPrice],
                p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            ORDER BY p.[ProductName], p.[ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        var offset = (page - 1) * size;
        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    private const decimal PremiumThreshold = 100m;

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
            WHERE p.[IsDiscontinued] = 0
              AND p.[UnitPrice] >= @premiumThreshold
            """;

        return connection.Query<ShopProduct>(
            sql,
            new { premiumThreshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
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
            ORDER BY p.[PaidAt]
            """;

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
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
            WHERE c.[Email] LIKE N'%' + @domain
            """;

        return connection.Query<dynamic>(sql, new { domain }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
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
            WHERE p.[IsDiscontinued] = 1
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5 family (exact minor version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal {{schema}} is retained wherever the schema is required, as instructed.",
    "PricingPolicy.PremiumThreshold was not defined in the supplied input; 100m was chosen as the premium threshold.",
    "The Page extension was not defined in the supplied input; it was assumed to be one-based pagination using Skip((page - 1) * size) and Take(size).",
    "Payment is abstract, so FindPaymentsOfCustomer materializes a concrete PaymentRow carrying the four members of Payment.",
    "The EF TPH discriminator values are the default short entity type names, so card payments use Discriminator = N'CardPayment'.",
    "Nullable database string columns Name, CardLast4, and Iban were mapped to nullable CLR strings.",
    "Email.EndsWith was translated to SQL Server LIKE without wildcard escaping, matching EF Core's SQL translation, and nullable equality comparison for Name includes null compensation."
  ]
}
```