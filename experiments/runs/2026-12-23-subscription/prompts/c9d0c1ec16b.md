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

Each query method takes the open connection (`IDbConnection connection`) first and then one parameter for each parameter of its source query, under the name the source gives it (`FindProductsMatching` takes `text`, a string). In the source, `ctx` is the application's `DbContext` with one `DbSet` per entity class, named after its table. Both queries return rows of the entity class. The caller compiles the translation, runs every query, one of them more than once with different arguments, and compares its rows, value by value, with the rows the source query returns over the same data.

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

## Examples

A worked example of the same translation, over other tables and other classes: the tables, the source files and the whole answer, in the form given at the end of this message. It shows the form of an answer and is no part of the input: translate none of it.

The tables of the example:

```sql
CREATE TABLE [{{schema}}].[Shippers] (
    [ShipperId]  INT             IDENTITY(1,1) NOT NULL,
    [FullName]   NVARCHAR(100)   NOT NULL,
    [Remarks]    NVARCHAR(400)   NULL,
    CONSTRAINT [PK_Shippers] PRIMARY KEY ([ShipperId])
);
GO
CREATE TABLE [{{schema}}].[Cargoes] (
    [CargoId]      INT             NOT NULL,
    [CargoName]    NVARCHAR(100)   NOT NULL,
    [TariffCode]   VARCHAR(32)     NOT NULL,
    [Rate]         DECIMAL(18,4)   NOT NULL,
    [IsHazardous]  BIT             NOT NULL,
    CONSTRAINT [PK_Cargoes] PRIMARY KEY ([CargoId])
);
GO
CREATE TABLE [{{schema}}].[Voyages] (
    [PortId]      INT            NOT NULL,
    [VoyageId]    INT            NOT NULL,
    [ShipperId]   INT            NOT NULL,
    [DepartedAt]  DATETIME2(3)   NOT NULL,
    [IsAborted]   BIT            NOT NULL,
    CONSTRAINT [PK_Voyages] PRIMARY KEY ([PortId], [VoyageId]),
    CONSTRAINT [FK_Voyages_Shippers] FOREIGN KEY ([ShipperId])
        REFERENCES [{{schema}}].[Shippers] ([ShipperId])
);
GO
CREATE TABLE [{{schema}}].[Containers] (
    [PortId]      INT             NOT NULL,
    [VoyageId]    INT             NOT NULL,
    [SlotNumber]  INT             NOT NULL,
    [CargoId]     INT             NOT NULL,
    [Contents]    NVARCHAR(200)   NOT NULL,
    [Pieces]      INT             NOT NULL,
    [Weight]      DECIMAL(18,4)   NOT NULL,
    CONSTRAINT [PK_Containers] PRIMARY KEY ([PortId], [VoyageId], [SlotNumber]),
    CONSTRAINT [FK_Containers_Voyages] FOREIGN KEY ([PortId], [VoyageId])
        REFERENCES [{{schema}}].[Voyages] ([PortId], [VoyageId]),
    CONSTRAINT [FK_Containers_Cargoes] FOREIGN KEY ([CargoId])
        REFERENCES [{{schema}}].[Cargoes] ([CargoId])
);
GO
```

Its source files, written for Entity Framework Core:

FILE: Harbour.cs
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Harbour;

[Table("Shippers", Schema = "{{schema}}")]
public class Shipper
{
    [Key]
    public int ShipperId { get; set; }
    public string FullName { get; set; }
    public string? Remarks { get; set; }
}

[Table("Voyages", Schema = "{{schema}}")]
[PrimaryKey(nameof(PortId), nameof(VoyageId))]
public class Voyage
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int ShipperId { get; set; }
    public DateTime DepartedAt { get; set; }
    public bool IsAborted { get; set; }
}

[Table("Containers", Schema = "{{schema}}")]
[PrimaryKey(nameof(PortId), nameof(VoyageId), nameof(SlotNumber))]
public class Container
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int SlotNumber { get; set; }
    public int CargoId { get; set; }
    public string Contents { get; set; }
    public int Pieces { get; set; }
    public decimal Weight { get; set; }
}

[Table("Cargoes", Schema = "{{schema}}")]
public class Cargo
{
    [Key]
    public int CargoId { get; set; }
    public string CargoName { get; set; }
    public string TariffCode { get; set; }
    public decimal Rate { get; set; }
    public bool IsHazardous { get; set; }
}
```

FILE: ListContainerContentsQuery.cs
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Harbour;

public static class ListContainerContentsQuery
{
    public static IQueryable ListContainerContents(DbContext ctx)
    {
        return ctx.Set<Container>()
            .Select(ct => new { Goods = ct.Contents, Amount = ct.Pieces });
    }
}
```

FILE: ListHeavyContainersQuery.cs
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Harbour;

public static class ListHeavyContainersQuery
{
    public static IQueryable<Container> ListHeavyContainers(DbContext ctx)
    {
        return ctx.Set<Container>()
            .Where(ct => (ct.Pieces > 4 || ct.Weight >= 250.5m) && ct.Contents != null && !(ct.CargoId == 2));
    }
}
```

FILE: ListShippedContentsQuery.cs
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Harbour;

public static class ListShippedContentsQuery
{
    public static IQueryable ListShippedContents(DbContext ctx)
    {
        return ctx.Set<Container>()
            .Join(ctx.Set<Voyage>(),
                ct => new { ct.PortId, ct.VoyageId },
                v => new { v.PortId, v.VoyageId },
                (ct, v) => new { ct, v })
            .Where(x => x.v.ShipperId > 0)
            .Select(x => new { Goods = x.ct.Contents, ShipperId = x.v.ShipperId });
    }
}
```

The answer, for Dapper:

FILE: Harbour.cs | CSharpEntity
```csharp
using System;

namespace Harbour;

public class Shipper
{
    public int ShipperId { get; set; }
    public string FullName { get; set; }
    public string? Remarks { get; set; }
}

public class Voyage
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int ShipperId { get; set; }
    public DateTime DepartedAt { get; set; }
    public bool IsAborted { get; set; }
}

public class Container
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int SlotNumber { get; set; }
    public int CargoId { get; set; }
    public string Contents { get; set; }
    public int Pieces { get; set; }
    public decimal Weight { get; set; }
}

public class Cargo
{
    public int CargoId { get; set; }
    public string CargoName { get; set; }
    public string TariffCode { get; set; }
    public decimal Rate { get; set; }
    public bool IsHazardous { get; set; }
}
```

FILE: ListContainerContentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListContainerContentsQuery
{
    public static List<dynamic> ListContainerContents(IDbConnection connection)
    {
        const string sql = @"
            SELECT ct.Contents AS Goods, ct.Pieces AS Amount
            FROM {{schema}}.Containers AS ct";

        return connection.Query(sql).ToList();
    }
}
```

FILE: ListHeavyContainersQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListHeavyContainersQuery
{
    public static List<Container> ListHeavyContainers(IDbConnection connection)
    {
        const string sql = @"
            SELECT *
            FROM {{schema}}.Containers AS ct
            WHERE (ct.Pieces > 4 OR ct.Weight >= 250.5) AND ct.Contents IS NOT NULL AND NOT (ct.CargoId = 2)";

        return connection.Query<Container>(sql).ToList();
    }
}
```

FILE: ListShippedContentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListShippedContentsQuery
{
    public static List<dynamic> ListShippedContents(IDbConnection connection)
    {
        const string sql = @"
            SELECT ct.Contents AS Goods, v.ShipperId AS ShipperId
            FROM {{schema}}.Containers AS ct
            INNER JOIN {{schema}}.Voyages AS v ON v.PortId = ct.PortId AND v.VoyageId = ct.VoyageId
            WHERE v.ShipperId > 0";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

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
```

FILE: FindMostExpensiveLinePerProduct.query.cs
```csharp
public void FindMostExpensiveLinePerProduct()
{
    var q = ctx.ShopOrderLines
        .GroupBy(ol => ol.ProductId)
        .Select(g => g.OrderByDescending(ol => ol.UnitPrice).ThenBy(ol => ol.CompanyId).ThenBy(ol => ol.OrderId).First())
        .ToList();
}
```

FILE: FindProductsMatching.query.cs
```csharp
public List<ShopProduct> FindProductsMatching(string text)
{
    if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
        return new List<ShopProduct>();
    var pattern = "%" + text.Trim() + "%";
    return ctx.ShopProducts
        .Where(p => EF.Functions.Like(p.ProductName, pattern))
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
