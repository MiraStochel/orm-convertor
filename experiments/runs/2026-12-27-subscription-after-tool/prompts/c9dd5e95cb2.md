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

Each query method is named after its query file (`FindNameMarkers.query.cs` becomes `FindNameMarkers`). It takes the open connection (`IDbConnection connection`) first and then one parameter for each free variable of its source query, under the name the source gives it (`HasCancelledOrders` takes `customerId`, a 32-bit integer; `FindProductsBySku` takes `sku`, a string). In the source, `ctx` is the application's `DbContext` with one `DbSet` per entity class, named after its table. A query that returns entities returns rows of the entity class (a query that ends in one entity returns a list of at most that one row); a projection returns `dynamic` rows whose columns carry the names of the members of the source query's projection; a query that ends in a single value returns one row whose one column is named after the variable it is assigned to with an upper-case first letter (`hasCancelled` becomes `HasCancelled`). The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the source query returns over the same data.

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

CREATE TABLE [{{schema}}].[ShopProducts] (
    [ProductId]       INT             NOT NULL,
    [ProductName]     NVARCHAR(100)   NOT NULL,
    [Sku]             VARCHAR(32)     NOT NULL,
    [UnitPrice]       DECIMAL(18,4)   NOT NULL,
    [IsDiscontinued]  BIT             NOT NULL,
    CONSTRAINT [PK_ShopProducts] PRIMARY KEY ([ProductId])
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

CREATE TABLE [{{schema}}].[ShopOrderLines] (
    [CompanyId]    INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [LineNumber]   INT             NOT NULL,
    [ProductId]    INT             NOT NULL,
    [Description]  NVARCHAR(200)   NOT NULL,
    [Quantity]     INT             NOT NULL,
    [UnitPrice]    DECIMAL(18,4)   NOT NULL,
    CONSTRAINT [PK_ShopOrderLines] PRIMARY KEY ([CompanyId], [OrderId], [LineNumber]),
    CONSTRAINT [FK_ShopOrderLines_ShopOrders] FOREIGN KEY ([CompanyId], [OrderId])
        REFERENCES [{{schema}}].[ShopOrders] ([CompanyId], [OrderId]),
    CONSTRAINT [FK_ShopOrderLines_ShopProducts] FOREIGN KEY ([ProductId])
        REFERENCES [{{schema}}].[ShopProducts] ([ProductId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrderLineAllocations] (
    [CompanyId]         INT           NOT NULL,
    [OrderId]           INT           NOT NULL,
    [LineNumber]        INT           NOT NULL,
    [AllocationId]      INT           NOT NULL,
    [AllocatedQuantity] INT           NOT NULL,
    [Notes]             NVARCHAR(400) NULL,
    CONSTRAINT [PK_ShopOrderLineAllocations] PRIMARY KEY ([CompanyId], [OrderId], [LineNumber], [AllocationId]),
    CONSTRAINT [FK_ShopOrderLineAllocations_ShopOrderLines] FOREIGN KEY ([CompanyId], [OrderId], [LineNumber])
        REFERENCES [{{schema}}].[ShopOrderLines] ([CompanyId], [OrderId], [LineNumber])
);
GO

CREATE TABLE [{{schema}}].[ShopDepartments] (
    [DepartmentId]        INT             NOT NULL,
    [ParentDepartmentId]  INT             NULL,
    [Name]                NVARCHAR(100)   NOT NULL,
    CONSTRAINT [PK_ShopDepartments] PRIMARY KEY ([DepartmentId]),
    CONSTRAINT [FK_ShopDepartments_ShopDepartments] FOREIGN KEY ([ParentDepartmentId])
        REFERENCES [{{schema}}].[ShopDepartments] ([DepartmentId])
);
GO
```

## The input

FILE: Shop.cs
```csharp
using System;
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

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
}
```

FILE: FindAllocationCounts.query.cs
```csharp
public void FindAllocationCounts()
{
    var q = (from o in ctx.ShopOrders
             let allocations = ctx.ShopOrderLineAllocations
                 .Count(a => a.CompanyId == o.CompanyId && a.OrderId == o.OrderId)
             select new { o.CompanyId, o.OrderId, Allocations = allocations })
            .ToList();
}
```

FILE: FindDepartmentsNearTop.query.cs
```csharp
public void FindDepartmentsNearTop()
{
    var q = ctx.ShopDepartments
        .Where(d => d.ParentDepartmentId.GetValueOrDefault() <= 1)
        .ToList();
}
```

FILE: FindLastCancelledOrder.query.cs
```csharp
public void FindLastCancelledOrder()
{
    var order = ctx.ShopOrders
        .OrderBy(o => o.IsCancelled)
        .ThenBy(o => o.PlacedAt)
        .LastOrDefault();
}
```

FILE: HasCancelledOrders.query.cs
```csharp
public void HasCancelledOrders()
{
    var hasCancelled = ctx.ShopOrders.Any(o => o.CustomerId == customerId && o.IsCancelled);
}
```

FILE: FindLargeLineCounts.query.cs
```csharp
public void FindLargeLineCounts()
{
    var q = ctx.ShopOrderLines
        .GroupBy(ol => ol.ProductId)
        .Select(g => new { ProductId = g.Key, LargeLines = g.Count(ol => ol.Quantity > 5) })
        .ToList();
}
```

FILE: FindOrderAllocations.query.cs
```csharp
public void FindOrderAllocations()
{
    var q = (from o in ctx.ShopOrders
             join a in ctx.ShopOrderLineAllocations
                 on new { o.CompanyId, o.OrderId } equals new { a.CompanyId, a.OrderId } into allocations
             from a in allocations.DefaultIfEmpty()
             select new { o.CompanyId, o.OrderId, AllocationId = (int?)a.AllocationId, AllocatedQuantity = (int?)a.AllocatedQuantity })
            .ToList();
}
```

FILE: FindNameMarkers.query.cs
```csharp
public void FindNameMarkers()
{
    var q = ctx.ShopProducts
        .Select(p => new { p.ProductId, FirstE = p.ProductName.IndexOf("e") })
        .ToList();
}
```

FILE: FindAfternoonOrders.query.cs
```csharp
public void FindAfternoonOrders()
{
    var q = ctx.ShopOrders
        .Where(o => o.PlacedAt.TimeOfDay > new TimeSpan(12, 0, 0))
        .ToList();
}
```

FILE: FindProductsBySku.query.cs
```csharp
public void FindProductsBySku()
{
    var q = ctx.ShopProducts
        .Where(p => p.Sku == sku)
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

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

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

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; }

}
```

FILE: FindLargeLineCountsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLargeLineCountsQuery
{
public static List<dynamic> FindLargeLineCounts(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT ol.ProductId AS ProductId
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        """).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

FILE: FindNameMarkersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindNameMarkersQuery
{
public static List<dynamic> FindNameMarkers(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT p.ProductId AS ProductId
        FROM {{schema}}.ShopProducts AS p
        """).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId
FROM {{schema}}.ShopProducts AS p
```

FILE: FindProductsBySkuQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsBySkuQuery
{
public static List<ShopProduct> FindProductsBySku(IDbConnection connection, string sku)
{
    return connection.Query<ShopProduct>(
        """
        SELECT *
        FROM {{schema}}.ShopProducts AS p
        WHERE p.Sku = @sku
        """, new { sku }).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopProducts AS p
WHERE p.Sku = @sku
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
  "assumptions": [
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
    "Loss (ShopOrderLine): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.ProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Quantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.CompanyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.OrderId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.LineNumber): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocationId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocatedQuantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.Notes): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocationId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.DepartmentId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.ParentDepartmentId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.DepartmentId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Failure (query FindAllocationCounts, unit FindAllocationCounts.query.cs, artifact CSharpQuery): The clause 'let allocations = ctx.ShopOrderLineAllocations\n                 .Count(a => a.CompanyId == o.CompanyId && a.OrderId == o.OrderId)' introduces a computed range variable, which the query representation has no place for; no artifact was generated.",
    "Failure (query FindDepartmentsNearTop, unit FindDepartmentsNearTop.query.cs, artifact CSharpQuery): The predicate 'd.ParentDepartmentId.GetValueOrDefault() <= 1' uses the method GetValueOrDefault() in 'd.ParentDepartmentId.GetValueOrDefault()', which is outside the vocabulary of expressions the query representation carries, and a query emitted without its filter would return different rows; no artifact was generated.",
    "Failure (query FindLastCancelledOrder, unit FindLastCancelledOrder.query.cs, artifact CSharpQuery): LastOrDefault() selects the last row of the ordering, which the query representation could carry only by reversing every ordering key, and an artifact emitted without it would answer something else; no artifact was generated.",
    "Failure (query HasCancelledOrders, unit HasCancelledOrders.query.cs, artifact CSharpQuery): Any() decides what the query returns and the representation does not carry it, so an artifact emitted without it would answer something else; no artifact was generated.",
    "Loss (query FindLargeLineCounts, unit FindLargeLineCounts.query.cs, artifact CSharpQuery): The projected expression 'g.Count(ol => ol.Quantity > 5)' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Failure (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): GroupJoin() decides what the query returns and the representation does not carry it, so an artifact emitted without it would answer something else; no artifact was generated.",
    "Failure (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): SelectMany() over 't.allocations.DefaultIfEmpty()', which is neither an association path from the row nor a query root, is not a join the query representation carries, and a query emitted without its join would return different rows; no artifact was generated.",
    "Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression 't1.t.o.CompanyId' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression 't1.t.o.OrderId' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression '(int?)t1.a.AllocationId' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression '(int?)t1.a.AllocatedQuantity' is not a column, an aggregate or an expression the query representation carries, and was dropped.",
    "Loss (query FindNameMarkers, unit FindNameMarkers.query.cs, artifact CSharpQuery): The projected expression 'p.ProductName.IndexOf(\"e\")' uses the method IndexOf() in 'p.ProductName.IndexOf(\"e\")', which is outside the vocabulary of expressions the query representation carries, and was dropped.",
    "Failure (query FindAfternoonOrders, unit FindAfternoonOrders.query.cs, artifact CSharpQuery): The predicate 'o.PlacedAt.TimeOfDay > new TimeSpan(12, 0, 0)' uses a construct the condition tree cannot carry, and a query emitted without its filter would return different rows; no artifact was generated."
  ]
}
```
````

## What is known about it

The translation was compiled, given to the framework and its queries were called over test data. Nobody compared the rows they returned with the rows of the source queries.

The translation compiles and the framework accepts its mapping. Every query it holds was called.

Queries the translation does not hold, with what the program says of them:

- `FindAllocationCounts`
  - Failure (query FindAllocationCounts, unit FindAllocationCounts.query.cs, artifact CSharpQuery): The clause 'let allocations = ctx.ShopOrderLineAllocations                  .Count(a => a.CompanyId == o.CompanyId && a.OrderId == o.OrderId)' introduces a computed range variable, which the query representation has no place for; no artifact was generated.
- `FindDepartmentsNearTop`
  - Failure (query FindDepartmentsNearTop, unit FindDepartmentsNearTop.query.cs, artifact CSharpQuery): The predicate 'd.ParentDepartmentId.GetValueOrDefault() <= 1' uses the method GetValueOrDefault() in 'd.ParentDepartmentId.GetValueOrDefault()', which is outside the vocabulary of expressions the query representation carries, and a query emitted without its filter would return different rows; no artifact was generated.
- `FindLastCancelledOrder`
  - Failure (query FindLastCancelledOrder, unit FindLastCancelledOrder.query.cs, artifact CSharpQuery): LastOrDefault() selects the last row of the ordering, which the query representation could carry only by reversing every ordering key, and an artifact emitted without it would answer something else; no artifact was generated.
- `HasCancelledOrders`
  - Failure (query HasCancelledOrders, unit HasCancelledOrders.query.cs, artifact CSharpQuery): Any() decides what the query returns and the representation does not carry it, so an artifact emitted without it would answer something else; no artifact was generated.
- `FindOrderAllocations`
  - Failure (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): GroupJoin() decides what the query returns and the representation does not carry it, so an artifact emitted without it would answer something else; no artifact was generated.
  - Failure (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): SelectMany() over 't.allocations.DefaultIfEmpty()', which is neither an association path from the row nor a query root, is not a join the query representation carries, and a query emitted without its join would return different rows; no artifact was generated.
  - Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression 't1.t.o.CompanyId' is not a column, an aggregate or an expression the query representation carries, and was dropped.
  - Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression 't1.t.o.OrderId' is not a column, an aggregate or an expression the query representation carries, and was dropped.
  - Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression '(int?)t1.a.AllocationId' is not a column, an aggregate or an expression the query representation carries, and was dropped.
  - Loss (query FindOrderAllocations, unit FindOrderAllocations.query.cs, artifact CSharpQuery): The projected expression '(int?)t1.a.AllocatedQuantity' is not a column, an aggregate or an expression the query representation carries, and was dropped.
- `FindAfternoonOrders`
  - Failure (query FindAfternoonOrders, unit FindAfternoonOrders.query.cs, artifact CSharpQuery): The predicate 'o.PlacedAt.TimeOfDay > new TimeSpan(12, 0, 0)' uses a construct the condition tree cannot carry, and a query emitted without its filter would return different rows; no artifact was generated.

Queries the program translated with a reservation, with its records:

- `FindLargeLineCounts`
  - Loss (query FindLargeLineCounts, unit FindLargeLineCounts.query.cs, artifact CSharpQuery): The projected expression 'g.Count(ol => ol.Quantity > 5)' is not a column, an aggregate or an expression the query representation carries, and was dropped.
- `FindNameMarkers`
  - Loss (query FindNameMarkers, unit FindNameMarkers.query.cs, artifact CSharpQuery): The projected expression 'p.ProductName.IndexOf("e")' uses the method IndexOf() in 'p.ProductName.IndexOf("e")', which is outside the vocabulary of expressions the query representation carries, and was dropped.

Queries that ran without an error and that the program has no reservation about: `FindProductsBySku`.

## What to answer

1. Write every query the translation does not hold, and correct every query that fails.
2. For a query with a reservation, decide from the record and from the input whether it returns the same rows as the source query. Correct it where it does not.
3. Leave every other query as it stands, and every class and mapping too, unless a query you write or correct needs the change.
4. Where the input does not hold what a query needs, say so in the report, with the name of the query.

Write the whole translation, in the form the task gives: every file, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the only answer: there will be no check of it and no follow-up message.
