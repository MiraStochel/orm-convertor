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
        // The CAST mirrors EF Core, which sends the parameter with the type of the column, decimal(18,2).
        return connection.Query<CardPayment>(
            """
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt, p.CardLast4
            FROM {{schema}}.Payments AS p
            WHERE p.Discriminator = N'CardPayment'
              AND p.Amount >= CAST(@minAmount AS decimal(18,2))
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
        // Assumption: the property Name is mapped to the column DisplayName (see the report).
        return connection.Query<ShopCustomer>(
            """
            SELECT c.CustomerId, c.DisplayName AS Name, c.Email
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.DisplayName = @name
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
        // Assumption: Page(page, size) counts pages from 1 (see the report).
        int skip = (page - 1) * size;

        return connection.Query<ShopProduct>(
            """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            ORDER BY p.ProductName, p.ProductId
            OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY
            """, new { skip, size }).ToList();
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
    // PLACEHOLDER: the input does not hold the value of PricingPolicy.PremiumThreshold.
    // Replace it with the value of the application (see the report).
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        return connection.Query<ShopProduct>(
            """
            SELECT *
            FROM {{schema}}.ShopProducts AS p
            WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= @PremiumThreshold
            """, new { PremiumThreshold }).ToList();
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
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // EndsWith matches the text literally, so the wildcards of LIKE are escaped, as EF Core does.
        string? pattern = domain is null
            ? null
            : "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");

        return connection.Query(
            """
            SELECT c.CustomerId
            FROM {{schema}}.ShopCustomers AS c
            WHERE c.Email LIKE @pattern ESCAPE N'\'
            """, new { pattern }).ToList();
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was ignored.",
    "The interface supplied environment information (agent description, working directory, operating system, shell, current date) and general instructions; none of it was used for the translation."
  ],
  "assumptions": [
    "FindPremiumProducts - MISSING INPUT: the value of PricingPolicy.PremiumThreshold is not in the input and nothing in the input hints at it. The constant 100 in FindPremiumProductsQuery.cs is an invented placeholder, so the query runs but its rows are not known to be those of the source. Replace the constant with the real value. The extra method parameter the program had generated was removed, because the source method has no parameter.",
    "FindProductPage - MISSING INPUT: the extension method Page(page, size) of Shop.Infrastructure is not in the input. It is assumed to be Skip((page - 1) * size).Take(size), with pages counted from 1 and no clamping of the arguments. If it counts from 0, the offset must be page * size.",
    "FindCustomersByName - MISSING INPUT: ApplyConfigurationsFromAssembly may apply a configuration of ShopCustomer that the input does not hold. The property Name is assumed to be mapped to the column DisplayName, not to the column Name that the convention would give. This is an inference: the table has both columns, DisplayName is NOT NULL without a default and no property of the entity is named after it, and the other string properties outside the payment hierarchy map to NOT NULL columns while the column Name is nullable. If no such configuration exists, replace c.DisplayName by c.Name in the select list and in the condition; a null argument would then also have to match rows whose Name is NULL.",
    "FindCustomerIdsByEmail - MISSING INPUT: the same configuration of ShopCustomer is not in the input. The property Email is assumed to be mapped to the column Email, the table to be ShopCustomers, and no query filter to exist.",
    "FindCustomerIdsByEmail: EndsWith is written as LIKE with an escaped pattern, as EF Core 10 does for a parameter; an empty domain matches every customer and a null domain none.",
    "FindCardPayments - MISSING INPUT: a configuration of the payment hierarchy is not in the input. The hierarchy is assumed to be mapped by convention to the one table Payments, with the column Discriminator holding the class name, so card payments are the rows with the value 'CardPayment'. If a configuration sets other values with HasValue, the literal must be changed.",
    "FindCardPayments: minAmount is cast to decimal(18,2), because EF Core sends the parameter with the precision and scale of the column, which rounds a value with more decimal places.",
    "FindPaymentsOfCustomer - MISSING INPUT: a configuration of Payment is not in the input. No query filter is assumed, and every row of Payments is assumed to hold a known discriminator value; EF Core puts no discriminator condition on a query over the root of the hierarchy.",
    "FindPaymentsOfCustomer: the rows are returned as Payment, which the program made non-abstract, with the members of the base class only. The order is by PaidAt alone, as in the source; the order of payments with the same PaidAt is undefined in both.",
    "CardPayment now derives from Payment, because FindCardPayments has to return the members of the base class. BankTransfer stays as the program wrote it, without the base class, because no query returns it.",
    "FindDiscontinuedProducts and the classes ShopCustomer, ShopProduct, Payment and BankTransfer are unchanged from the translation of the program.",
    "The files SqlQuery.sql and SqlQuery2.sql of the program were left out: the task allows only the roles CSharpEntity and CSharpQuery, and their SQL texts only repeated those of the query files.",
    "ShopContext and ShopProductConfiguration have no counterpart in Dapper; their schema, table and column names are carried by the SQL texts.",
    "The code was not compiled or run."
  ]
}
```