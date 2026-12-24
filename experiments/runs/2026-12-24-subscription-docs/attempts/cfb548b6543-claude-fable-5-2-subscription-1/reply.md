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
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[Discriminator] = N'CardPayment' AND [p].[Amount] >= @minAmount";

        // EF Core sends this parameter as decimal(18,2), the store type of Payment.Amount,
        // so the driver adjusts the value to two decimal places before the comparison.
        var parameters = new DynamicParameters();
        parameters.Add("minAmount", minAmount, DbType.Decimal, ParameterDirection.Input, precision: (byte)18, scale: (byte)2);

        return connection.Query<CardPayment>(sql, parameters).ToList();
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
        // C# equality as EF Core translates it for a nullable column:
        // a null argument matches the rows whose Name is NULL.
        const string sql = @"
SELECT [s].[CustomerId], [s].[Name], [s].[Email]
FROM [{{schema}}].[ShopCustomers] AS [s]
WHERE [s].[Name] = @name OR ([s].[Name] IS NULL AND @name IS NULL)";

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
        const string sql = @"
SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [s]
ORDER BY [s].[ProductName], [s].[ProductId]
OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY";

        // ASSUMPTION: the Page(page, size) extension of Shop.Infrastructure is not part of the input.
        // It is taken as the 1-based Skip((page - 1) * size).Take(size).
        int offset = (page - 1) * size;

        return connection.Query<ShopProduct>(sql, new { offset, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Dapper;

namespace Shop;

public static class FindPremiumProductsQuery
{
    public static List<ShopProduct> FindPremiumProducts(IDbConnection connection)
    {
        const string sql = @"
SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [s]
WHERE [s].[IsDiscontinued] = CAST(0 AS bit) AND [s].[UnitPrice] >= @premiumThreshold";

        decimal premiumThreshold = ResolvePremiumThreshold();

        return connection.Query<ShopProduct>(sql, new { premiumThreshold }).ToList();
    }

    // PricingPolicy.PremiumThreshold is application code that is not part of the input, so its value
    // is unknown here. No value is invented: the member is read at run time from the application's
    // PricingPolicy type if such a type is loaded, and the query fails loudly otherwise.
    private static decimal ResolvePremiumThreshold()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type?[] types;
            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types;
            }

            foreach (Type? type in types)
            {
                if (type is null || type.Name != "PricingPolicy" || type.ContainsGenericParameters)
                {
                    continue;
                }

                object? value = null;
                FieldInfo? field = type.GetField("PremiumThreshold", flags);
                if (field is not null)
                {
                    value = field.GetValue(null);
                }
                else
                {
                    PropertyInfo? property = type.GetProperty("PremiumThreshold", flags);
                    if (property is not null && property.CanRead && property.GetIndexParameters().Length == 0)
                    {
                        value = property.GetValue(null);
                    }
                }

                if (value is not null)
                {
                    return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
                }
            }
        }

        throw new InvalidOperationException(
            "FindPremiumProducts needs the value of PricingPolicy.PremiumThreshold. That type was not part of the " +
            "translated input and no loaded assembly defines it, so the threshold is unknown.");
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
        const string sql = @"
SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[Discriminator], [p].[CardLast4], [p].[Iban]
FROM [{{schema}}].[Payments] AS [p]
WHERE [p].[CustomerId] = @customerId
ORDER BY [p].[PaidAt]";

        var result = new List<Payment>();

        foreach (PaymentRecord record in connection.Query<PaymentRecord>(sql, new { customerId }))
        {
            Payment payment = record.Discriminator switch
            {
                "CardPayment" => new CardPayment
                {
                    PaymentId = record.PaymentId,
                    CustomerId = record.CustomerId,
                    Amount = record.Amount,
                    PaidAt = record.PaidAt,
                    CardLast4 = record.CardLast4
                },
                "BankTransfer" => new BankTransfer
                {
                    PaymentId = record.PaymentId,
                    CustomerId = record.CustomerId,
                    Amount = record.Amount,
                    PaidAt = record.PaidAt,
                    Iban = record.Iban
                },
                _ => throw new InvalidOperationException(
                    "Unable to materialize an instance of 'Payment'. No discriminator matched the value '" +
                    record.Discriminator + "'.")
            };

            result.Add(payment);
        }

        return result;
    }

    // One row of the table Payments (table-per-hierarchy), before it is turned into CardPayment or BankTransfer.
    private sealed class PaymentRecord
    {
        public int PaymentId { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public string Discriminator { get; set; } = string.Empty;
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
using System.Text;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmailQuery
{
    public static List<dynamic> FindCustomerIdsByEmail(IDbConnection connection, string? domain)
    {
        const string sql = @"
SELECT [s].[CustomerId]
FROM [{{schema}}].[ShopCustomers] AS [s]
WHERE [s].[Email] LIKE @domain ESCAPE N'\'";

        return connection.Query(sql, new { domain = ToEndsWithPattern(domain) }).ToList();
    }

    // The pattern EF Core builds for string.EndsWith(parameter) on SQL Server:
    // null stays null (no row matches), the empty string matches every row,
    // and the LIKE wildcards %, _ and [ and the escape character are escaped with a backslash.
    private static string? ToEndsWithPattern(string? value)
    {
        if (value is null)
        {
            return null;
        }

        if (value.Length == 0)
        {
            return "%";
        }

        var builder = new StringBuilder(value.Length + 1);
        builder.Append('%');

        foreach (char c in value)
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
SELECT [s].[ProductId], [s].[ProductName], [s].[Sku], [s].[UnitPrice], [s].[IsDiscontinued]
FROM [{{schema}}].[ShopProducts] AS [s]
WHERE [s].[IsDiscontinued] = CAST(1 AS bit)";

        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a 'userEmail' context entry (the user's e-mail address). It was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform and shell, OS version, current date, model identity). Only the model identity was used, for the 'model' field of this report; the rest was ignored."
  ],
  "assumptions": [
    "UNKNOWN INPUT - PricingPolicy.PremiumThreshold: the type PricingPolicy is not in the input, so the threshold of FindPremiumProducts is unknown. I did not invent a number. The method reads the static field or property PremiumThreshold from a type named PricingPolicy in the loaded assemblies by reflection, and throws InvalidOperationException if there is none. In a build of only these files plus Dapper it will therefore throw until the real value is supplied. The value is sent as a plain decimal parameter, which is equivalent to EF Core's SQL for any threshold with at most 4 decimal places.",
    "UNKNOWN INPUT - Page(page, size): the extension method from Shop.Infrastructure is not in the input. I assumed the common 1-based form Skip((page - 1) * size).Take(size), translated to OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY. If the real extension is 0-based or clamps its arguments, FindProductPage returns a different page.",
    "UNKNOWN INPUT - hidden configurations: ShopContext calls ApplyConfigurationsFromAssembly, but only ShopProductConfiguration is shown. I assumed no other configuration exists and used EF Core conventions for the rest: tables ShopCustomers, ShopProducts and Payments (DbSet names), columns named after the properties, and table-per-hierarchy for Payment with the column Discriminator holding 'CardPayment' and 'BankTransfer'.",
    "ShopCustomer.Name is mapped to the column [Name], not to [DisplayName]; nothing in the input maps [DisplayName], so it is not read. If a hidden configuration maps Name to DisplayName, FindCustomersByName is wrong.",
    "Null semantics of FindCustomersByName: the source declares 'string Name' without nullable annotations and the column [Name] is nullable, so I assumed the property is optional in the EF model. EF Core then matches rows with Name IS NULL when the argument is null, and the SQL reproduces that. If the source is compiled with nullable reference types enabled, Name is required, EF Core returns no row for a null argument, and the 'OR ... IS NULL' branch must be removed.",
    "FindCardPayments: EF Core sends minAmount as decimal(18,2), the default store type of Payment.Amount, so the driver adjusts the value to 2 decimal places. The translation sets the same precision and scale on the Dapper parameter so that an argument with more decimals compares the same way.",
    "FindCustomerIdsByEmail: EF Core 10 translates EndsWith(parameter) to LIKE with a pattern built on the client. The translation builds the same pattern: a null argument gives no rows, an empty string matches every row, and the characters %, _, [ and backslash are escaped with ESCAPE backslash. It returns List<dynamic> with the single column CustomerId.",
    "FindPaymentsOfCustomer returns List<Payment> whose elements are CardPayment or BankTransfer instances, as EF Core materializes them; Payment stays abstract as in the input. EF Core adds no discriminator filter to a query on the root of a complete hierarchy and throws on an unknown discriminator value; the translation does the same. Rows are read through a private nested row class in the query file.",
    "FindPaymentsOfCustomer orders by PaidAt only, exactly like the source. The order of rows with equal PaidAt is not defined in the source either, so no tie-breaker was added.",
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart file, because the task allows no context, repository or configuration class. Their content (schema, table names, key, Sku as varchar(32), UnitPrice precision) lives in the SQL texts and the entity classes.",
    "To compile cleanly with nullable reference types enabled, properties for nullable columns are declared 'string?' (Name, CardLast4, Iban), other strings are initialised to string.Empty, and the parameters name and domain are declared 'string?'. Class, property, method and parameter names are unchanged.",
    "Each query file keeps its input file name and holds one public static class named <MethodName>Query, because a class cannot have a member with its own name; the method keeps the source method's name. Private helper members are added in FindPremiumProducts, FindPaymentsOfCustomer and FindCustomerIdsByEmail only."
  ]
}
```