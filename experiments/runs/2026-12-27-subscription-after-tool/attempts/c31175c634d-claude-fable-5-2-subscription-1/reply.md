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
        // Table-per-hierarchy: the rows of CardPayment are the rows of Payments whose Discriminator is 'CardPayment'.
        // The CAST mirrors the decimal(18,2) type EF Core gives the parameter that is compared with Amount.
        return connection.Query<CardPayment>(
            """
            SELECT p.[PaymentId], p.[CustomerId], p.[Amount], p.[PaidAt], p.[CardLast4]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[Discriminator] = N'CardPayment' AND p.[Amount] >= CAST(@minAmount AS decimal(18, 2))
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
        // Name is a nullable column: EF Core compares with C# null semantics, so a null argument finds the rows without a name.
        return connection.Query<ShopCustomer>(
            """
            SELECT c.[CustomerId], c.[Name], c.[Email]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Name] = @name OR (@name IS NULL AND c.[Name] IS NULL)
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
        // The input does not hold Page(page, size) of Shop.Infrastructure.
        // Assumed: pages are counted from 1, that is Skip((page - 1) * size).Take(size).
        int offset = (page - 1) * size;
        return connection.Query<ShopProduct>(
            """
            SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS p
            ORDER BY p.[ProductName], p.[ProductId]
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
using System.Globalization;
using System.Reflection;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
{
    decimal PricingPolicy_PremiumThreshold = ReadPremiumThreshold();
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.IsDiscontinued = 0 AND p.UnitPrice >= @PricingPolicy_PremiumThreshold
        """, new { PricingPolicy_PremiumThreshold }).ToList();
}

// The input does not hold the class PricingPolicy, so the value of PricingPolicy.PremiumThreshold is unknown.
// It is read at run time from the application's own type when that type is loaded in the process; no value is invented.
private static decimal ReadPremiumThreshold()
{
    const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
    {
        Type[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            types = e.Types.Where(t => t is not null).Select(t => t!).ToArray();
        }

        foreach (Type type in types)
        {
            if (type.Name != "PricingPolicy" || type.ContainsGenericParameters)
            {
                continue;
            }

            object? value = type.GetField("PremiumThreshold", flags)?.GetValue(null)
                ?? type.GetProperty("PremiumThreshold", flags)?.GetValue(null);
            if (value is not null)
            {
                return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            }
        }
    }

    throw new InvalidOperationException(
        "FindPremiumProducts needs the value of PricingPolicy.PremiumThreshold, which the translated input does not hold and which no loaded assembly defines.");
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
        // Table-per-hierarchy: every row of Payments is read, and the Discriminator decides the class of the row.
        IEnumerable<PaymentRow> rows = connection.Query<PaymentRow>(
            """
            SELECT p.[PaymentId], p.[CustomerId], p.[Amount], p.[PaidAt], p.[Discriminator], p.[CardLast4], p.[Iban]
            FROM [{{schema}}].[Payments] AS p
            WHERE p.[CustomerId] = @customerId
            ORDER BY p.[PaidAt]
            """, new { customerId });

        var result = new List<Payment>();
        foreach (PaymentRow row in rows)
        {
            Payment payment = row.Discriminator switch
            {
                "CardPayment" => new CardPayment { CardLast4 = row.CardLast4! },
                "BankTransfer" => new BankTransfer { Iban = row.Iban! },
                _ => throw new InvalidOperationException(
                    $"Unable to materialize a row of 'Payment': no class of the hierarchy has the discriminator value '{row.Discriminator}'.")
            };
            payment.PaymentId = row.PaymentId;
            payment.CustomerId = row.CustomerId;
            payment.Amount = row.Amount;
            payment.PaidAt = row.PaidAt;
            result.Add(payment);
        }

        return result;
    }

    private sealed class PaymentRow
    {
        public int PaymentId { get; set; }

        public int CustomerId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaidAt { get; set; }

        public string Discriminator { get; set; } = "";

        public string? CardLast4 { get; set; }

        public string? Iban { get; set; }
    }
}
```

FILE: FindCustomerIdsByEmailQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string domain)
    {
        // EF Core translates EndsWith(parameter) into LIKE with a pattern it escapes on the client:
        // null stays null (no row), the empty string becomes '%', anything else becomes '%' + escaped text.
        string? pattern = domain is null
            ? null
            : domain.Length == 0 ? "%" : "%" + EscapeLikePattern(domain);

        return connection.Query(
            """
            SELECT c.[CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE c.[Email] LIKE @domain ESCAPE N'\'
            """, new { domain = pattern }).ToList();
    }

    private static string EscapeLikePattern(string text)
    {
        var builder = new StringBuilder(text.Length + 8);
        foreach (char c in text)
        {
            if (c == '%' || c == '_' || c == '[' || c == '\\')
            {
                builder.Append('\\');
            }

            builder.Append(c);
        }

        return builder.ToString();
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that carries the e-mail address of the user: ignored, not used and not repeated here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date): ignored.",
    "The system prompt of the interface, which names the agent and the model: used only for the field 'model'."
  ],
  "assumptions": [
    "Nothing was compiled or run and no tool was used or search made, by me or by the interface; every statement about the behaviour of EF Core 10, Dapper 2.1.79 and SqlClient comes from what I know.",
    "Kept from the program without change: the entity files ShopCustomer.cs, ShopProduct.cs and Payment.cs, and the query FindDiscontinuedProducts. FindDiscontinuedProducts reads the table and columns that ShopProductConfiguration and the conventions give ShopProduct, and I judge that it returns the same rows as the source.",
    "Changed entities: CardPayment and BankTransfer now derive from Payment, as in the source, because FindCardPayments and FindPaymentsOfCustomer need rows that carry the members of Payment. Payment stays the non-abstract class the program wrote; the source declares it abstract.",
    "Removed files: SqlQuery.sql and SqlQuery2.sql of the program. The task allows only the roles CSharpEntity and CSharpQuery with the extension .cs, and both files only repeated SQL that stands in the .cs query files.",
    "Missing configuration (FindCustomersByName, FindCustomerIdsByEmail, FindCardPayments, FindPaymentsOfCustomer): ShopContext applies every configuration of the application's assembly, and the input holds one only for ShopProduct. For ShopCustomer and the Payment hierarchy I assumed the EF Core conventions, which agree with the tables the task gives: table ShopCustomers with the columns CustomerId, Name, Email; one table Payments for the whole hierarchy with the column Discriminator holding the class names 'CardPayment' and 'BankTransfer'. If a configuration the input does not hold states something else (for example Name mapped to the column DisplayName, another discriminator, a query filter, a conversion), these four queries return other rows than the source.",
    "FindCardPayments: filters Discriminator = N'CardPayment' as EF Core does for a derived type. The argument is cast to decimal(18,2) because EF Core types the parameter after the column Amount (decimal(18,2) by convention) and SqlClient rounds the value to that scale.",
    "FindCustomersByName: assumed that Name is optional in the source model (the column is NULL, and the source looks like a project without nullable reference types). EF Core then turns a null argument into IS NULL, so the SQL does the same. If the source model has Name as required, a null argument returns no row in the source and the rows without a name here; for a non-null argument both agree. The column DisplayName is not read.",
    "FindProductPage: the input does not hold the extension method Page(page, size) of Shop.Infrastructure, so what the query needs is missing. Assumed Skip((page - 1) * size).Take(size), with pages counted from 1, written as OFFSET/FETCH. If Page counts from 0 or does anything else (clamping, another default), the query returns other rows than the source.",
    "FindPremiumProducts: the input does not hold the class PricingPolicy, so the value of PricingPolicy.PremiumThreshold is unknown and I cannot say that the query returns the same rows as the source. The program's extra parameter PricingPolicy_PremiumThreshold is removed, so the method takes only the connection and the binding error is gone. I invented no value: the method looks at run time for a static field or property PremiumThreshold of a type named PricingPolicy in the loaded assemblies and uses it; if there is none it throws an InvalidOperationException that says so. In the build the task describes that type is not present, so the query will fail there until the value is supplied.",
    "FindPaymentsOfCustomer: returns List<Payment> whose rows are CardPayment or BankTransfer instances chosen by the Discriminator (compared exactly, as the EF Core materializer does); another discriminator value throws, as it does in the source. The order is ORDER BY PaidAt alone, as in the source; the order of rows with equal PaidAt is not defined in either.",
    "FindCustomerIdsByEmail: returns List<dynamic> with one column CustomerId, as the task states for a projection. EndsWith is written as EF Core 10 writes it for a parameter: LIKE with ESCAPE N'\\' and a pattern built on the client, in which %, _, [ and \\ are escaped; a null argument returns no row and an empty argument returns every row. The SQL parameter keeps the name @domain and carries that pattern.",
    "Nullability of the entity properties is left as the program wrote it (string without annotation, which gives warnings only); Name, CardLast4 and Iban can hold null at run time where the column is NULL."
  ]
}
```