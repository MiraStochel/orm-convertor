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
    public string Discriminator { get; set; } = string.Empty;
    public string? CardLast4 { get; set; }
    public string? Iban { get; set; }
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
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[Discriminator] = N'CardPayment'
              AND [p].[Amount] >= CAST(@minAmount AS DECIMAL(18, 2))
            """;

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
        const string sql = """
            SELECT [s].[CustomerId], [s].[Name], [s].[Email]
            FROM [{{schema}}].[ShopCustomers] AS [s]
            WHERE [s].[Name] = @name
               OR ([s].[Name] IS NULL AND @name IS NULL)
            """;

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
        const string sql = """
            SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [s]
            ORDER BY [s].[ProductName], [s].[ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        // Assumed meaning of Page(page, size): Skip((page - 1) * size).Take(size), page numbered from 1.
        var offset = unchecked((page - 1) * size);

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
    // Stands for PricingPolicy.PremiumThreshold, whose value is not part of the input.
    // The value 100 is an assumption and has to be replaced with the real threshold.
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = """
            SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [s]
            WHERE [s].[IsDiscontinued] = CAST(0 AS bit)
              AND [s].[UnitPrice] >= CAST(@premiumThreshold AS DECIMAL(18, 4))
            """;

        return connection.Query<ShopProduct>(sql, new { premiumThreshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomerQuery
{
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[Discriminator], [p].[CardLast4], [p].[Iban]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[CustomerId] = @customerId
            ORDER BY [p].[PaidAt]
            """;

        var rows = connection.Query<PaymentRow>(sql, new { customerId }).ToList();
        var result = new List<Payment>(rows.Count);

        foreach (var row in rows)
        {
            Payment payment;
            switch (row.Discriminator)
            {
                case "CardPayment":
                    payment = new CardPayment { CardLast4 = row.CardLast4 };
                    break;
                case "BankTransfer":
                    payment = new BankTransfer { Iban = row.Iban };
                    break;
                default:
                    throw new InvalidOperationException(
                        "Unable to materialize a Payment: no payment type matches the discriminator value '" + row.Discriminator + "'.");
            }

            payment.PaymentId = row.PaymentId;
            payment.CustomerId = row.CustomerId;
            payment.Amount = row.Amount;
            payment.PaidAt = row.PaidAt;
            result.Add(payment);
        }

        return result;
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        const string sql = """
            SELECT [s].[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS [s]
            WHERE [s].[Email] LIKE @domain_endswith ESCAPE N'\'
            """;

        // Same pattern as Entity Framework Core builds for EndsWith(parameter):
        // null stays null (no row), the empty string matches every row,
        // otherwise the LIKE wildcards and the escape character are escaped and '%' is put in front.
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
            var builder = new StringBuilder();
            builder.Append('%');
            foreach (var c in domain)
            {
                if (c is '%' or '_' or '[' or '\\')
                {
                    builder.Append('\\');
                }

                builder.Append(c);
            }

            pattern = builder.ToString();
        }

        return connection.Query<dynamic>(sql, new { domain_endswith = pattern }).ToList();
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
        const string sql = """
            SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [s]
            WHERE [s].[IsDiscontinued] = CAST(1 AS bit)
            """;

        return connection.Query<ShopProduct>(sql, new { }).ToList();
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
    "A system reminder attached by the interface that carries the e-mail address of the user's account; it was ignored and is not used anywhere in the translation.",
    "An environment description supplied by the interface (working directory path, operating system and shell, current date, model name); it was ignored except for the model name written into the field 'model'."
  ],
  "assumptions": [
    "UNKNOWN VALUE: PricingPolicy.PremiumThreshold is not part of the input. FindPremiumProducts uses the placeholder 100 (private constant PremiumThreshold in FindPremiumProductsQuery), assumed to be a decimal. The query returns the same rows as the source only if the real threshold is 100; the constant has to be replaced with the real value.",
    "UNKNOWN HELPER: the extension method Page(page, size) of Shop.Infrastructure is not part of the input. It is assumed to be Skip((page - 1) * size).Take(size), with pages numbered from 1. If the source numbers pages from 0, the offset in FindProductPage has to be page * size.",
    "The input holds a configuration only for ShopProduct, although ApplyConfigurationsFromAssembly may apply others that were not given. By convention alone EF Core would find no key for ShopCustomer, because CustomerId is neither Id nor ShopCustomerId, so a configuration that is not shown probably exists. For ShopCustomer and Payment the EF Core conventions were assumed to agree with the given DDL: tables ShopCustomers and Payments, and each column named as its property.",
    "ShopCustomer.Name is assumed to map to the column [Name], not to [DisplayName]. [DisplayName] is not read and has no property.",
    "Payment, CardPayment and BankTransfer are assumed to be mapped as one table-per-hierarchy table Payments with the conventional column [Discriminator] holding the type names 'CardPayment' and 'BankTransfer'. A configuration that is not shown could define other discriminator values.",
    "The source is assumed to be compiled without nullable reference types, so ShopCustomer.Name is optional. FindCustomersByName therefore follows the C# null semantics of EF Core: a null name returns the rows whose Name is NULL. Name, CardLast4 and Iban are declared string?, and the query parameters name and domain are declared string?.",
    "FindCustomerIdsByEmail mirrors the EF Core translation of EndsWith with a parameter: LIKE with an escape character and a pattern built on the client. The characters %, _, [ and the backslash are escaped with a backslash and % is put in front. A null domain returns no row; an empty domain returns every row. The SQL parameter is named domain_endswith; the method parameter keeps the name domain.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId per row, as the task prescribes for a projection.",
    "EF Core sends a decimal parameter with the precision and scale of the compared column, and Microsoft.Data.SqlClient rounds the value to that scale by default. The translation reproduces this with CAST(@minAmount AS DECIMAL(18, 2)) and CAST(@premiumThreshold AS DECIMAL(18, 4)). For values with no more decimals than the column the cast changes nothing.",
    "FindPaymentsOfCustomer returns List<Payment>, as the source does, holding CardPayment and BankTransfer instances. Because Payment is abstract, Dapper reads the rows into the added row class PaymentRow (the members of Payment plus Discriminator, CardLast4 and Iban), and the method builds the instances from it by the discriminator.",
    "As in EF Core, FindPaymentsOfCustomer has no discriminator filter, and an unknown discriminator value throws an exception. The order is ORDER BY PaidAt only, as in the source; the order of rows with equal PaidAt is not defined in either version.",
    "CardLast4 is CHAR(4) and is returned as stored, with its trailing spaces, as EF Core returns it; nothing is trimmed.",
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart file, because the task allows no configuration and no repository class. Their content (schema, table names, key, column types) is carried in the SQL texts and the entity classes.",
    "Each query class is named after its method with the suffix Query (for example FindCardPaymentsQuery), because a C# class cannot hold a member with its own name. The query files keep the file names of the input.",
    "No command timeout, transaction or Dapper setting is set by the translation; the SQL lists the columns explicitly and uses the schema placeholder for every table."
  ]
}
```