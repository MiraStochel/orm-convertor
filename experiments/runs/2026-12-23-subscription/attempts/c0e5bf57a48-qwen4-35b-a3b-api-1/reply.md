FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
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
    public string CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string Iban { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

// Concrete row type for FindPaymentsOfCustomer: Payment is abstract, so this
// row class carries the members of Payment (PaymentId, CustomerId, Amount, PaidAt).
public class PaymentRow : Payment
{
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
        const string sql = @"
            SELECT *
            FROM {{schema}}.Payments AS p
            WHERE p.Discriminator = N'CardPayment' AND p.Amount >= @minAmount";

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
        const string sql = @"
            SELECT *
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.Name = @name";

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
        // T-SQL OFFSET does not accept an arithmetic expression, so the row offset
        // (page * size) is computed here and passed as a parameter.
        int offset = page * size;

        const string sql = @"
            SELECT *
            FROM {{schema}}.ShopProducts AS p
            ORDER BY p.ProductName, p.ProductId
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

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
        // PricingPolicy.PremiumThreshold was not supplied with the input; assumed 100.0.
        const string sql = @"
            SELECT *
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= 100.0";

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
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt
            FROM {{schema}}.Payments AS p
            WHERE p.CustomerId = @customerId
            ORDER BY p.PaidAt";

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
        const string sql = @"
            SELECT c.CustomerId
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.Email LIKE N'%' + @domain";

        return connection.Query(sql, new { domain }).ToList();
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
        const string sql = @"
            SELECT *
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 1";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen (Alibaba Group); exact version not disclosed to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindProductPage: the Shop.Infrastructure.Page extension was not supplied, so its meaning is inferred. Assumed 0-based pagination Skip(page * size).Take(size), i.e. OFFSET = page * size and FETCH NEXT = size, compared in order by ProductName then ProductId. The offset is computed in C# (page * size) because T-SQL OFFSET/FETCH do not accept an arithmetic expression.",
    "FindPremiumProducts: PricingPolicy.PremiumThreshold was not supplied with the input. Assumed to be 100.0 and inlined into the WHERE clause. The real constant decides which products are 'premium', so this is a guess and the only way the translated rows can differ from the source.",
    "FindCardPayments: the Payment hierarchy is mapped as Table-Per-Hierarchy (single Payments table with a Discriminator column). Assumed EF Core's default discriminator value for CardPayment is its type short name 'CardPayment', so the SQL filters Discriminator = N'CardPayment'.",
    "FindPaymentsOfCustomer: Payment is abstract, so a concrete row class PaymentRow : Payment (carrying Payment's members PaymentId, CustomerId, Amount, PaidAt) is returned as List<PaymentRow>. Ordered by PaidAt only, matching the source OrderBy(p => p.PaidAt); ties would be non-deterministic in both source and translation.",
    "FindCustomerIdsByEmail: Email.EndsWith(domain) assumed to translate to Email LIKE N'%' + @domain, returning one row per customer with a single column CustomerId as List<dynamic>. Assumes domain is non-null and contains no LIKE wildcard characters (%, _, [); a typical email domain satisfies this.",
    "FindCustomersByName: assumes a non-null name; simple equality Name = @name, which is case-insensitive under collation SQL_Latin1_General_CP1_CI_AS.",
    "ShopContext.cs and ShopProductConfiguration.cs are EF Core infrastructure (DbContext and IEntityTypeConfiguration) with no Dapper counterpart and no CSharpEntity/CSharpQuery role, so no file is emitted for them. The default schema {{schema}} and the column mappings they encode are reflected in the entity classes and in the query SQL.",
    "Entity classes keep the input's names, properties and declared nullability; BankTransfer is retained even though no query selects it. Non-nullable string properties without initializers (as in the input) may raise nullable-reference warnings, which are not compile errors.",
    "Every table is read from schema {{schema}} (written literally in the SQL and replaced by the caller before compilation); no table, schema or object is created or altered."
  ]
}
```