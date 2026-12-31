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

public class CardPayment : Payment
{
    public string CardLast4 { get; set; }

}
```

FILE: BankTransfer.cs | CSharpEntity
```csharp
namespace Shop;

public class BankTransfer : Payment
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
            WHERE p.Discriminator = 'CardPayment' AND p.Amount >= @minAmount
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
        int offset = page * size;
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
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(
            """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= 100
            """).ToList();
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
    public static List<int> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        return connection.Query<int>(
            """
            SELECT c.CustomerId
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.Email LIKE '%' + @domain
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
  "model": "Claude (Anthropic); the interface did not state a version number",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness (query FindPremiumProducts, unit FindPremiumProducts.query.cs): the input holds neither PricingPolicy nor Shop.Infrastructure, so the value of PricingPolicy.PremiumThreshold is unknown. The method takes no parameter, as the caller requires, so the threshold is inlined in the SQL as the decimal literal 100. If the real threshold differs, this query returns other rows; nothing in the input can settle it.",
    "Incompleteness (query FindProductPage, unit FindProductPage.query.cs): the extension method Page(page, size) of Shop.Infrastructure is not in the input, so its meaning is unknown. It is read as Skip(page * size).Take(size) with a zero-based page, which is translated to ORDER BY p.ProductName, p.ProductId OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY, the offset computed in C# because T-SQL takes a plain offset. If the source counts pages from one, or takes the size differently, the rows and their order differ.",
    "Convention (queries FindCardPayments, FindPaymentsOfCustomer; entities Payment, CardPayment, BankTransfer): OnModelCreating of the input holds no discriminator mapping, so the EF Core table-per-hierarchy defaults over {{schema}}.Payments apply - one column Discriminator holding the entity type names, 'CardPayment' and 'BankTransfer'. FindCardPayments filters on Discriminator = 'CardPayment'.",
    "Supplied (entity CardPayment, entity BankTransfer): both derive from Payment again, as the input has them; the translation had lost the inheritance, and FindCardPayments needs the members of Payment (PaymentId, CustomerId, Amount, PaidAt) beside CardLast4 to return the same rows. BankTransfer is restored for the same reason, though no query reads it.",
    "Assumption (query FindPaymentsOfCustomer): the source returns instances of the derived types, but the caller compares the members of Payment, so the query returns the entity class Payment with PaymentId, CustomerId, Amount and PaidAt read from {{schema}}.Payments, over both discriminator values, ordered by PaidAt. The source states no tie-break, so rows with equal PaidAt may come in any order in both queries.",
    "Assumption (query FindCustomerIdsByEmail): EndsWith is pushed to the database by the source, so the comparison follows the database collation; it is written as Email LIKE '%' + @domain, and a '%' or '_' inside domain acts as a wildcard there, as it does in the source translation.",
    "Assumption (query FindCustomersByName): a null name is compared as [Name] = @name, which matches no row in both the source and this translation; Name is nullable in the table and the property is declared non-nullable, as the translation had it.",
    "Convention (all queries): the tables are named in the SQL text with the schema {{schema}}, since the target records no table name or schema on the entity classes; Dapper maps the columns of each SELECT to the properties of the same name, and DefaultTypeMap.MatchNamesWithUnderscores is false, so no column needs renaming.",
    "Loss: the SqlQuery.sql files the translation emitted are not files of the answer's roles (only CSharpEntity and CSharpQuery) and are not part of this translation; the SQL they held is in the query files.",
    "Note: the nullability of the columns is not recorded in the target, so the string properties are declared as the translation declares them; under nullable reference types this yields warnings, not errors, and it changes no row.",
    "Note: I did not search the web, open any link or repository, run code, read or write files, or use any tool; no context beyond this message was supplied by my interface."
  ]
}
```