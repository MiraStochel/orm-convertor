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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
FROM [{{schema}}].[Payments]
WHERE [Discriminator] = N'CardPayment'
  AND [Amount] >= CAST(@minAmount AS decimal(18,2))";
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
        const string sql = @"
SELECT [CustomerId], [Name], [Email]
FROM [{{schema}}].[ShopCustomers]
WHERE ([Name] = @name OR ([Name] IS NULL AND @name IS NULL))";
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
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
ORDER BY [ProductName], [ProductId]
OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY";
        return connection.Query<ShopProduct>(sql, new { page, size }).ToList();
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
    // PricingPolicy is not part of the input. The value below is an assumption and must equal PricingPolicy.PremiumThreshold of the source.
    private static class PricingPolicy
    {
        public const decimal PremiumThreshold = 100.00m;
    }

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 0
  AND [UnitPrice] >= CAST(@premiumThreshold AS decimal(18,4))";
        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PricingPolicy.PremiumThreshold }).ToList();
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
        const string sql = @"
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
FROM [{{schema}}].[Payments]
WHERE [CustomerId] = @customerId
  AND [Discriminator] IN (N'BankTransfer', N'CardPayment')
ORDER BY [PaidAt]";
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
        const string sql = @"
SELECT [CustomerId]
FROM [{{schema}}].[ShopCustomers]
WHERE [Email] LIKE '%' + REPLACE(REPLACE(REPLACE(REPLACE(@domain, N'\', N'\\'), N'%', N'\%'), N'_', N'\_'), N'[', N'\[') ESCAPE '\'";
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
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 1";
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.infrastructure Page(page, size) is not in the input. Assumed to be a 1-based page: Skip((page - 1) * size).Take(size). Translated as OFFSET (@page - 1) * @size ROWS FETCH NEXT @size ROWS ONLY, with page >= 1 and size >= 1.",
    "The using directive for Shop.Infrastructure was dropped because that namespace is not supplied and would not compile.",
    "PricingPolicy.PremiumThreshold is not in the input. Assumed value 100.00m, held in a private nested class PricingPolicy in FindPremiumProducts.query.cs. It must be replaced by the real value of the source for the comparison to be valid.",
    "Payment is abstract, so Dapper cannot instantiate it. FindPaymentsOfCustomer returns a new row class PaymentRow that carries the members of Payment. The hierarchy is kept in Shop.cs, and CardPayment and BankTransfer map through inherited public properties.",
    "EF Core TPH discriminator values are assumed to be the default type names: CardPayment and BankTransfer. Only these two values are assumed to occur in the Discriminator column.",
    "FindCardPayments filters Discriminator = 'CardPayment', as EF does for the derived type. FindPaymentsOfCustomer filters Discriminator IN ('BankTransfer', 'CardPayment'), as EF does for the abstract root.",
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart and produce no file. Their information (schema, keys, maximum lengths, non-unicode Sku, decimal precision) is carried by the SQL text and the entity classes. No configuration or repository is emitted.",
    "The DisplayName column of ShopCustomers is not mapped by the input entity and is not selected.",
    "ShopCustomer.Name, CardPayment.CardLast4 and BankTransfer.Iban are typed string? because their columns are nullable. Other string properties are initialised to string.Empty to avoid nullable warnings.",
    "FindCustomersByName keeps EF's null semantics for the nullable comparison: (Name = @name OR (Name IS NULL AND @name IS NULL)).",
    "FindCustomerIdsByEmail translates EndsWith to LIKE with the parameter's wildcard characters and the escape character escaped, and the pattern ended by ESCAPE. This gives a literal suffix match. It is assumed that EF also escapes the bracket character.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId, as the projection rule requires, instead of the source's List<int>.",
    "Decimal parameters are wrapped in CAST to the column's mapped type, as EF types them: decimal(18,2) for Amount (convention) and decimal(18,4) for UnitPrice (HasPrecision(18,4)). This mirrors EF's parameter rounding.",
    "FindPaymentsOfCustomer keeps ORDER BY PaidAt without a tie-breaker, as the source does. Rows with equal PaidAt may come back in a different order than EF returns them.",
    "FindProductPage keeps the source ordering ProductName, ProductId. FindDiscontinuedProducts and FindCardPayments have no ORDER BY, as in the source.",
    "The schema placeholder is written in square brackets in every SQL text and in no C# name, and no table annotations are used because the SQL names the tables.",
    "Dapper's default column-to-member matching (case-insensitive, no underscore matching) is assumed, so no column aliases are needed."
  ]
}
```