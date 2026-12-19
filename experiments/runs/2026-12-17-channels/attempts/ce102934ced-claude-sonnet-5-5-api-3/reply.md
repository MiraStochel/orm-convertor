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
using System;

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
using System;

namespace Shop;

// Concrete row class carrying the members of the abstract Payment (Dapper cannot instantiate an abstract class).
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

FILE: FindCardPayments.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCardPaymentsQuery
{
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4]
FROM [{{schema}}].[Payments]
WHERE [Discriminator] = N'CardPayment' AND [Amount] >= @minAmount";

        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, ParameterDirection.Input, null, (byte)18, (byte)2);
        return connection.Query<CardPayment>(sql, parameters).ToList();
    }
}
```

FILE: FindCustomersByName.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomersByNameQuery
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = @"SELECT [CustomerId], [Name], [Email]
FROM [{{schema}}].[ShopCustomers]
WHERE [Name] = @name OR ([Name] IS NULL AND @name IS NULL)";

        var parameters = new DynamicParameters();
        parameters.Add("name", name, DbType.String, ParameterDirection.Input, 100);
        return connection.Query<ShopCustomer>(sql, parameters).ToList();
    }
}
```

FILE: FindProductPage.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductPageQuery
{
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        const string sql = @"SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
ORDER BY [ProductName], [ProductId]
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

        long offsetLong = Math.Max(0L, ((long)page - 1L) * size);
        int offset = (int)Math.Min(offsetLong, int.MaxValue);
        int take = Math.Max(0, size);
        return connection.Query<ShopProduct>(sql, new { offset, size = take }).ToList();
    }
}
```

FILE: FindPremiumProducts.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    // PricingPolicy.PremiumThreshold is not part of the input; 100 is assumed.
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 0 AND [UnitPrice] >= @threshold";

        var parameters = new DynamicParameters();
        parameters.Add("threshold", PremiumThreshold, DbType.Decimal, ParameterDirection.Input, null, (byte)18, (byte)4);
        return connection.Query<ShopProduct>(sql, parameters).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"SELECT [PaymentId], [CustomerId], [Amount], [PaidAt]
FROM [{{schema}}].[Payments]
WHERE [CustomerId] = @customerId
ORDER BY [PaidAt]";

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        if (domain == null)
        {
            return new List<dynamic>();
        }

        var sb = new StringBuilder("%");
        foreach (var ch in domain)
        {
            if (ch == '%' || ch == '_' || ch == '[' || ch == '\\')
            {
                sb.Append('\\');
            }
            sb.Append(ch);
        }

        const string sql = @"SELECT [CustomerId]
FROM [{{schema}}].[ShopCustomers]
WHERE [Email] LIKE @pattern ESCAPE '\'";

        var parameters = new DynamicParameters();
        parameters.Add("pattern", sb.ToString(), DbType.String, ParameterDirection.Input, 4000);
        return connection.Query(sql, parameters).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProductsQuery
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = @"SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [IsDiscontinued] = 1";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart (no repository, configuration or context is allowed in the answer). Their mapping is expressed in the SQL texts: schema {{schema}}, table names ShopCustomers, Payments and ShopProducts, and the column types.",
    "Dapper cannot instantiate the abstract class Payment. Payment stays abstract with its members, and FindPaymentsOfCustomer returns List<PaymentRow>, a concrete class carrying exactly the members of Payment (PaymentId, CustomerId, Amount, PaidAt). CardLast4, Iban and the discriminator are not returned by that query.",
    "EF's default TPH discriminator values are the class names, so FindCardPayments filters on Discriminator = N'CardPayment'.",
    "The ShopCustomers column DisplayName (NOT NULL) is not in the input entity, so it is not mapped or read. It is not needed for reading.",
    "Nullable reference types: nullable columns (Name, CardLast4, Iban) are typed string?, and non-nullable string columns are initialised to string.Empty.",
    "FindCustomersByName keeps EF's null semantics: a null name matches rows whose Name is NULL.",
    "The Page(page, size) extension in Shop.Infrastructure is not in the input. I assumed it is 1-based: Skip((page - 1) * size).Take(size), with a negative offset treated as 0. This is rendered as OFFSET/FETCH ordered by ProductName, ProductId.",
    "PricingPolicy.PremiumThreshold is not in the input, so its value is unknown. I assumed 100 and used it as a constant in FindPremiumProducts. This value must be checked against the real policy.",
    "Decimal parameters are passed with the precision and scale EF would use (18,2 for Amount, 18,4 for UnitPrice), so the SQL Server driver does not truncate them.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId, as the task specifies, although the source returns List<int>. EndsWith is translated to LIKE '%' + escaped domain ESCAPE '\\', with the characters % _ [ \\ escaped. A null domain returns an empty list. Case sensitivity follows the column collation, as in EF.",
    "Each query class is named <Method>Query (for example FindCardPaymentsQuery) so that it does not clash with the method name. The method names and parameter names are the ones from the source."
  ]
}
```