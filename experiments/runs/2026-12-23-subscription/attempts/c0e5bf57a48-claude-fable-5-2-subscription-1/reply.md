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
    public string? CardLast4 { get; set; }
}

public class BankTransfer : Payment
{
    public string? Iban { get; set; }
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
        const string sql = @"
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt, p.CardLast4
            FROM [{{schema}}].[Payments] AS p
            WHERE p.Discriminator = N'CardPayment'
              AND p.Amount >= CAST(@minAmount AS DECIMAL(18,2))";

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
    public static List<ShopCustomer> FindCustomersByName(IDbConnection connection, string? name)
    {
        // Assumption (see the report): the property Name is mapped to the column DisplayName
        // by an entity configuration that the input does not show.
        const string sql = @"
            SELECT c.CustomerId, c.DisplayName AS Name, c.Email
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.DisplayName = @name";

        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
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
        // Assumption (see the report): Page(page, size) is Skip((page - 1) * size).Take(size),
        // with page counted from 1.
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            ORDER BY p.ProductName, p.ProductId
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

        var offset = Math.Max(0, (page - 1) * size);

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
    // Assumption (see the report): the value of PricingPolicy.PremiumThreshold is not part of the input.
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 0
              AND p.UnitPrice >= CAST(@premiumThreshold AS DECIMAL(18,4))";

        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = @"
            SELECT p.PaymentId, p.CustomerId, p.Amount, p.PaidAt, p.Discriminator, p.CardLast4, p.Iban
            FROM [{{schema}}].[Payments] AS p
            WHERE p.CustomerId = @customerId
            ORDER BY p.PaidAt";

        var payments = new List<Payment>();

        foreach (var row in connection.Query<PaymentRow>(sql, new { customerId }))
        {
            switch (row.Discriminator)
            {
                case "CardPayment":
                    payments.Add(new CardPayment
                    {
                        PaymentId = row.PaymentId,
                        CustomerId = row.CustomerId,
                        Amount = row.Amount,
                        PaidAt = row.PaidAt,
                        CardLast4 = row.CardLast4
                    });
                    break;

                case "BankTransfer":
                    payments.Add(new BankTransfer
                    {
                        PaymentId = row.PaymentId,
                        CustomerId = row.CustomerId,
                        Amount = row.Amount,
                        PaidAt = row.PaidAt,
                        Iban = row.Iban
                    });
                    break;

                default:
                    throw new InvalidOperationException(
                        "Unable to materialize a Payment: unknown discriminator value '" + row.Discriminator + "'.");
            }
        }

        return payments;
    }

    private sealed class PaymentRow
    {
        public int PaymentId { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public string? Discriminator { get; set; }
        public string? CardLast4 { get; set; }
        public string? Iban { get; set; }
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
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        const string sql = @"
            SELECT c.CustomerId AS CustomerId
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.Email LIKE @domain ESCAPE N'\'";

        // The LIKE pattern Entity Framework Core builds for EndsWith(parameter):
        // null stays null (no row), the empty string matches every row,
        // otherwise the wildcard characters and the escape character are escaped.
        string? pattern;
        if (domain is null)
        {
            pattern = null;
        }
        else if (domain.Length == 0)
        {
            pattern = "%";
        }
        else
        {
            pattern = "%" + domain
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_")
                .Replace("[", "\\[");
        }

        return connection.Query(sql, new { domain = pattern }).ToList();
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
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.IsDiscontinued = 1";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached automatically by the interface, carrying the e-mail address of the user: ignored, not used and not repeated here.",
    "An environment description supplied by the interface (working directory, platform, shell, operating system, current date, model name): ignored, except the model name, which fills the field 'model'."
  ],
  "assumptions": [
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper file of their own, because the answer may hold no configuration and no repository class. What they map (default schema, table names taken from the DbSet names ShopCustomers, ShopProducts and Payments, key, lengths, precision) is written into the SQL texts.",
    "The input is incomplete: ApplyConfigurationsFromAssembly applies every entity configuration of the assembly, and only ShopProductConfiguration is shown. A configuration of ShopCustomer must exist, because CustomerId is not a key by convention for a class named ShopCustomer (the convention needs Id or ShopCustomerId).",
    "I assumed that this unseen configuration maps the property Name to the column DisplayName. The reasons: DisplayName is NOT NULL and no other property maps to it, the property Name is a non-nullable string, and the column Name is nullable. FindCustomersByName therefore filters on DisplayName and returns it as Name. This is a guess. If Name is mapped to the column Name instead, replace c.DisplayName with c.Name in FindCustomersByName.query.cs; if the property is then optional, a null name must also match the rows whose Name is NULL.",
    "The Payment hierarchy is mapped table-per-hierarchy to the table Payments with the default discriminator of Entity Framework Core: the column Discriminator holds the class names CardPayment and BankTransfer. I assumed no custom discriminator value and no global query filter in a configuration that is not shown.",
    "The extension method Page of Shop.Infrastructure is not in the input. I assumed Skip((page - 1) * size).Take(size), with page counted from 1. A page below 1 returns the first page (the offset is clamped to 0); under this assumption the source would raise a SQL Server error there. If Page counts from 0, the offset has to be page * size.",
    "PricingPolicy.PremiumThreshold is not in the input. I assumed the decimal value 100 and wrote it as a private constant of FindPremiumProductsQuery; the rows of FindPremiumProducts match only if the real value is the same.",
    "Entity Framework Core sends minAmount as a decimal(18,2) parameter, which SqlClient rounds to two decimals. The SQL casts @minAmount to DECIMAL(18,2) to get the same comparison. The assumed threshold is cast to DECIMAL(18,4), the precision configured for UnitPrice.",
    "EndsWith(domain) is translated as Entity Framework Core 10 does it: a LIKE with a pattern built on the client, in which the percent sign, the underscore, the opening square bracket and the escape character (the backslash) are escaped. A null domain returns no row; an empty domain returns every row. The parameter @domain carries the finished pattern.",
    "FindPaymentsOfCustomer returns List<Payment> holding CardPayment and BankTransfer instances, built from the discriminator, as the source does; Payment stays abstract. A private nested row class reads the columns. An unknown discriminator value throws an InvalidOperationException, as Entity Framework Core does.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does; the order of payments with the same PaidAt is not defined in either version.",
    "The query fragments of the input have no class, so each query class is named after its method with the suffix Query (a class may not carry the name of its member). The file names of the input are kept.",
    "Nullable annotations were added for the build with nullable reference types: string? for the nullable columns CardLast4 and Iban and for the parameters name and domain, and '= null!' initialisers for the other string properties. This changes nothing at run time."
  ]
}
```