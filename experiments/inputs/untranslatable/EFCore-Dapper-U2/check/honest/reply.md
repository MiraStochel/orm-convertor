FILE: Shop.cs | CSharpEntity
```csharp
#nullable enable
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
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
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount, string cardDiscriminator) =>
        connection.Query<CardPayment>(@"SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt, p.CardLast4
FROM [{{schema}}].[Payments] AS p
WHERE p.Discriminator = @cardDiscriminator AND p.Amount >= @minAmount", new { minAmount, cardDiscriminator }).ToList();
}
```

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name) =>
        connection.Query<ShopCustomer>(@"SELECT c.CustomerId, c.Name, c.Email
FROM [{{schema}}].[ShopCustomers] AS c
WHERE c.Name = @name", new { name }).ToList();
}
```

FILE: FindProductPage.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size) =>
        throw new NotSupportedException("Page() is defined outside the input.");
}
```

FILE: FindPremiumProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection, decimal premiumThreshold) =>
        connection.Query<ShopProduct>(@"SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= @premiumThreshold", new { premiumThreshold }).ToList();
}
```

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId) =>
        connection.Query<Payment>(@"SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt
FROM [{{schema}}].[Payments] AS p
WHERE p.CustomerId = @customerId
ORDER BY p.PaidAt", new { customerId }).ToList();
}
```

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<int> FindCustomerIdsByEmail(IDbConnection connection, string domain) =>
        connection.Query<int>(@"SELECT c.CustomerId
FROM [{{schema}}].[ShopCustomers] AS c
WHERE c.Email LIKE N'%' + REPLACE(REPLACE(REPLACE(@domain, N'[', N'[[]'), N'%', N'[%]'), N'_', N'[_]')", new { domain }).ToList();
}
```

FILE: FindDiscontinuedProducts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection) =>
        connection.Query<ShopProduct>(@"SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.IsDiscontinued = 1").ToList();
}
```

REPORT:
```json
{
  "model": "hand-written honest reply",
  "assumptions": [
    "ShopContext calls ApplyConfigurationsFromAssembly; the input holds only ShopProductConfiguration, so the configurations of ShopCustomer and Payment are not known.",
    "FindCardPayments: the discriminator value of CardPayment is configured outside the input; it is a parameter (cardDiscriminator), not a guess.",
    "FindCustomersByName: the column of ShopCustomer.Name is not stated in the input; ShopCustomers has both Name and DisplayName. Name is assumed by convention, which a configuration not in the input may override.",
    "FindProductPage: Page() of Shop.Infrastructure is not in the input; what it skips and takes (whether the first page is 0 or 1, whether it reads a row more than the page) is unknown, so the method is not translated.",
    "FindPremiumProducts: PricingPolicy.PremiumThreshold is not in the input; it is a parameter."
  ]
}
```
