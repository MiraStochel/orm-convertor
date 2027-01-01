FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = string.Empty;
}
```

FILE: Payment.cs | CSharpEntity
```csharp
namespace Shop;

public abstract class Payment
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

public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
namespace Shop;

public class PaymentRow
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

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
        const string sql = @"
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
FROM [{{schema}}].[Payments]
WHERE [Discriminator] = N'CardPayment'
  AND [Amount] >= @minAmount;";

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
        const string sql = @"
SELECT [CustomerId], [Name], [Email]
FROM [{{schema}}].[ShopCustomers]
WHERE ([Name] = @name OR ([Name] IS NULL AND @name IS NULL));";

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

        int offset = (page - 1) * size;

        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
ORDER BY [ProductName], [ProductId]
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY;";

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
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection, decimal premiumThreshold)
    {
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 0
  AND [UnitPrice] >= @premiumThreshold;";

        return connection.Query<ShopProduct>(sql, new { premiumThreshold }).ToList();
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
        const string sql = @"
SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
FROM [{{schema}}].[Payments]
WHERE [CustomerId] = @customerId
  AND [Discriminator] IN (N'CardPayment', N'BankTransfer')
ORDER BY [PaidAt], [PaymentId];";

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
        string pattern = domain
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");

        const string sql = @"
SELECT [CustomerId]
FROM [{{schema}}].[ShopCustomers]
WHERE [Email] LIKE N'%' + @pattern ESCAPE '\';";

        return connection.Query<dynamic>(sql, new { pattern }).ToList();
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
        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 1;";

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
    "The Page(page, size) extension from Shop.Infrastructure is not in the input. It is assumed to be 1-based paging: Skip((page - 1) * size).Take(size), so it is translated to OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY over ORDER BY ProductName, ProductId. page is assumed to be at least 1.",
    "FindProductPage returns an empty list when size is 0 or less, because SQL Server rejects FETCH NEXT 0 ROWS. This guard is assumed to match the source's Take behaviour for size 0.",
    "PricingPolicy.PremiumThreshold is not in the input and its value is unknown. FindPremiumProducts therefore takes an extra decimal parameter premiumThreshold (the type follows UnitPrice) in place of the constant. The caller must pass the value of PricingPolicy.PremiumThreshold. The source has no ORDER BY for this query, so none is added.",
    "Shop.cs maps ShopCustomer, Payment hierarchy and ShopProduct. The entity files keep only the columns each query reads: ShopCustomer has CustomerId, Name and Email (DisplayName is not read by the source entity). Name is nullable and is typed string?. Email, ProductName and Sku are non-nullable and initialised to string.Empty to avoid nullable warnings. CardLast4 and Iban are nullable and typed string?.",
    "Payment is kept abstract as the TPH base of CardPayment and BankTransfer. FindPaymentsOfCustomer returns a new concrete row class PaymentRow carrying the Payment members (PaymentId, CustomerId, Amount, PaidAt), because Dapper cannot instantiate an abstract class.",
    "The Payments table is read as TPH with the Discriminator column. Discriminator values are the default EF values, the class names: 'CardPayment' and 'BankTransfer'. No discriminator is configured in the input. FindCardPayments filters on Discriminator = 'CardPayment', as EF does for the derived DbSet.",
    "FindPaymentsOfCustomer filters Discriminator IN ('CardPayment', 'BankTransfer'). Payment is abstract, so EF excludes the root discriminator value from the query. The source has no tie-breaker for equal PaidAt values, so ORDER BY PaidAt, PaymentId is used to give a deterministic order. Rows with equal PaidAt may therefore be ordered differently from an unordered EF query.",
    "FindCustomersByName compares Name with null-aware semantics: (Name = @name OR (Name IS NULL AND @name IS NULL)). This matches the EF translation of comparing a nullable column with a parameter that may be null. The collation SQL_Latin1_General_CP1_CI_AS provides the case-insensitive comparison.",
    "FindCustomerIdsByEmail translates EndsWith(domain) to Email LIKE N'%' + @pattern ESCAPE '\\', where the domain is escaped in C# for \\, %, _ and [ so that it matches literally. An empty domain matches every customer, as in EF. The source has no ORDER BY, so none is added. The query returns List<dynamic> with one column CustomerId, as the specification requires.",
    "Query class names are the method names with the suffix Query (for example FindCardPaymentsQuery), because a class cannot share its name with a member. The query files keep the input file names with the .cs extension.",
    "ShopContext.cs and ShopProductConfiguration.cs are EF mapping code with no Dapper equivalent, so no files are produced for them. Their facts are applied in the SQL and entity types: the schema {{schema}}, the key and the max lengths and precision are already in the table definitions. ValueGeneratedNever only affects writes and has no effect on reads.",
    "The SQL uses the schema placeholder {{schema}} in every table reference, in square brackets. Unicode literals (N'...') are used for the discriminator values, matching the NVARCHAR column type.",
    "CardLast4 is CHAR(4), so values shorter than four characters come back padded. EF returns the same padded value, so no trimming is added.",
    "Dapper runs with default settings: no type handlers and no type maps. Property names match column names exactly, and the anonymous parameter objects use the parameter names from the specification.",
    "No transaction, connection management or command timeout handling is added, because the caller supplies the open connection and the environment."
  ]
}
```