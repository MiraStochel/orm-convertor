FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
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
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: PaymentRow.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt], [p].[CardLast4]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[Discriminator] = N'CardPayment'
              AND [p].[Amount] >= CAST(@minAmount AS decimal(18, 2))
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
            SELECT [c].[CustomerId], [c].[Name], [c].[Email]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Name] = @name
               OR ([c].[Name] IS NULL AND @name IS NULL)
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
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            ORDER BY [p].[ProductName], [p].[ProductId]
            OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
            """;

        // ASSUMPTION: the Page(page, size) extension of Shop.Infrastructure is not part of the input.
        // It is taken as 1-based: Skip((page - 1) * size).Take(size).
        int offset = (page - 1) * size;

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
        const string sql = """
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[IsDiscontinued] = CAST(0 AS bit)
              AND [p].[UnitPrice] >= CAST(@premiumThreshold AS decimal(18, 4))
            """;

        // ASSUMPTION: PricingPolicy.PremiumThreshold is not part of the input.
        // 100 is a placeholder and must be replaced with the real value of the application.
        const decimal premiumThreshold = 100m;

        return connection.Query<ShopProduct>(sql, new { premiumThreshold }).ToList();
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
    public static List<Payment> FindPaymentsOfCustomer(IDbConnection connection, int customerId)
    {
        const string sql = """
            SELECT [p].[PaymentId], [p].[CustomerId], [p].[Amount], [p].[PaidAt]
            FROM [{{schema}}].[Payments] AS [p]
            WHERE [p].[CustomerId] = @customerId
            ORDER BY [p].[PaidAt]
            """;

        return connection.Query<PaymentRow>(sql, new { customerId }).ToList<Payment>();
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
            SELECT [c].[CustomerId] AS [CustomerId]
            FROM [{{schema}}].[ShopCustomers] AS [c]
            WHERE [c].[Email] LIKE @pattern ESCAPE N'\'
            """;

        // Same pattern EF Core builds for EndsWith(parameter):
        // null stays null (no row), the empty string matches every non-null value,
        // otherwise '%' + the value with \ % _ [ escaped by \.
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
            var builder = new StringBuilder(domain.Length + 1);
            builder.Append('%');
            foreach (char c in domain)
            {
                if (c is '\\' or '%' or '_' or '[')
                {
                    builder.Append('\\');
                }

                builder.Append(c);
            }

            pattern = builder.ToString();
        }

        return connection.Query<dynamic>(sql, new { pattern }).ToList();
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
            SELECT [p].[ProductId], [p].[ProductName], [p].[Sku], [p].[UnitPrice], [p].[IsDiscontinued]
            FROM [{{schema}}].[ShopProducts] AS [p]
            WHERE [p].[IsDiscontinued] = CAST(1 AS bit)
            """;

        return connection.Query<ShopProduct>(sql, new { }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "UNVERIFIABLE - FindPremiumProducts: PricingPolicy.PremiumThreshold is not defined anywhere in the input, so its value cannot be known. The local constant premiumThreshold = 100m is an invented placeholder; the query returns the source's rows only if the real value is 100, and the constant must be replaced with the real value otherwise.",
    "UNVERIFIABLE - FindProductPage: the Page(page, size) extension from Shop.Infrastructure is not in the input. I assumed the common 1-based form Skip((page - 1) * size).Take(size), translated to OFFSET (page - 1) * size ROWS FETCH NEXT size ROWS ONLY. If the helper is 0-based, the offset must be page * size.",
    "ShopContext applies every configuration in its assembly, but only ShopProductConfiguration is given. ShopCustomer.CustomerId is not a key by EF Core convention, so at least one configuration (declaring that key) must exist that is not shown. I assumed the hidden configurations change no table name, column name, column type, inheritance strategy or discriminator, and add no query filter.",
    "Table names follow EF Core conventions (the DbSet property names): ShopCustomers, ShopProducts and Payments. Column names equal property names.",
    "Payment, CardPayment and BankTransfer are assumed to use the default table-per-hierarchy mapping: one table Payments with a column Discriminator holding 'CardPayment' or 'BankTransfer'. FindCardPayments filters on Discriminator = N'CardPayment'. FindPaymentsOfCustomer adds no discriminator filter, as EF Core adds none for the root type; the data is assumed to contain only those two values.",
    "FindPaymentsOfCustomer: Payment is abstract and Dapper cannot instantiate it, so I added PaymentRow, an empty concrete subclass of Payment, in PaymentRow.cs. The method returns List<Payment> whose elements are PaymentRow objects with exactly PaymentId, CustomerId, Amount and PaidAt. The subtype columns CardLast4 and Iban and the Discriminator are not read, so rows do not show whether a payment is a card payment or a bank transfer.",
    "FindPaymentsOfCustomer orders by PaidAt only, as the source does. The order of rows with equal PaidAt is undefined in both the source and the translation.",
    "FindCardPayments: EF Core sends minAmount as a decimal(18,2) parameter (its default mapping for Amount, which has no configured precision), and Microsoft.Data.SqlClient rounds the value to 2 decimals. The translation reproduces this with CAST(@minAmount AS decimal(18, 2)). Likewise the threshold in FindPremiumProducts is cast to decimal(18, 4), the configured precision of UnitPrice.",
    "FindCustomersByName: EF Core uses C# null semantics, so a null name matches rows whose Name is NULL. The predicate Name = @name OR (Name IS NULL AND @name IS NULL) reproduces that.",
    "FindCustomerIdsByEmail: EF Core 10 translates EndsWith with a parameter to LIKE with a client-built pattern and ESCAPE backslash. The method builds the same pattern in C#: a null domain gives a NULL pattern and no rows, an empty domain gives '%', otherwise '%' plus the value with backslash, percent, underscore and opening bracket escaped. It returns List<dynamic> with one column CustomerId.",
    "String properties are declared string? and the string parameters name and domain are declared string?. The build has nullable reference types enabled and the nullability of the existing columns is not known from the input; the runtime types are unchanged.",
    "ShopContext.cs and ShopProductConfiguration.cs have no output file, because Dapper has no context or configuration class and the task forbids adding one. Their mapping information (schema, table names, key, column types) is carried by the SQL texts and the entity classes.",
    "All entity classes stay together in Shop.cs as in the input. Each query file keeps its input file name and holds one static class named <MethodName>Query, because a C# class cannot contain a method with its own name.",
    "The schema placeholder is written as [{{schema}}] inside non-interpolated raw string literals, so the replaced schema name is bracket-quoted.",
    "No command timeout or transaction is set in the code; both are left to the caller's environment.",
    "Nothing was compiled or run; the code and the described EF Core behaviour come from my own knowledge of EF Core 10, Dapper 2.1 and Microsoft.Data.SqlClient."
  ]
}
```