Below are a translation task, the translation a rule-based program made for it and what is known about that translation. Complete it: keep what the program translated and write what it did not.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for your answer as well.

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

Each query method is named after its query file (`FindOrderBuyers.query.cs` becomes `FindOrderBuyers`). It takes the open connection (`IDbConnection connection`) first and then one parameter for each free variable of its source query, under the name the source gives it (`FindOrdersPaidBy` takes `name`, a string; `FindOrdersShippedTo` takes `city`, a string). In the source, `ctx` is an instance of `ShopContext`. Every query returns a projection: `dynamic` rows, or objects of a class, whose columns or members carry the names of the members of the source query's projection. The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the source query returns over the same data.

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
CREATE TABLE [{{schema}}].[Customers] (
    [CustomerId]  INT            NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    [City]        NVARCHAR(50)   NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[Orders] (
    [OrderId]          INT            NOT NULL,
    [Total]            DECIMAL(10,2)  NOT NULL,
    [BuyerCustomerId]  INT            NULL,
    [PayerCustomerId]  INT            NOT NULL,
    [ShipTo_Street]    NVARCHAR(100)  NULL,
    [ShipTo_City]      NVARCHAR(50)   NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Orders_Customers_BuyerCustomerId] FOREIGN KEY ([BuyerCustomerId]) REFERENCES [{{schema}}].[Customers] ([CustomerId]),
    CONSTRAINT [FK_Orders_Customers_PayerCustomerId] FOREIGN KEY ([PayerCustomerId]) REFERENCES [{{schema}}].[Customers] ([CustomerId])
);
GO
```

## The input

FILE: Shop.cs
```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(50)]
    public string? City { get; set; }

    public string Label => Name + " (" + City + ")";
}

[Owned]
public class Address
{
    [MaxLength(100)]
    public string? Street { get; set; }

    [MaxLength(50)]
    public string? City { get; set; }
}

public class Order
{
    public int OrderId { get; set; }

    [Precision(10, 2)]
    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

    public Address ShipTo { get; set; } = null!;
}
```

FILE: ShopContext.cs
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class ShopContext : DbContext
{
    public ShopContext(DbContextOptions<ShopContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; } = null!;

    public DbSet<Order> Orders { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("{{schema}}");
    }
}
```

FILE: FindOrderBuyers.query.cs
```csharp
public void FindOrderBuyers()
{
    var q = ctx.Orders
        .Select(o => new { o.OrderId, BuyerName = o.Buyer!.Name })
        .ToList();
}
```

FILE: FindOrdersPaidBy.query.cs
```csharp
public void FindOrdersPaidBy()
{
    var q = ctx.Orders
        .Where(o => o.Payer.Name == name)
        .Select(o => new { o.OrderId, o.Total })
        .ToList();
}
```

FILE: FindOrdersShippedTo.query.cs
```csharp
public void FindOrdersShippedTo()
{
    var q = ctx.Orders
        .Where(o => o.ShipTo.City == city)
        .Select(o => new { o.OrderId, o.ShipTo.Street })
        .ToList();
}
```

FILE: FindCustomerLabels.query.cs
```csharp
public void FindCustomerLabels()
{
    var q = ctx.Customers
        .Select(c => new { c.CustomerId, c.Label })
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

## The translation of the program

The assumptions in its report are the records the program wrote while it translated: `Failure` is something it did not generate, `Loss` something of the input it left out, `Incompleteness` a fact it did not have, `Fallback` a query it wrote in SQL instead of the query language of the target, `Convention`, `Supplied` and `Conflict` where a value came from.

````markdown
FILE: Customer.cs | CSharpEntity
```csharp
namespace Shop;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? City { get; set; }

}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public int OrderId { get; set; }

    public decimal Total { get; set; }

    public Customer? Buyer { get; set; }

    public Customer Payer { get; set; } = null!;

}
```

FILE: FindOrderBuyersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderBuyersQuery
{
public static List<dynamic> FindOrderBuyers(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT o.OrderId AS OrderId
        FROM {{schema}}.Orders AS o
        """).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT o.OrderId AS OrderId
FROM {{schema}}.Orders AS o
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (unit ShopContext.cs, artifact CSharp): The class 'ShopContext' is the EF Core context, not an entity; its DbSet properties and OnModelCreating are read as configuration (decision 132), and the class itself is not carried into the output.",
    "Loss (Address): [Owned] makes Address a value type of the entities holding it, not an entity; the intermediate representation carries only flat classes (excluded area 2), so the class is not translated and the properties typed by it leave with it (decision 177).",
    "Loss (Order.ShipTo): The type 'Address' of the property is a value type of the source, which the intermediate representation does not carry (excluded area 2); the property is left out of the entity (decision 177).",
    "Loss (Customer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Name): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.City): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.City): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Customer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Total): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Total): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Buyer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.Payer): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Order.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (query FindOrderBuyers, unit FindOrderBuyers.query.cs, artifact CSharpQuery): The projected expression 'o.Buyer.Name' uses 'o.Buyer' in the path 'o.Buyer.Name', whose relation to 'Customer' states no foreign key columns and the database catalog supplied none, so the implicit join could not be derived, and was dropped.",
    "Incompleteness (Order.Buyer, query FindOrderBuyers, unit FindOrderBuyers.query.cs): The catalog holds 2 foreign keys from '{{schema}}.Orders' to '{{schema}}.Customers' (FK_Orders_Customers_BuyerCustomerId, FK_Orders_Customers_PayerCustomerId) and nothing in the source says which of them the relation 'Buyer' of 'Order' towards 'Customer' goes over, so none was supplied (decision 262).",
    "Failure (query FindOrdersPaidBy, unit FindOrdersPaidBy.query.cs, artifact CSharpQuery): The predicate 'o.Payer.Name == name' uses 'o.Payer' in the path 'o.Payer.Name', whose relation to 'Customer' states no foreign key columns and the database catalog supplied none, so the implicit join could not be derived, and a query emitted without its filter would return different rows; no artifact was generated.",
    "Incompleteness (Order.Payer, query FindOrdersPaidBy, unit FindOrdersPaidBy.query.cs): The catalog holds 2 foreign keys from '{{schema}}.Orders' to '{{schema}}.Customers' (FK_Orders_Customers_BuyerCustomerId, FK_Orders_Customers_PayerCustomerId) and nothing in the source says which of them the relation 'Payer' of 'Order' towards 'Customer' goes over, so none was supplied (decision 262).",
    "Failure (query FindOrdersShippedTo, unit FindOrdersShippedTo.query.cs, artifact CSharpQuery): The predicate 'o.ShipTo.City == city' uses a construct the condition tree cannot carry, and a query emitted without its filter would return different rows; no artifact was generated.",
    "Loss (query FindOrdersShippedTo, unit FindOrdersShippedTo.query.cs, artifact CSharpQuery): The projected expression 'o.ShipTo.Street' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Failure (Customer.Label, query FindCustomerLabels, unit FindCustomerLabels.query.cs, artifact CSharpQuery): The query names 'Customer.Label', a member the entity does not carry in the model: it is mapped by code of the class: it is a computed property without a setter, which no framework maps to a column. The entity has no column of that name, and a query emitted over it would name a column no table has; no artifact was generated."
  ]
}
```
````

## What is known about it

The translation was compiled, given to the framework and its queries were called over test data. Nobody compared the rows they returned with the rows of the source queries.

The translation compiles and the framework accepts its mapping. Every query it holds was called.

Queries the translation does not hold, with what the program says of them:

- `FindOrdersPaidBy`
  - Failure (query FindOrdersPaidBy, unit FindOrdersPaidBy.query.cs, artifact CSharpQuery): The predicate 'o.Payer.Name == name' uses 'o.Payer' in the path 'o.Payer.Name', whose relation to 'Customer' states no foreign key columns and the database catalog supplied none, so the implicit join could not be derived, and a query emitted without its filter would return different rows; no artifact was generated.
  - Incompleteness (Order.Payer, query FindOrdersPaidBy, unit FindOrdersPaidBy.query.cs): The catalog holds 2 foreign keys from '{{schema}}.Orders' to '{{schema}}.Customers' (FK_Orders_Customers_BuyerCustomerId, FK_Orders_Customers_PayerCustomerId) and nothing in the source says which of them the relation 'Payer' of 'Order' towards 'Customer' goes over, so none was supplied (decision 262).
- `FindOrdersShippedTo`
  - Failure (query FindOrdersShippedTo, unit FindOrdersShippedTo.query.cs, artifact CSharpQuery): The predicate 'o.ShipTo.City == city' uses a construct the condition tree cannot carry, and a query emitted without its filter would return different rows; no artifact was generated.
  - Loss (query FindOrdersShippedTo, unit FindOrdersShippedTo.query.cs, artifact CSharpQuery): The projected expression 'o.ShipTo.Street' is not a column, an aggregate or an expression the query representation carries, and was dropped.
- `FindCustomerLabels`
  - Failure (Customer.Label, query FindCustomerLabels, unit FindCustomerLabels.query.cs, artifact CSharpQuery): The query names 'Customer.Label', a member the entity does not carry in the model: it is mapped by code of the class: it is a computed property without a setter, which no framework maps to a column. The entity has no column of that name, and a query emitted over it would name a column no table has; no artifact was generated.

Queries the program translated with a reservation, with its records:

- `FindOrderBuyers`
  - Loss (query FindOrderBuyers, unit FindOrderBuyers.query.cs, artifact CSharpQuery): The projected expression 'o.Buyer.Name' uses 'o.Buyer' in the path 'o.Buyer.Name', whose relation to 'Customer' states no foreign key columns and the database catalog supplied none, so the implicit join could not be derived, and was dropped.
  - Incompleteness (Order.Buyer, query FindOrderBuyers, unit FindOrderBuyers.query.cs): The catalog holds 2 foreign keys from '{{schema}}.Orders' to '{{schema}}.Customers' (FK_Orders_Customers_BuyerCustomerId, FK_Orders_Customers_PayerCustomerId) and nothing in the source says which of them the relation 'Buyer' of 'Order' towards 'Customer' goes over, so none was supplied (decision 262).

## What to answer

1. Write every query the translation does not hold, and correct every query that fails.
2. For a query with a reservation, decide from the record and from the input whether it returns the same rows as the source query. Correct it where it does not.
3. Leave every other query as it stands, and every class and mapping too, unless a query you write or correct needs the change.
4. Where the input does not hold what a query needs, say so in the report, with the name of the query.

Write the whole translation, in the form the task gives: every file, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the only answer: there will be no check of it and no follow-up message.
