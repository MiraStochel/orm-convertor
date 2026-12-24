Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

````markdown
You are given the data-access code of an application written for Entity Framework Core 10.0.10. Translate it into Dapper 2.1.79, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless Dapper requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: plain public classes with public properties that have a getter and a setter, named and typed after the columns they read, in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one).
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using Dapper;`, `using System.Data;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static List<TRow> MethodName(IDbConnection connection, …)`, which runs the SQL text with Dapper (`connection.Query<TRow>(sql, new { … })`) and returns the list - of the entity class, or `List<dynamic>` where the query returns a projection. The caller compiles the file as it is, together with the entity files, in a project that references Dapper and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the package `Dapper` of the version named above with its dependencies, and no other package - no database driver: the method works with the connection it is given. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity` and `CSharpQuery`.
- Nothing else: no repository class, no configuration, no connection string.

## How the query is called

Each query method is named after its source method and takes the open connection (`IDbConnection connection`) first and then one parameter for each parameter of its source method, under the same name (`FindCardPayments` takes `minAmount`, a decimal; `FindCustomersByName` takes `name`, a string; `FindProductPage` takes `page` and `size`, 32-bit integers; `FindPaymentsOfCustomer` takes `customerId`, a 32-bit integer; `FindCustomerIdsByEmail` takes `domain`, a string). In the source, `ctx` is the application's `ShopContext`. A query that returns entities returns rows of the entity class (for `FindPaymentsOfCustomer` a row class that carries the members of `Payment`); `FindCustomerIdsByEmail` returns one row per customer with one column `CustomerId`. The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the source method returns over the same data; `FindProductPage` and `FindPaymentsOfCustomer` are compared in order.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The connection is an open `Microsoft.Data.SqlClient.SqlConnection`.
- Dapper runs with its default settings: the caller registers no type handler and no type map and changes nothing in `SqlMapper.Settings`; `DefaultTypeMap.MatchNamesWithUnderscores` is `false`.

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]   INT             NOT NULL,
    [Name]         NVARCHAR(100)   NULL,
    [DisplayName]  NVARCHAR(100)   NOT NULL,
    [Email]        NVARCHAR(200)   NOT NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[Payments] (
    [PaymentId]      INT             NOT NULL,
    [CustomerId]     INT             NOT NULL,
    [Amount]         DECIMAL(18,2)   NOT NULL,
    [PaidAt]         DATETIME2(3)    NOT NULL,
    [Discriminator]  NVARCHAR(32)    NOT NULL,
    [CardLast4]      CHAR(4)         NULL,
    [Iban]           VARCHAR(34)     NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
    CONSTRAINT [FK_Payments_ShopCustomers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[ShopProducts] (
    [ProductId]       INT             NOT NULL,
    [ProductName]     NVARCHAR(100)   NOT NULL,
    [Sku]             VARCHAR(32)     NOT NULL,
    [UnitPrice]       DECIMAL(18,4)   NOT NULL,
    [IsDiscontinued]  BIT             NOT NULL,
    CONSTRAINT [PK_ShopProducts] PRIMARY KEY ([ProductId])
);
GO
```

## The input

FILE: Shop.cs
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
```

FILE: ShopContext.cs
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class ShopContext : DbContext
{
    public ShopContext(DbContextOptions<ShopContext> options) : base(options) { }

    public DbSet<ShopCustomer> ShopCustomers => Set<ShopCustomer>();
    public DbSet<ShopProduct> ShopProducts => Set<ShopProduct>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<CardPayment> CardPayments => Set<CardPayment>();
    public DbSet<BankTransfer> BankTransfers => Set<BankTransfer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("{{schema}}");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopContext).Assembly);
    }
}
```

FILE: ShopProductConfiguration.cs
```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Shop;

public class ShopProductConfiguration : IEntityTypeConfiguration<ShopProduct>
{
    public void Configure(EntityTypeBuilder<ShopProduct> builder)
    {
        builder.HasKey(p => p.ProductId);
        builder.Property(p => p.ProductId).ValueGeneratedNever();
        builder.Property(p => p.ProductName).HasMaxLength(100);
        builder.Property(p => p.Sku).HasMaxLength(32).IsUnicode(false);
        builder.Property(p => p.UnitPrice).HasPrecision(18, 4);
    }
}
```

FILE: FindCardPayments.query.cs
```csharp
public List<CardPayment> FindCardPayments(decimal minAmount)
{
    return ctx.CardPayments
        .Where(p => p.Amount >= minAmount)
        .ToList();
}
```

FILE: FindCustomersByName.query.cs
```csharp
public List<ShopCustomer> FindCustomersByName(string name)
{
    return ctx.ShopCustomers
        .Where(c => c.Name == name)
        .ToList();
}
```

FILE: FindProductPage.query.cs
```csharp
using Shop.Infrastructure;

public List<ShopProduct> FindProductPage(int page, int size)
{
    return ctx.ShopProducts
        .OrderBy(p => p.ProductName)
        .ThenBy(p => p.ProductId)
        .Page(page, size)
        .ToList();
}
```

FILE: FindPremiumProducts.query.cs
```csharp
public List<ShopProduct> FindPremiumProducts()
{
    return ctx.ShopProducts
        .Where(p => !p.IsDiscontinued && p.UnitPrice >= PricingPolicy.PremiumThreshold)
        .ToList();
}
```

FILE: FindPaymentsOfCustomer.query.cs
```csharp
public List<Payment> FindPaymentsOfCustomer(int customerId)
{
    return ctx.Payments
        .Where(p => p.CustomerId == customerId)
        .OrderBy(p => p.PaidAt)
        .ToList();
}
```

FILE: FindCustomerIdsByEmail.query.cs
```csharp
public List<int> FindCustomerIdsByEmail(string domain)
{
    return ctx.ShopCustomers
        .Where(c => c.Email.EndsWith(domain))
        .Select(c => c.CustomerId)
        .ToList();
}
```

FILE: FindDiscontinuedProducts.query.cs
```csharp
public List<ShopProduct> FindDiscontinuedProducts()
{
    return ctx.ShopProducts
        .Where(p => p.IsDiscontinued)
        .ToList();
}
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `CSharpEntity` and `CSharpQuery`. Nothing outside these blocks is read as code.

After the last file write the line

REPORT:

and directly below it one fenced `json` block in this form:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. List the assumptions you made.
````

## The answer that was given

````markdown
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
````

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

The check gave the verdict `ran` and reached level 3 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework: none.

Queries:
- `FindCardPayments`: differs. It returned other rows than the source query returns over the same data.
- `FindCustomersByName_1`: differs. It returned other rows than the source query returns over the same data.
- `FindCustomersByName_2`: differs. It returned other rows than the source query returns over the same data.
- `FindProductPage`: differs. It returned other rows than the source query returns over the same data.
- `FindPremiumProducts`: differs. It returned other rows than the source query returns over the same data.
- `FindPaymentsOfCustomer`: failed. InvalidOperationException: Unable to materialize a Payment: no payment type matches the discriminator value 'M31'.
- `FindCustomerIdsByEmail`: agrees. It returned the same rows as the source query.
- `FindDiscontinuedProducts`: agrees. It returned the same rows as the source query.

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
