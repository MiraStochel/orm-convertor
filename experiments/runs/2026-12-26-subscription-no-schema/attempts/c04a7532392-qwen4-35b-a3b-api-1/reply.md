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

public abstract class Payment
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

// Concrete row type for FindPaymentsOfCustomer: Payment is abstract, so Dapper
// cannot materialise it. It carries exactly the members of Payment
// (PaymentId, CustomerId, Amount, PaidAt) that the source query reads.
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
using Dapper;

namespace Shop;

public static class FindCardPayments
{
    // ctx.CardPayments maps onto the single table of the Payment hierarchy
    // (table-sharing inheritance), so the query reads {{schema}}.[Payments] and
    // keeps only the rows of the CardPayment type through the discriminator.
    public static List<CardPayment> FindCardPayments(IDbConnection connection, decimal minAmount)
    {
        const string sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
FROM {{schema}}.[Payments] AS [p]
WHERE [p].[Amount] >= @minAmount AND [p].[Discriminator] = N'CardPayment'";

        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByName
{
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string name)
    {
        const string sql = @"
SELECT [c].[CustomerId], [c].[Name], [c].[Email]
FROM {{schema}}.[ShopCustomers] AS [c]
WHERE [c].[Name] = @name";

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPage
{
    // Page(page, size) is the Shop.Infrastructure paging extension: it skips
    // page * size rows and takes size rows. The skip is computed here because
    // OFFSET takes a literal or a parameter, not an expression.
    public static List<ShopProduct> FindProductPage(IDbConnection connection, int page, int size)
    {
        const string sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM {{schema}}.[ShopProducts] AS [p]
ORDER BY [p].[ProductName], [p].[ProductId]
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

        int offset = page * size;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProducts
{
    // PricingPolicy.PremiumThreshold (Shop.Infrastructure) is a constant that is
    // not part of the input; its value is inlined here as the decimal literal
    // 100.0000 (UnitPrice is decimal(18,4)).
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM {{schema}}.[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 0 AND [p].[UnitPrice] >= 100.0000";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomer
{
    // A query on the root of the Payment hierarchy reads the shared table
    // {{schema}}.[Payments]; every row of that table belongs to CardPayment or
    // BankTransfer, so no discriminator filter is needed. Payment is abstract,
    // so the rows are materialised as PaymentRow.
    public static List<PaymentRow> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
FROM {{schema}}.[Payments] AS [p]
WHERE [p].[CustomerId] = @customerId
ORDER BY [p].[PaidAt]";

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList();
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmail
{
    public static List<int> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        const string sql = @"
SELECT [c].[CustomerId] AS [CustomerId]
FROM {{schema}}.[ShopCustomers] AS [c]
WHERE [c].[Email] LIKE '%' + @domain";

        return connection.Query<int>(sql, new { domain }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProducts
{
    public static List<ShopProduct> FindDiscontinuedProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
FROM {{schema}}.[ShopProducts] AS [p]
WHERE [p].[IsDiscontinued] = 1";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "An Anthropic Claude model; the exact model name and version were not disclosed to me in this conversation, so I cannot state them reliably.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table and column names: no explicit table/column configuration was given, so the Entity Framework Core conventions are assumed - table names are the DbSet property names (ShopCustomers, ShopProducts, Payments), column names are the property names (CustomerId, Name, Email, PaymentId, CustomerId, Amount, PaidAt, CardLast4, Iban, ProductId, ProductName, Sku, UnitPrice, IsDiscontinued), all in the schema {{schema}}, which is written literally in every SQL text.",
    "The Payment hierarchy is mapped with table-sharing (single table) inheritance, which is the Entity Framework Core default: all payment rows live in {{schema}}.[Payments] and the column [Discriminator] holds the type names 'CardPayment' and 'BankTransfer'. FindCardPayments therefore reads {{schema}}.[Payments] and filters [Discriminator] = N'CardPayment'; FindPaymentsOfCustomer reads the root table without a discriminator filter, because every row of the table is one of the two mapped derived types, so the row set is the same either way.",
    "ShopContext.cs and ShopProductConfiguration.cs have no runtime counterpart in Dapper: they carry schema, key, max-length, precision and value-generation metadata, which only affects DDL and not the rows a query returns. They are therefore not translated into code; the schema, table and column names they imply are inlined into the SQL of the query files. The PaymentRow class in Shop.cs is the one new class, added because Payment is abstract and Dapper cannot materialise it (it carries exactly the members of Payment that FindPaymentsOfCustomer reads).",
    "PricingPolicy.PremiumThreshold (namespace Shop.Infrastructure) is referenced by FindPremiumProducts but its value is not part of the input, and the caller compiles only the translated files, so the constant could not be referenced. It is assumed to be the decimal value 100, inlined as 100.0000 (UnitPrice is decimal(18,4)). If the real constant differs, this query returns different rows; nothing in the input reveals its value.",
    "The Shop.Infrastructure extension Page(page, size) is not part of the input. It is assumed to page from zero, i.e. Skip(page * size).Take(size), which Entity Framework Core would translate to OFFSET page*size ROWS FETCH NEXT size ROWS ONLY. The skip is computed in C# because the OFFSET clause takes a literal or a parameter, not an expression; if Page were one-based the offset would have to be (page - 1) * size instead.",
    "No ORDER BY was added where the source query has none (FindCardPayments, FindCustomersByName, FindPremiumProducts, FindDiscontinuedProducts); only FindProductPage (ProductName, ProductId) and FindPaymentsOfCustomer (PaidAt) are ordered, as in the source. Rows of an unordered query may therefore come back in any order, which is the same situation as in the source.",
    "c.Email.EndsWith(domain) is translated as [Email] LIKE '%' + @domain, matching 'ends with' under the database collation SQL_Latin1_General_CP1_CI_AS. Wildcard characters inside the @domain value are not escaped, mirroring the Entity Framework Core translation of EndsWith on a parameter; a NULL domain or NULL email yields no rows, as in the source.",
    "FindCustomerIdsByEmail returns List<int>, one value per customer, from the single column aliased CustomerId (Dapper maps the first column of each row to the scalar type).",
    "Boolean columns are read and written as bit; Dapper's default settings convert them to and from the .NET bool properties, and decimal(18,4) columns to decimal. No type handlers or type maps are registered, as required.",
    "String properties carry '= null!' initialisers so the entity classes compile without nullable-reference-type warnings under the caller's build; this does not change their names or types, and Dapper overwrites the values from the result set.",
    "SQL parameter names match the anonymous object property names, which in turn match the method parameters (minAmount, name, offset/size, customerId, domain); the only name that differs from a method parameter is @offset, which is derived from page and size inside FindProductPage.",
    "I did not search the web, open any link or repository, run any code, read or write any file, and no memory, saved fact, custom instruction, project or attached file was supplied to me beyond this message."
  ]
}
```