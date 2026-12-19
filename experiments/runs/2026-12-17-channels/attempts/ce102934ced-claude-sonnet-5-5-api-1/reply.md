FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string? Name { get; set; }
    public string Email { get; set; } = string.Empty;
}

[Table("Payments", Schema = "{{schema}}")]
public class Payment
{
    public int PaymentId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidAt { get; set; }
}

[Table("Payments", Schema = "{{schema}}")]
public class CardPayment : Payment
{
    public string? CardLast4 { get; set; }
}

[Table("Payments", Schema = "{{schema}}")]
public class BankTransfer : Payment
{
    public string? Iban { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCardPayments
{
    public static List<CardPayment> Run(IDbConnection connection, decimal minAmount)
    {
        const string sql =
            "SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [CardLast4] " +
            "FROM [{{schema}}].[Payments] " +
            "WHERE [Discriminator] = N'CardPayment' AND [Amount] >= @minAmount";
        return connection.Query<CardPayment>(sql, new { minAmount }).ToList();
    }
}
```

FILE: FindCustomersByName.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersByName
{
    public static List<ShopCustomer> Run(IDbConnection connection, string name)
    {
        const string sql =
            "SELECT [CustomerId], [Name], [Email] " +
            "FROM [{{schema}}].[ShopCustomers] " +
            "WHERE [Name] = @name OR (@name IS NULL AND [Name] IS NULL)";
        return connection.Query<ShopCustomer>(sql, new { name }).ToList();
    }
}
```

FILE: FindProductPage.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductPage
{
    public static List<ShopProduct> Run(IDbConnection connection, int page, int size)
    {
        if (size <= 0)
        {
            return new List<ShopProduct>();
        }

        long skip = ((long)page - 1) * size;
        if (skip < 0)
        {
            skip = 0;
        }

        const string sql =
            "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] " +
            "FROM [{{schema}}].[ShopProducts] " +
            "ORDER BY [ProductName], [ProductId] " +
            "OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY";
        return connection.Query<ShopProduct>(sql, new { skip, size }).ToList();
    }
}
```

FILE: FindPremiumProducts.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPremiumProducts
{
    // PricingPolicy.PremiumThreshold is not part of the input; its value is assumed.
    private const decimal PremiumThreshold = 100m;

    public static List<ShopProduct> Run(IDbConnection connection)
    {
        const string sql =
            "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] " +
            "FROM [{{schema}}].[ShopProducts] " +
            "WHERE [IsDiscontinued] = 0 AND [UnitPrice] >= @threshold";
        return connection.Query<ShopProduct>(sql, new { threshold = PremiumThreshold }).ToList();
    }
}
```

FILE: FindPaymentsOfCustomer.query.cs | CSharpQuery
```csharp
using System;
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaymentsOfCustomer
{
    public class PaymentRow
    {
        public int PaymentId { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public string? Discriminator { get; set; }
        public string? CardLast4 { get; set; }
        public string? Iban { get; set; }
    }

    public static List<Payment> Run(IDbConnection connection, int customerId)
    {
        const string sql =
            "SELECT [PaymentId], [CustomerId], [Amount], [PaidAt], [Discriminator], [CardLast4], [Iban] " +
            "FROM [{{schema}}].[Payments] " +
            "WHERE [CustomerId] = @customerId " +
            "ORDER BY [PaidAt], [PaymentId]";

        var rows = connection.Query<PaymentRow>(sql, new { customerId }).ToList();
        var result = new List<Payment>(rows.Count);
        foreach (var r in rows)
        {
            Payment p;
            if (r.Discriminator == "CardPayment")
            {
                p = new CardPayment { CardLast4 = r.CardLast4 };
            }
            else if (r.Discriminator == "BankTransfer")
            {
                p = new BankTransfer { Iban = r.Iban };
            }
            else
            {
                p = new Payment();
            }

            p.PaymentId = r.PaymentId;
            p.CustomerId = r.CustomerId;
            p.Amount = r.Amount;
            p.PaidAt = r.PaidAt;
            result.Add(p);
        }
        return result;
    }
}
```

FILE: FindCustomerIdsByEmail.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomerIdsByEmail
{
    public static List<dynamic> Run(IDbConnection connection, string domain)
    {
        string? pattern = domain == null
            ? null
            : domain.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");

        const string sql =
            "SELECT [CustomerId] " +
            "FROM [{{schema}}].[ShopCustomers] " +
            "WHERE [Email] LIKE N'%' + @pattern";
        return connection.Query(sql, new { pattern }).ToList();
    }
}
```

FILE: FindDiscontinuedProducts.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindDiscontinuedProducts
{
    public static List<ShopProduct> Run(IDbConnection connection)
    {
        const string sql =
            "SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued] " +
            "FROM [{{schema}}].[ShopProducts] " +
            "WHERE [IsDiscontinued] = 1";
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not known to me with certainty",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ASSUMPTION - the method name: the task asks for 'one public static method MethodName', but I named every method Run inside a static class named after the query (FindCardPayments.Run, etc.). Keeping the source method name inside a class with the same name is not allowed in C# (a member cannot have the name of its enclosing type), so I chose Run. If the caller needs the source method name as the method name, this has to be adjusted.",
    "ASSUMPTION - PricingPolicy.PremiumThreshold is not part of the input. I assumed the value 100m in FindPremiumProducts. This is a guess and may differ from the real constant.",
    "ASSUMPTION - the Page(page, size) extension (Shop.Infrastructure) is not shown. I assumed the usual 1-based implementation Skip((page - 1) * size).Take(size). A negative offset is clamped to 0 and size <= 0 returns an empty list. If Page is 0-based, the offset must be page * size.",
    "The EF model has no explicit inheritance configuration, so I assumed the TPH default: one table Payments, column Discriminator holding the class names 'CardPayment' and 'BankTransfer'. FindCardPayments filters on Discriminator = 'CardPayment'.",
    "Payment was changed from abstract to concrete so that Dapper-side code can use it as a row class. FindPaymentsOfCustomer reads the discriminator and builds CardPayment or BankTransfer instances, returned as List<Payment>, so CardLast4 and Iban are carried too. An unknown discriminator gives a plain Payment.",
    "FindPaymentsOfCustomer orders by PaidAt, then PaymentId as a tie-breaker. The EF query had no tie-breaker, so the order of rows with equal PaidAt is undefined there.",
    "ShopCustomer has no DisplayName property in the input, so the column is not mapped or selected, as EF does not read it. Columns are selected explicitly in every query.",
    "Nullable reference types: Name, CardLast4 and Iban are string? because their columns are nullable; the other strings default to string.Empty.",
    "FindCustomersByName keeps the EF null semantics: a null name matches rows whose Name IS NULL.",
    "FindCustomerIdsByEmail returns List<dynamic> with one column CustomerId per matching customer. EndsWith is translated to LIKE '%' + pattern, with the LIKE wildcards %, _ and [ escaped in C# so the match is a literal suffix match under the database collation. An empty domain matches all rows and a null domain matches none.",
    "ShopContext.cs and ShopProductConfiguration.cs have no Dapper counterpart (no repository, configuration or context is allowed in the answer). Their mapping is carried by [Table(..., Schema = \"{{schema}}\")] attributes on the entity classes and by the schema-qualified SQL texts. The max length, IsUnicode(false), precision and ValueGeneratedNever settings need no Dapper equivalent since the tables already exist.",
    "Because the input has no using for the query methods other than Shop.Infrastructure (the Page extension), no such using is needed in the translation.",
    "No tool, search, file access or other context was used or supplied."
  ]
}
```