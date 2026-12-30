Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

````markdown
You are given the data-access code of an application written for Hibernate ORM 7.4.5.Final. Translate it into Entity Framework Core 10.0.10, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless Entity Framework Core requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one), mapped with attributes alone: the data annotations of `System.ComponentModel.DataAnnotations` and `System.ComponentModel.DataAnnotations.Schema` (`[Table]`, `[Key]`, `[Column]`, `[MaxLength]`, `[Required]`, `[DatabaseGenerated]`, …) and, for a composite key, `[PrimaryKey]` of `Microsoft.EntityFrameworkCore`. Each entity file carries its own using directives for the attributes it uses. No `DbContext` class, no `OnModelCreating`, no fluent configuration: the caller builds the context itself and registers every public class of these files as an entity type, apart from a class marked `[Owned]`, `[ComplexType]` or `[NotMapped]` and a class that derives from a type of Entity Framework Core.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using Microsoft.EntityFrameworkCore;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQueryable<TEntity> MethodName(DbContext ctx, …)`, or `IQueryable` where the query returns a projection, built from `ctx.Set<TEntity>()`. The method returns the query and does not run it. The caller compiles the file as it is, together with the entity files, in a project that references Entity Framework Core with its SQL Server provider and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file. The class around the method is no entity type: only the public classes of the entity files are registered.
- Where you write a query as SQL through EF Core (`FromSqlRaw`, `SqlQueryRaw`) rather than in LINQ, add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the packages `Microsoft.EntityFrameworkCore.SqlServer` of the version named above and `Microsoft.Data.SqlClient` with their dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity` and `CSharpQuery`, `.sql` for `SqlQuery`.
- Nothing else: no context class, no configuration, no connection string.

## How the query is called

Each query method takes the context (`DbContext ctx`) first; none of the queries has a parameter. A source `.jpql` file is the query text the application passes to `em.createQuery`. Every query returns a projection: each element is an object - an anonymous type or a class - whose members carry the names of the aliases of the source query's select list (a query of one column may return the bare values). The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the source query returns over the same data.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The context is configured with `UseSqlServer(connectionString)` and a command timeout, and nothing else: the compatibility level of the provider is its default, 150; relational null semantics are off; queries track their entities and are not split.
- The caller adds no lazy-loading proxies, no interceptor, no package of naming conventions, no value converter and no configuration of conventions. The model is what the attributes of the entity classes and the conventions of Entity Framework Core make over all registered classes together.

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

CREATE TABLE [{{schema}}].[ShopProductLinks] (
    [LinkId]          INT   NOT NULL,
    [FromProductId]   INT   NOT NULL,
    [ToProductId]     INT   NOT NULL,
    CONSTRAINT [PK_ShopProductLinks] PRIMARY KEY ([LinkId]),
    CONSTRAINT [FK_ShopProductLinks_From] FOREIGN KEY ([FromProductId])
        REFERENCES [{{schema}}].[ShopProducts] ([ProductId]),
    CONSTRAINT [FK_ShopProductLinks_To] FOREIGN KEY ([ToProductId])
        REFERENCES [{{schema}}].[ShopProducts] ([ProductId])
);
GO
```

## The input

FILE: ShopCustomer.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", nullable = false)
    private String Name;

    @Column(name = "Notes")
    private String Notes;
}
```

FILE: ShopOrderLine.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLines", schema = "{{schema}}")
@IdClass(ShopOrderLine.OrderLineId.class)
public class ShopOrderLine {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Column(name = "Description", nullable = false)
    private String Description;

    @Column(name = "Quantity", nullable = false)
    private int Quantity;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    public static class OrderLineId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;

        public OrderLineId() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderLineId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId, LineNumber);
        }
    }
}
```

FILE: ShopOrderLineAllocation.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderLineAllocations", schema = "{{schema}}")
@IdClass(ShopOrderLineAllocation.OrderLineAllocationId.class)
public class ShopOrderLineAllocation {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "LineNumber")
    private Integer LineNumber;

    @Id
    @Column(name = "AllocationId")
    private Integer AllocationId;

    @Column(name = "AllocatedQuantity", nullable = false)
    private int AllocatedQuantity;

    @Column(name = "Notes")
    private String Notes;

    public static class OrderLineAllocationId implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;
        private Integer LineNumber;
        private Integer AllocationId;

        public OrderLineAllocationId() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderLineAllocationId other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(LineNumber, other.LineNumber)
                && Objects.equals(AllocationId, other.AllocationId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId, LineNumber, AllocationId);
        }
    }
}
```

FILE: ShopProduct.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {
    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "ProductName", nullable = false)
    private String ProductName;

    @Column(name = "Sku", nullable = false)
    private String Sku;

    @Column(name = "UnitPrice", nullable = false)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;
}
```

FILE: ShopDepartment.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopDepartments", schema = "{{schema}}")
public class ShopDepartment {
    @Id
    @Column(name = "DepartmentId")
    private Integer DepartmentId;

    @Column(name = "ParentDepartmentId", insertable = false, updatable = false)
    private Integer ParentDepartmentId;

    @ManyToOne
    @JoinColumn(name = "ParentDepartmentId")
    private ShopDepartment parent;

    @Column(name = "Name", nullable = false)
    private String Name;
}
```

FILE: ShopProductLink.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProductLinks", schema = "{{schema}}")
public class ShopProductLink {
    @Id
    @Column(name = "LinkId")
    private Integer LinkId;

    @Column(name = "FromProductId", nullable = false)
    private Integer FromProductId;

    @Column(name = "ToProductId", nullable = false)
    private Integer ToProductId;
}
```

FILE: FindCustomerLabels.jpql
```jpql
select c.CustomerId as CustomerId, concat(c.Name, ' (', c.Notes, ')') as Label
from ShopCustomer c
```

FILE: FindProductLineDescriptions.jpql
```jpql
select p.ProductId as ProductId, p.ProductName as ProductName,
       (select listagg(ol.Description, '; ') within group (order by ol.LineNumber asc)
        from ShopOrderLine ol
        where ol.ProductId = p.ProductId and ol.Quantity > 2) as Descriptions
from ShopProduct p
where p.UnitPrice > 20
```

FILE: FindParentSumByName.jpql
```jpql
select d.Name as Name, sum(d.ParentDepartmentId) as ParentSum
from ShopDepartment d
group by d.Name
```

FILE: FindCustomersByLabel.jpql
```jpql
select c.CustomerId as CustomerId, c.Name as Name
from ShopCustomer c
where concat(c.Name, ' ', c.Notes) like '%e%'
```

FILE: FindAllocationNotes.jpql
```jpql
select a.CompanyId as CompanyId, a.OrderId as OrderId, a.LineNumber as LineNumber,
       listagg(a.Notes, '; ') within group (order by a.AllocationId asc) as Notes
from ShopOrderLineAllocation a
group by a.CompanyId, a.OrderId, a.LineNumber
```

FILE: FindProductsAtOrAboveLinkSum.jpql
```jpql
select p.ProductId as ProductId
from ShopProduct p
where p.ProductId >= (select sum(l.LinkId) from ShopProductLink l where l.FromProductId = p.ProductId)
```

FILE: FindDisplayNames.jpql
```jpql
select c.CustomerId as CustomerId, coalesce(concat(c.Name, ' (', c.Notes, ')'), c.Name) as DisplayName
from ShopCustomer c
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `CSharpEntity`, `CSharpQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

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
FILE: ShopCustomer.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

public class ShopProductLink
{
    [Key]
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindProductLineDescriptionsRow.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;

namespace Shop;

// Result row of the query FindProductLineDescriptions. It is an entity type only because
// Entity Framework Core can materialise the result set of FromSqlRaw/SqlQueryRaw solely
// onto a type that is part of the model (there is no DTO projection and no [Keyless]
// attribute); it is never queried as a table, so it carries no [Table] annotation.
// The order of the properties is the order of the select list of the SQL statement.
public class FindProductLineDescriptionsRow
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}
```

FILE: FindAllocationNotesRow.cs | CSharpEntity

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

// Result row of the query FindAllocationNotes. It is an entity type only because
// Entity Framework Core can materialise the result set of FromSqlRaw/SqlQueryRaw solely
// onto a type that is part of the model (there is no DTO projection and no [Keyless]
// attribute); it is never queried as a table, so it carries no [Table] annotation.
// The order of the properties is the order of the select list of the SQL statement.
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class FindAllocationNotesRow
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string? Notes { get; set; }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindCustomerLabelsRow
{
    public int CustomerId { get; set; }

    public string Label { get; set; } = null!;
}

public static class FindCustomerLabels
{
    public static IQueryable<FindCustomerLabelsRow> FindCustomerLabels(DbContext ctx)
        => ctx.Set<ShopCustomer>()
              .Select(c => new FindCustomerLabelsRow
              {
                  CustomerId = c.CustomerId,
                  // concat(c.Name, ' (', c.Notes, ')') - the JPQL concat treats a null
                  // argument as the empty string, as T-SQL CONCAT does.
                  Label = c.Name + " (" + (c.Notes ?? "") + ")"
              });
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptions
{
    // The JPQL of this query uses the ordered set function listagg, which Entity Framework
    // Core cannot translate from LINQ; the statement is therefore executed as raw SQL.
    private const string Sql = @"
SELECT [p].[ProductId] AS [ProductId],
       [p].[ProductName] AS [ProductName],
       (SELECT STRING_AGG([ol].[Description], N'; ') WITHIN GROUP (ORDER BY [ol].[LineNumber])
          FROM [{{schema}}].[ShopOrderLines] AS [ol]
         WHERE [ol].[ProductId] = [p].[ProductId] AND [ol].[Quantity] > 2) AS [Descriptions]
  FROM [{{schema}}].[ShopProducts] AS [p]
 WHERE [p].[UnitPrice] > 20";

    public static IQueryable<FindProductLineDescriptionsRow> FindProductLineDescriptions(DbContext ctx)
        => ctx.Set<FindProductLineDescriptionsRow>()
              .AsNoTracking()
              .FromSqlRaw(Sql);
}
```

FILE: FindParentSumByName.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindParentSumByNameRow
{
    public string Name { get; set; } = null!;

    public int? ParentSum { get; set; }
}

public static class FindParentSumByName
{
    public static IQueryable<FindParentSumByNameRow> FindParentSumByName(DbContext ctx)
        => ctx.Set<ShopDepartment>()
              .GroupBy(d => d.Name)
              .Select(g => new FindParentSumByNameRow
              {
                  Name = g.Key,
                  ParentSum = g.Sum(x => x.ParentDepartmentId)
              });
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindCustomersByLabelRow
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;
}

public static class FindCustomersByLabel
{
    public static IQueryable<FindCustomersByLabelRow> FindCustomersByLabel(DbContext ctx)
        => ctx.Set<ShopCustomer>()
              .Where(c => (c.Name + " " + (c.Notes ?? "")).Contains("e"))
              .Select(c => new FindCustomersByLabelRow
              {
                  CustomerId = c.CustomerId,
                  Name = c.Name
              });
}
```

FILE: FindAllocationNotes.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotes
{
    // The JPQL of this query uses the ordered set function listagg, which Entity Framework
    // Core cannot translate from LINQ; the statement is therefore executed as raw SQL.
    private const string Sql = @"
SELECT [a].[CompanyId] AS [CompanyId],
       [a].[OrderId] AS [OrderId],
       [a].[LineNumber] AS [LineNumber],
       STRING_AGG([a].[Notes], N'; ') WITHIN GROUP (ORDER BY [a].[AllocationId]) AS [Notes]
  FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
 GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber]";

    public static IQueryable<FindAllocationNotesRow> FindAllocationNotes(DbContext ctx)
        => ctx.Set<FindAllocationNotesRow>()
              .AsNoTracking()
              .FromSqlRaw(Sql);
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindProductsAtOrAboveLinkSumRow
{
    public int ProductId { get; set; }
}

public static class FindProductsAtOrAboveLinkSum
{
    public static IQueryable<FindProductsAtOrAboveLinkSumRow> FindProductsAtOrAboveLinkSum(DbContext ctx)
        => ctx.Set<ShopProduct>()
              .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                                            .Where(l => l.FromProductId == p.ProductId)
                                            .Sum(l => l.LinkId))
              .Select(p => new FindProductsAtOrAboveLinkSumRow
              {
                  ProductId = p.ProductId
              });
}
```

FILE: FindDisplayNames.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public class FindDisplayNamesRow
{
    public int CustomerId { get; set; }

    public string DisplayName { get; set; } = null!;
}

public static class FindDisplayNames
{
    public static IQueryable<FindDisplayNamesRow> FindDisplayNames(DbContext ctx)
        => ctx.Set<ShopCustomer>()
              .Select(c => new FindDisplayNamesRow
              {
                  CustomerId = c.CustomerId,
                  // coalesce(concat(c.Name, ' (', c.Notes, ')'), c.Name): the concat never
                  // yields null (Name is NOT NULL and a null Notes counts as ''), so the
                  // coalesce always takes its first argument and is inlined away.
                  DisplayName = c.Name + " (" + (c.Notes ?? "") + ")"
              });
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery

```sql
SELECT [p].[ProductId] AS [ProductId],
       [p].[ProductName] AS [ProductName],
       (SELECT STRING_AGG([ol].[Description], N'; ') WITHIN GROUP (ORDER BY [ol].[LineNumber])
          FROM [{{schema}}].[ShopOrderLines] AS [ol]
         WHERE [ol].[ProductId] = [p].[ProductId] AND [ol].[Quantity] > 2) AS [Descriptions]
  FROM [{{schema}}].[ShopProducts] AS [p]
 WHERE [p].[UnitPrice] > 20
```

FILE: FindAllocationNotes.sql | SqlQuery

```sql
SELECT [a].[CompanyId] AS [CompanyId],
       [a].[OrderId] AS [OrderId],
       [a].[LineNumber] AS [LineNumber],
       STRING_AGG([a].[Notes], N'; ') WITHIN GROUP (ORDER BY [a].[AllocationId]) AS [Notes]
  FROM [{{schema}}].[ShopOrderLineAllocations] AS [a]
 GROUP BY [a].[CompanyId], [a].[OrderId], [a].[LineNumber]
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the interface did not report an exact version identifier",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "JPQL concat() null semantics: assumed Hibernate hands the arguments to the T-SQL CONCAT function, which treats a NULL argument as the empty string. Every nullable operand of a concat is therefore written as (x ?? \"\") so that the generated SQL (a + COALESCE(x, N'')) yields the same value as CONCAT. This decides FindCustomerLabels, FindCustomersByLabel and FindDisplayNames for customers whose Notes is NULL.",
    "Because of that choice, coalesce(concat(...), c.Name) in FindDisplayNames can never take its second argument (Name is NOT NULL, so the concat is never NULL); the coalesce is inlined away rather than written as a null-coalescing expression, which Entity Framework Core could not translate for a non-nullable left operand.",
    "listagg(x, sep) within group (order by y) has no Entity Framework Core LINQ translation, so FindProductLineDescriptions and FindAllocationNotes are written as raw SQL (FromSqlRaw) using T-SQL STRING_AGG(...) WITHIN GROUP (ORDER BY ...), the SQL Server 2022 equivalent of the Oracle-style LISTAGG. The SQL text appears both inline in the C# file (so the file compiles and runs on its own) and in the matching .sql file.",
    "Entity Framework Core can materialise a raw SQL result set only onto a type that is part of the model, and there is no [Keyless] annotation. Two extra entity classes, FindProductLineDescriptionsRow and FindAllocationNotesRow, were therefore added as entity files; they are never queried as tables and so carry no [Table] annotation, but they do need keys (ProductId; the composite CompanyId/OrderId/LineNumber) because queries track entities. Their property declaration order equals the SELECT list order, since Entity Framework Core binds raw result columns to entity properties by position; the column aliases also match the property names.",
    "AsNoTracking() is applied to those two raw SQL queries only, so that enumerating a query twice cannot raise a duplicate-tracking error; it does not change the returned rows.",
    "The JPA @IdClass nested classes (ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) were dropped: Entity Framework Core has no id-class concept and the composite keys are declared with [PrimaryKey]. Keeping them as public nested classes would have made the caller register them as entity types.",
    "@Column(insertable = false, updatable = false) on ShopDepartment.ParentDepartmentId has no Entity Framework Core annotation; the property is mapped as the FK property of the self-referencing parent navigation with [ForeignKey(nameof(ParentDepartmentId))], which keeps the column mapped exactly once. Navigation names keep the Java spelling (parent).",
    "Java types were mapped as: Integer -> int (or int? where the column is nullable), BigDecimal -> decimal, boolean -> bool, String -> string / string?. [Required] was applied only to String columns that are NOT NULL; [MaxLength] mirrors the declared lengths.",
    "HQL sum() over an Integer column yields a Long in Java; the EF translation of g.Sum(x => x.ParentDepartmentId) yields int?. It is assumed the caller compares the values numerically rather than by CLR type.",
    "No ORDER BY was added anywhere: the JPQL sources have none, so row order is whatever the database returns.",
    "Naming: each query file holds one public static class named after the .jpql file and one public static method of the same name taking DbContext ctx; the projection classes are named <Query>Row with members named exactly after the JPQL select-list aliases, and are public classes of query files, which the caller does not register as entity types."
  ]
}
```
````

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

The check gave the verdict `not compiled` and reached level 1 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework:
- FindAllocationNotes.cs(17,54): error CS0542: 'FindAllocationNotes': member names cannot be the same as their enclosing type
- FindAllocationNotes.cs(20,16): error CS0411: The type arguments for method 'RelationalQueryableExtensions.FromSqlRaw<TEntity>(DbSet<TEntity>, string, params object?[])' cannot be inferred from the usage. Try specifying the type arguments explicitly.
- FindCustomerLabels.cs(14,53): error CS0542: 'FindCustomerLabels': member names cannot be the same as their enclosing type
- FindCustomersByLabel.cs(14,55): error CS0542: 'FindCustomersByLabel': member names cannot be the same as their enclosing type
- FindDisplayNames.cs(14,51): error CS0542: 'FindDisplayNames': member names cannot be the same as their enclosing type
- FindParentSumByName.cs(14,54): error CS0542: 'FindParentSumByName': member names cannot be the same as their enclosing type
- FindProductLineDescriptions.cs(18,62): error CS0542: 'FindProductLineDescriptions': member names cannot be the same as their enclosing type
- FindProductLineDescriptions.cs(21,16): error CS0411: The type arguments for method 'RelationalQueryableExtensions.FromSqlRaw<TEntity>(DbSet<TEntity>, string, params object?[])' cannot be inferred from the usage. Try specifying the type arguments explicitly.
- FindProductsAtOrAboveLinkSum.cs(12,63): error CS0542: 'FindProductsAtOrAboveLinkSum': member names cannot be the same as their enclosing type

Queries:
- `FindCustomerLabels`: failed. the reply does not compile
- `FindProductLineDescriptions`: failed. the reply does not compile
- `FindParentSumByName`: failed. the reply does not compile
- `FindCustomersByLabel`: failed. the reply does not compile
- `FindAllocationNotes`: failed. the reply does not compile
- `FindProductsAtOrAboveLinkSum`: failed. the reply does not compile
- `FindDisplayNames`: failed. the reply does not compile

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
