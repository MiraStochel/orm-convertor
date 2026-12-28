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

Each query method is named after its source method and takes the open connection (`IDbConnection connection`) first and then one parameter for each parameter of its source method, under the same name (`FindRecentOrders` takes `since`, a `DateTime`; `FindShipmentsOfOrder` takes `companyId` and `orderId`, 32-bit integers). In the source, `ctx` is the application's `DbContext`, with one `DbSet` per entity class named after its table. A query that returns entities returns rows of the entity class. The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the source method returns over the same data.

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
    [CustomerId]   INT             IDENTITY(1,1) NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [Notes]        NVARCHAR(400)   NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[ShopOrders] (
    [CompanyId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [CustomerId]   INT             NOT NULL,
    [PlacedAt]     DATETIME2(3)    NOT NULL,
    [IsCancelled]  BIT             NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([CompanyId], [OrderId]),
    CONSTRAINT [FK_ShopOrders_ShopCustomers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[ShopShipments] (
    [ShipmentId]   INT             NOT NULL,
    [CompanyId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [Status]       TINYINT         NOT NULL,
    [ShippedAt]    DATETIME2(3)    NULL,
    CONSTRAINT [PK_ShopShipments] PRIMARY KEY ([ShipmentId]),
    CONSTRAINT [FK_ShopShipments_ShopOrders] FOREIGN KEY ([CompanyId], [OrderId])
        REFERENCES [{{schema}}].[ShopOrders] ([CompanyId], [OrderId])
);
GO
```

## The input

FILE: Shop.cs
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    public int ShipmentId { get; set; }
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public ShipmentStatus Status { get; set; }
    public DateTime? ShippedAt { get; set; }
}
```

FILE: FindShipmentsOfOrder.query.cs
```csharp
public List<ShopShipment> FindShipmentsOfOrder(int companyId, int orderId)
{
    return ctx.ShopShipments
        .Where(s => s.CompanyId == companyId && s.OrderId == orderId)
        .ToList();
}
```

FILE: FindDeliveredShipments.query.cs
```csharp
public List<ShopShipment> FindDeliveredShipments()
{
    return ctx.ShopShipments
        .Where(s => s.Status == ShipmentStatus.Delivered)
        .ToList();
}
```

FILE: FindUnshippedShipments.query.cs
```csharp
public List<ShopShipment> FindUnshippedShipments()
{
    return ctx.ShopShipments
        .Where(s => s.Status < ShipmentStatus.Shipped)
        .ToList();
}
```

FILE: FindAllOrdersOfCustomer.query.cs
```csharp
public List<ShopOrder> FindAllOrdersOfCustomer(int customerId)
{
    return ctx.ShopOrders
        .IgnoreQueryFilters()
        .Where(o => o.CustomerId == customerId)
        .ToList();
}
```

FILE: FindRecentOrders.query.cs
```csharp
public List<ShopOrder> FindRecentOrders(DateTime since)
{
    return ctx.ShopOrders
        .Where(o => o.PlacedAt >= since)
        .ToList();
}
```

FILE: FindFirstOpenOrders.query.cs
```csharp
public List<ShopOrder> FindFirstOpenOrders(IQueryable<ShopOrder> orders, int count)
{
    return orders
        .Where(o => !o.IsCancelled)
        .OrderBy(o => o.PlacedAt)
        .Take(count)
        .ToList();
}
```

FILE: FindCustomersWithNotes.query.cs
```csharp
public List<ShopCustomer> FindCustomersWithNotes()
{
    return ctx.ShopCustomers
        .Where(c => c.Notes != null)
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
FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

    public string? Notes { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

}
```

FILE: ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopShipment
{
    public int ShipmentId { get; set; }

    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public byte Status { get; set; }

    public DateTime? ShippedAt { get; set; }

}
```

FILE: FindShipmentsOfOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindShipmentsOfOrderQuery
{
public static List<ShopShipment> FindShipmentsOfOrder(IDbConnection connection, int companyId, int orderId)
{
    return connection.Query<ShopShipment>(
        """
        SELECT *
        FROM {{schema}}.ShopShipments AS s
        WHERE s.CompanyId = @companyId AND s.OrderId = @orderId
        """, new { companyId, orderId }).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopShipments AS s
WHERE s.CompanyId = @companyId AND s.OrderId = @orderId
```

FILE: FindDeliveredShipmentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDeliveredShipmentsQuery
{
public static List<ShopShipment> FindDeliveredShipments(IDbConnection connection, byte ShipmentStatus_Delivered)
{
    return connection.Query<ShopShipment>(
        """
        SELECT *
        FROM {{schema}}.ShopShipments AS s
        WHERE s.Status = @ShipmentStatus_Delivered
        """, new { ShipmentStatus_Delivered }).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopShipments AS s
WHERE s.Status = @ShipmentStatus_Delivered
```

FILE: FindUnshippedShipmentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindUnshippedShipmentsQuery
{
public static List<ShopShipment> FindUnshippedShipments(IDbConnection connection, byte ShipmentStatus_Shipped)
{
    return connection.Query<ShopShipment>(
        """
        SELECT *
        FROM {{schema}}.ShopShipments AS s
        WHERE s.Status < @ShipmentStatus_Shipped
        """, new { ShipmentStatus_Shipped }).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopShipments AS s
WHERE s.Status < @ShipmentStatus_Shipped
```

FILE: FindAllOrdersOfCustomerQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindAllOrdersOfCustomerQuery
{
public static List<ShopOrder> FindAllOrdersOfCustomer(IDbConnection connection, int customerId)
{
    return connection.Query<ShopOrder>(
        """
        SELECT *
        FROM {{schema}}.ShopOrders AS s
        WHERE s.CustomerId = @customerId
        """, new { customerId }).ToList();
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopOrders AS s
WHERE s.CustomerId = @customerId
```

FILE: FindCustomersWithNotesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCustomersWithNotesQuery
{
public static List<ShopCustomer> FindCustomersWithNotes(IDbConnection connection)
{
    return connection.Query<ShopCustomer>(
        """
        SELECT *
        FROM {{schema}}.ShopCustomers AS c
        WHERE c.Notes IS NOT NULL
        """).ToList();
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopCustomers AS c
WHERE c.Notes IS NOT NULL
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
    "Loss (ShopShipment.Status): The property is typed by 'ShipmentStatus', which no unit of the conversion declares, over a column of a whole number or a text - the way an enumeration declared elsewhere is stored; the intermediate representation carries neither such a type nor its conversion, so the output types the property by the stored value - Byte, the number of the value, the column being TinyInt - and a query compares it with that value (decision 231). The type and its conversion are the consumer's to declare in the target's own terms.",
    "Loss (ShopCustomer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Notes): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.ShipmentId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.Status): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.ShippedAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopShipment.ShipmentId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (query FindAllOrdersOfCustomer, unit FindAllOrdersOfCustomer.query.cs, artifact CSharpQuery): The query calls IgnoreQueryFilters(), which the query representation does not carry; the call was left out.",
    "Failure (query FindRecentOrders, unit FindRecentOrders.query.cs, artifact CSharpQuery): The query reads the entity 'ShopOrder', whose rows the source filters by a global query filter, which IgnoreQueryFilters() in a query over it reveals, which the query representation does not carry; a query emitted without it would return rows the source leaves out; no artifact was generated.",
    "Failure (query FindFirstOpenOrders, unit FindFirstOpenOrders.query.cs, artifact CSharpQuery): The chain starts at 'orders', a parameter the unit declares as IQueryable<ShopOrder>: the query that reaches the provider begins with what the caller passes, which the text does not state; no artifact was generated."
  ]
}
```
````

## What is known about it

The translation was compiled, given to the framework and its queries were called over test data. Nobody compared the rows they returned with the rows of the source queries.

The translation compiles and the framework accepts its mapping. Every query it holds was called.

Queries the translation does not hold, with what the program says of them:

- `FindRecentOrders`
  - Failure (query FindRecentOrders, unit FindRecentOrders.query.cs, artifact CSharpQuery): The query reads the entity 'ShopOrder', whose rows the source filters by a global query filter, which IgnoreQueryFilters() in a query over it reveals, which the query representation does not carry; a query emitted without it would return rows the source leaves out; no artifact was generated.
- `FindFirstOpenOrders`
  - Failure (query FindFirstOpenOrders, unit FindFirstOpenOrders.query.cs, artifact CSharpQuery): The chain starts at 'orders', a parameter the unit declares as IQueryable<ShopOrder>: the query that reaches the provider begins with what the caller passes, which the text does not state; no artifact was generated.

Queries that fail when they are called, with the error and what the program says of them:

- `FindDeliveredShipments`: binding the arguments: ArgumentException: the method takes the parameter ShipmentStatus_Delivered (Byte) and the item gives no argument for it; it gives
- `FindUnshippedShipments`: binding the arguments: ArgumentException: the method takes the parameter ShipmentStatus_Shipped (Byte) and the item gives no argument for it; it gives

Queries the program translated with a reservation, with its records:

- `FindAllOrdersOfCustomer`
  - Loss (query FindAllOrdersOfCustomer, unit FindAllOrdersOfCustomer.query.cs, artifact CSharpQuery): The query calls IgnoreQueryFilters(), which the query representation does not carry; the call was left out.

Queries that ran without an error and that the program has no reservation about: `FindShipmentsOfOrder`, `FindCustomersWithNotes`.

## What to answer

1. Write every query the translation does not hold, and correct every query that fails.
2. For a query with a reservation, decide from the record and from the input whether it returns the same rows as the source query. Correct it where it does not.
3. Leave every other query as it stands, and every class and mapping too, unless a query you write or correct needs the change.
4. Where the input does not hold what a query needs, say so in the report, with the name of the query.

Write the whole translation, in the form the task gives: every file, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the only answer: there will be no check of it and no follow-up message.
