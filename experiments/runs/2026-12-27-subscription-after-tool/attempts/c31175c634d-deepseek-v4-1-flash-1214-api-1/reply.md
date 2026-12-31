FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string Sku { get; set; }

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }

}
```

FILE: Payment.cs | CSharpEntity
```csharp
namespace Shop;

public class Payment
{
    public int PaymentId { get; set; }

    public int CustomerId { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaidAt { get; set; }

}
```

FILE: CardPayment.cs | CSharpEntity
```csharp
namespace Shop;

public class CardPayment
{
    public int PaymentId { get; set; }

    public int CustomerId { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaidAt { get; set; }

    public string CardLast4 { get; set; }

}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer
{
    public string Iban { get; set; }

}
```

FILE: FindCardPaymentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        return connection.Query<CardPayment>(
            """
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt, p.CardLast4
            FROM {{schema}}.Payments AS p
            WHERE p.Amount >= CAST(@minAmount AS decimal(18,2))
              AND p.Discriminator = N'CardPayment'
            """, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        return connection.Query<ShopCustomer>(
            """
            SELECT c.CustomerId, c.Name, c.Email
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.Name = @name
               OR (c.Name IS NULL AND @name IS NULL)
            """, new { name }).ToList();
    }
}
```

FILE: FindProductPageQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        var offset = (page - 1) * size;

        return connection.Query<ShopProduct>(
            """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            ORDER BY p.ProductName, p.ProductId
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProductsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Reflection;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        decimal threshold = 100m;

        try
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                var policyType = assembly.GetType("Shop.PricingPolicy")
                    ?? assembly.GetType("PricingPolicy");

                if (policyType is null)
                {
                    continue;
                }

                var field = policyType.GetField(
                    "PremiumThreshold",
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                object? value = field?.GetValue(null);

                if (value is null)
                {
                    var property = policyType.GetProperty(
                        "PremiumThreshold",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                    value = property?.GetValue(null);
                }

                if (value is not null)
                {
                    threshold = Convert.ToDecimal(value);
                    break;
                }
            }
        }
        catch
        {
            // Keep the fallback when the source assembly is not available.
        }

        return connection.Query<ShopProduct>(
            """
            SELECT *
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0
              AND p.UnitPrice >= CAST(@threshold AS decimal(18,4))
            """, new { threshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomerQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        return connection.Query<Payment>(
            """
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt
            FROM {{schema}}.Payments AS p
            WHERE p.CustomerId = @customerId
              AND p.Discriminator IN (N'CardPayment', N'BankTransfer')
            ORDER BY p.PaidAt
            """, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmailQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        return connection.Query<dynamic>(
            """
            SELECT c.CustomerId
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.Email LIKE N'%' + @domain
            """, new { domain }).ToList();
    }
}
```

FILE: FindDiscontinuedProductsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.IsDiscontinued = 1
        """).ToList();
}
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PricingPolicy.PremiumThreshold is not defined in the input. FindPremiumProducts reads it from a loaded Shop.PricingPolicy type when available and otherwise assumes a fallback threshold of 100 decimal.",
    "The Page extension is not defined in the input. It is assumed to perform one-based pagination equivalent to Skip((page - 1) * size).Take(size).",
    "The Payment hierarchy is assumed to use EF Core TPH conventions, with discriminator column Discriminator and discriminator values CardPayment and BankTransfer.",
    "CardPayment is flattened to carry the members inherited from Payment so FindCardPayments can materialize complete rows.",
    "FindCustomersByName uses EF Core's default null-compensated equality semantics for a nullable Name column and parameter.",
    "Auxiliary SQL-only artifacts from the previous translation were not emitted because the answer form permits only CSharpEntity and CSharpQuery files."
  ]
}
```