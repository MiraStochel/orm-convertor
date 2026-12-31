FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string CardLast4 { get; set; } = null!;
}

public class BankTransfer : Payment
{
    public string Iban { get; set; } = null!;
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
                [PaymentId],
                [CustomerId],
                [Amount],
                [PaidAt],
                [CardLast4]
            FROM [{{schema}}].[Payments]
            WHERE [Discriminator] = N'CardPayment'
              AND [Amount] >= CAST(@minAmount AS decimal(18, 2))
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
                [CustomerId],
                [Name],
                [Email]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Name] = @name
               OR ([Name] IS NULL AND @name IS NULL)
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
                [ProductId],
                [ProductName],
                [Sku],
                [UnitPrice],
                [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            ORDER BY [ProductName], [ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        int offset = (page - 1) * size;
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
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT
                [ProductId],
                [ProductName],
                [Sku],
                [UnitPrice],
                [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = CAST(0 AS bit)
              AND [UnitPrice] >= CAST(100 AS decimal(18, 4))
            """;

        return connection.Query<ShopProduct>(sql).ToList();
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
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT
                [PaymentId],
                [CustomerId],
                [Amount],
                [PaidAt]
            FROM [{{schema}}].[Payments]
            WHERE [CustomerId] = @customerId
            ORDER BY [PaidAt]
            """;

        return connection.Query<Payment>(sql, new { customerId }).ToList();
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
            SELECT [CustomerId]
            FROM [{{schema}}].[ShopCustomers]
            WHERE [Email] LIKE N'%' + @domain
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
                [ProductId],
                [ProductName],
                [Sku],
                [UnitPrice],
                [IsDiscontinued]
            FROM [{{schema}}].[ShopProducts]
            WHERE [IsDiscontinued] = CAST(1 AS bit)
            """;

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core model uses TPH inheritance for Payment, CardPayment and BankTransfer, with the shared table [{{schema}}].[Payments], a Discriminator column, and default short CLR-type discriminator values such as N'CardPayment'.",
    "Payment is made a concrete public class because Dapper cannot instantiate the original abstract class when FindPaymentsOfCustomer returns base Payment rows; CardPayment and BankTransfer still inherit from it.",
    "The custom Page(page, size) extension is assumed to be one-based pagination using Skip((page - 1) * size).Take(size).",
    "PricingPolicy.PremiumThreshold was not supplied in the input, so its value is assumed to be 100m.",
    "Name equality is translated with SQL null compensation so that a null name matches a null Name, consistent with EF Core relational null semantics for a nullable string property.",
    "FindCardPayments rounds minAmount to the Payment.Amount model precision decimal(18,2) through a SQL cast, matching EF Core's parameter type mapping.",
    "FindPaymentsOfCustomer returns only the members of Payment because the caller specifies a row class carrying those members; discriminator-specific columns are not selected.",
    "FindCustomerIdsByEmail returns List<dynamic> with a single CustomerId column, as required for a projection.",
    "The EF Core context and entity configuration files have no direct Dapper counterpart and are represented by the schema-qualified table names, discriminator predicates and column selections in the query files."
  ]
}
```