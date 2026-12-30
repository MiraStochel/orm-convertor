Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

````markdown
You are given the data-access code of an application written for Dapper 2.1.79. Translate it into NHibernate 5.7.0, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless NHibernate requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one) whose mapped properties are `public virtual`, with no attributes.
- **Mapping documents**, role `XML`: `hbm.xml` documents (`<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" …>`), one per entity class or one for all of them, the file name ending in `.hbm.xml`. The root element carries no `assembly` attribute: the caller's build supplies the name of its own assembly, and a name written into the document is replaced by it.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using NHibernate;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQuery MethodName(ISession session, …)`, which returns `session.CreateQuery(hql)` with every parameter set and does not list it; beside it the HQL text alone as a file of role `HqlQuery` (`MethodName.hql`). Where you write the query with NHibernate's LINQ provider instead, the method is `public static IQueryable<TEntity> MethodName(ISession session, …)` over `session.Query<TEntity>()` (`using NHibernate.Linq;`), the role of the file is `CSharpLinqQuery`, and there is no HQL file. The caller compiles the file as it is, together with the entity files, in a project that references NHibernate and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file.
- Where you write a query as native SQL (`session.CreateSQLQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the package `NHibernate` of the version named above with its dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity`, `CSharpQuery` and `CSharpLinqQuery`, `.xml` for `XML`, `.hql` for `HqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no session factory, no configuration, no connection string.

## How the query is called

Each query method takes the open session (`ISession session`) first; none of the queries has a parameter. Every query returns a projection: an HQL or native SQL query returns its rows as object arrays whose values stand in the order of the columns of the source query's select list (a query of one column may return the bare values); a LINQ query returns objects whose members carry the names of those columns. The caller compiles the translation, builds the session factory from the mapping documents, runs every query and compares its rows, value by value, with the rows the source query returns over the same data.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The session factory is built from the mapping documents of the answer alone, with these properties: `dialect` = `NHibernate.Dialect.MsSql2012Dialect`, `connection.driver_class` = `NHibernate.Driver.MicrosoftDataSqlClientDriver`, `hbm2ddl.keywords` = `none`. Every other property has its default.
- With `hbm2ddl.keywords` = `none`, NHibernate does not quote reserved words by itself.
- The caller sets no `default_schema` and registers no naming strategy, no user type, no filter, no custom function and no LINQ generator. The flush mode is `Auto`.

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
```

## The input

FILE: Shop.cs
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
    public List<ShopOrderLine> Lines { get; set; } = new();
}
```

FILE: FindProductLineCounts.sql
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
FROM {{schema}}.ShopProducts AS p
```

FILE: FindLineTotals.sql
```sql
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol
```

FILE: FindActiveSkus.sql
```sql
SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
```

FILE: FindOrderTotals.sql
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.sql
```sql
SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
```

FILE: FindTopLineValues.sql
```sql
SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

FILE: FindPricesWithHandlingFee.sql
```sql
SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM {{schema}}.ShopProducts AS p
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `CSharpEntity`, `XML`, `CSharpQuery`, `HqlQuery`, `CSharpLinqQuery` and `SqlQuery`. Nothing outside these blocks is read as code.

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
using System.Collections.Generic;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
    public virtual string? Notes { get; set; }
}

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }
}

public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; }
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
    public virtual List<ShopOrderLine> Lines { get; set; } = new();
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="ShopCustomer" table="{{schema}}.ShopCustomers">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity"/>
    </id>
    <property name="Name" type="String(100)" not-null="true">
      <column name="Name" not-null="true"/>
    </property>
    <property name="Notes" type="String(400)">
      <column name="Notes" length="400"/>
    </property>
  </class>

  <class name="ShopOrder" table="{{schema}}.ShopOrders">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
    </composite-id>
    <property name="CustomerId" type="Int32" not-null="true">
      <column name="CustomerId" not-null="true"/>
    </property>
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" not-null="true"/>
    </property>
    <property name="IsCancelled" type="Boolean" not-null="true">
      <column name="IsCancelled" not-null="true"/>
    </property>
  </class>

  <class name="ShopOrderLine" table="{{schema}}.ShopOrderLines">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
      <key-property name="LineNumber" column="LineNumber" type="Int32"/>
    </composite-id>
    <property name="ProductId" type="Int32" not-null="true">
      <column name="ProductId" not-null="true"/>
    </property>
    <property name="Description" type="String(200)" not-null="true">
      <column name="Description" not-null="true"/>
    </property>
    <property name="Quantity" type="Int32" not-null="true">
      <column name="Quantity" not-null="true"/>
    </property>
    <property name="UnitPrice" type="Decimal(18,4)" not-null="true">
      <column name="UnitPrice" not-null="true"/>
    </property>
  </class>

  <class name="ShopProduct" table="{{schema}}.ShopProducts">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="ProductName" type="String(100)" not-null="true">
      <column name="ProductName" not-null="true"/>
    </property>
    <property name="Sku" type="String(32)" not-null="true">
      <column name="Sku" not-null="true"/>
    </property>
    <property name="UnitPrice" type="Decimal(18,4)" not-null="true">
      <column name="UnitPrice" not-null="true"/>
    </property>
    <property name="IsDiscontinued" type="Boolean" not-null="true">
      <column name="IsDiscontinued" not-null="true"/>
    </property>
    <bag name="Lines" table="{{schema}}.ShopOrderLines" lazy="true" inverse="false">
      <key column="ProductId"/>
      <one-to-many class="ShopOrderLine"/>
    </bag>
  </class>

</hibernate-mapping>
```

FILE: FindProductLineCounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductLineCountsQuery
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
FROM {{schema}}.ShopProducts AS p";

    public static IQuery FindProductLineCounts(ISession session)
        => session.CreateSQLQuery(Sql);
}
```

FILE: FindProductLineCounts.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName,
       (SELECT COUNT(*) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId) AS LineCount
FROM {{schema}}.ShopProducts AS p
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineTotalsQuery
{
    private const string Sql = @"SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";

    public static IQuery FindLineTotals(ISession session)
        => session.CreateSQLQuery(Sql);
}
```

FILE: FindLineTotals.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol
```

FILE: FindActiveSkus.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindActiveSkusQuery
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";

    public static IQuery FindActiveSkus(ISession session)
        => session.CreateSQLQuery(Sql);
}
```

FILE: FindActiveSkus.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, RTRIM(p.Sku) AS Sku
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderTotalsQuery
{
    private const string Sql = @"SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";

    public static IQuery FindOrderTotals(ISession session)
        => session.CreateSQLQuery(Sql);
}
```

FILE: FindOrderTotals.sql | SqlQuery
```sql
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInstallmentsQuery
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0";

    public static IQuery FindInstallments(ISession session)
        => session.CreateSQLQuery(Sql);
}
```

FILE: FindInstallments.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p
WHERE p.IsDiscontinued = 0
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindTopLineValuesQuery
{
    private const string Sql = @"SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";

    public static IQuery FindTopLineValues(ISession session)
        => session.CreateSQLQuery(Sql);
}
```

FILE: FindTopLineValues.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

FILE: FindPricesWithHandlingFee.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindPricesWithHandlingFeeQuery
{
    private const string Sql = @"SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM {{schema}}.ShopProducts AS p";

    public static IQuery FindPricesWithHandlingFee(ISession session)
        => session.CreateSQLQuery(Sql);
}
```

FILE: FindPricesWithHandlingFee.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.UnitPrice + 5 AS PriceWithFee
FROM {{schema}}.ShopProducts AS p
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (Anthropic model family; the exact version string is not disclosed to me with certainty)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains only SQL statement files (no Dapper C# query methods), so every query is translated as a native SQL query with session.CreateSQLQuery, using the source T-SQL text unchanged apart from the {{schema}} placeholder. This keeps the arithmetic (decimal multiplication, / 4 scale, + 5), RTRIM, the correlated COUNT subquery and the GROUP BY/SUM/MAX results byte-for-byte identical to the source; HQL or LINQ would risk subtle differences in type promotion and row shape.",
    "No query has parameters, so no parameter is set on the returned IQuery. Each method returns the IQuery from session.CreateSQLQuery; with no AddEntity and no result transform NHibernate returns each row as an object[] whose values stand in the order of the select list, matching the source rows.",
    "The SQL text is embedded in the C# file as a verbatim string literal (the .sql files carry the same statement as a separate deliverable, since the C# file cannot read files at run time).",
    "Each query file names its static class '<QueryName>Query' and its method exactly '<QueryName>' (the query name); the class name is not fixed by the input, and a class named identically to its method would raise compiler warning CS0542, which is avoided.",
    "The entity mapping is a single hbm.xml document (Shop.hbm.xml) for all four classes, with no assembly attribute; the namespace of the classes is Shop as in the input.",
    "The schema {{schema}} is written directly into the table attribute of each class and into every SQL statement; no separate schema attribute is used, to avoid NHibernate prefixing the table name twice.",
    "ShopCustomer.CustomerId is mapped with the identity generator (the column is IDENTITY(1,1)); ShopProduct.ProductId uses the assigned generator; ShopOrder and ShopOrderLine use composite identifiers built from their existing properties (CompanyId/OrderId and CompanyId/OrderId/LineNumber), as in the primary keys of the tables.",
    "Column types mirror the DDL: String(100), String(400) (nullable), String(200), String(32), Int32, Boolean, DateTime (for DATETIME2(3)) and Decimal(18,4) for UnitPrice; not-null flags follow the DDL.",
    "ShopProduct.Lines is mapped as a lazy bag of ShopOrderLine keyed on ShopOrderLine.ProductId. Dapper never filled this navigation (it is not a column), so it does not influence any query result; it is mapped only to keep the entity shape of the input.",
    "Nothing is created, altered or dropped by the translated code; no session factory, configuration or connection string is supplied, as required."
  ]
}
```
````

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

The check gave the verdict `not accepted` and reached level 2 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework:
- building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class ShopCustomer, Attempt_{{schema}} not found ---> TypeLoadException: Could not resolve type 'ShopCustomer' in assembly 'Attempt_{{schema}}, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'.

Queries:
- `FindProductLineCounts`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class ShopCustomer, Attempt_{{schema}} not found ---> TypeLoadException: Could not resolve type 'ShopCustomer' in assembly 'Attempt_{{schema}}, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'.
- `FindLineTotals`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class ShopCustomer, Attempt_{{schema}} not found ---> TypeLoadException: Could not resolve type 'ShopCustomer' in assembly 'Attempt_{{schema}}, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'.
- `FindActiveSkus`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class ShopCustomer, Attempt_{{schema}} not found ---> TypeLoadException: Could not resolve type 'ShopCustomer' in assembly 'Attempt_{{schema}}, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'.
- `FindOrderTotals`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class ShopCustomer, Attempt_{{schema}} not found ---> TypeLoadException: Could not resolve type 'ShopCustomer' in assembly 'Attempt_{{schema}}, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'.
- `FindInstallments`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class ShopCustomer, Attempt_{{schema}} not found ---> TypeLoadException: Could not resolve type 'ShopCustomer' in assembly 'Attempt_{{schema}}, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'.
- `FindTopLineValues`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class ShopCustomer, Attempt_{{schema}} not found ---> TypeLoadException: Could not resolve type 'ShopCustomer' in assembly 'Attempt_{{schema}}, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'.
- `FindPricesWithHandlingFee`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class ShopCustomer, Attempt_{{schema}} not found ---> TypeLoadException: Could not resolve type 'ShopCustomer' in assembly 'Attempt_{{schema}}, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null'.

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
