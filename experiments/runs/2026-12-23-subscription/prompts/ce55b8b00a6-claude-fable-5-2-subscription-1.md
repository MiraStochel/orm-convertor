Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

````markdown
You are given the data-access code of an application written for NHibernate 5.7.0. Translate it into Dapper 2.1.79, so that the translated code maps the same tables and its queries return the same rows from the same database.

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

Each query method is named after its source method (`FindOrdersSince`, `FindCustomerByEmail`, …) and takes the open connection (`IDbConnection connection`) first and then one parameter for each parameter of its source method, under the same name (`FindOrdersSince` takes `since`, a `DateTime`; `FindClearanceProducts` takes `maxPrice`, a decimal). A query that returns entities returns rows of the entity class; `FindCustomerNames` returns `List<dynamic>` rows with the columns `CustomerId` and `Name`. The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the source method returns over the same data.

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
    [Name]         NVARCHAR(100)   NOT NULL,
    [Email]        VARCHAR(200)    NOT NULL,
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

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
    public virtual string Email { get; set; }
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}

public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrderLine other && other.CompanyId == CompanyId && other.OrderId == OrderId && other.LineNumber == LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: Shop.hbm.xml
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" assembly="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Email" column="Email" type="Shop.Infrastructure.EncryptedStringType, Shop.Infrastructure" not-null="true" />
  </class>
  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>
  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
    <filter name="tenant" condition="CompanyId = :companyId" />
  </class>
  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>
  <filter-def name="tenant">
    <filter-param name="companyId" type="Int32" />
  </filter-def>
</hibernate-mapping>
```

FILE: OrderRepository.cs
```csharp
using System;
using System.Collections.Generic;
using NHibernate;

namespace Shop;

public class OrderRepository
{
    private readonly ISession session;

    public OrderRepository(ISession session) => this.session = session;

    public IList<ShopOrder> FindOrdersSince(DateTime since)
        => session.CreateQuery("from ShopOrder o where o.PlacedAt >= :since")
            .SetParameter("since", since)
            .List<ShopOrder>();

    public IList<ShopOrderLine> FindOrderLines(int companyId, int orderId)
        => session.CreateQuery("from ShopOrderLine l where l.CompanyId = :companyId and l.OrderId = :orderId")
            .SetParameter("companyId", companyId)
            .SetParameter("orderId", orderId)
            .List<ShopOrderLine>();
}
```

FILE: CustomerRepository.cs
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Shop;

public class CustomerRepository
{
    private readonly ISession session;

    public CustomerRepository(ISession session) => this.session = session;

    public IList<ShopCustomer> FindCustomerByEmail(string email)
        => session.CreateQuery("from ShopCustomer c where c.Email = :email")
            .SetParameter("email", email)
            .List<ShopCustomer>();

    public IList<object[]> FindCustomerNames()
        => session.CreateQuery("select c.CustomerId, c.Name from ShopCustomer c")
            .List<object[]>();
}
```

FILE: ProductRepository.cs
```csharp
using System.Collections.Generic;
using NHibernate;

namespace Shop;

public class ProductRepository
{
    private readonly ISession session;

    public ProductRepository(ISession session) => this.session = session;

    public IList<ShopProduct> FindProductsAbovePrice(decimal minPrice)
        => session.CreateQuery("from ShopProduct p where p.UnitPrice > :minPrice")
            .SetParameter("minPrice", minPrice)
            .List<ShopProduct>();

    public IList<ShopProduct> FindClearanceProducts(decimal maxPrice)
        => session.GetNamedQuery("ShopProduct.Clearance")
            .SetParameter("maxPrice", maxPrice)
            .List<ShopProduct>();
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
    public string Name { get; set; } = string.Empty;

    // Column [Email] VARCHAR(200). The source maps it through Shop.Infrastructure.EncryptedStringType,
    // whose code is not part of the input; see the report.
    public string Email { get; set; } = string.Empty;
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
        => obj is ShopOrderLine other && other.CompanyId == CompanyId && other.OrderId == OrderId && other.LineNumber == LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: FindOrdersSince.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrdersSinceQuery
{
    private const string Sql =
        "SELECT o.[CompanyId] AS [CompanyId], o.[OrderId] AS [OrderId], o.[CustomerId] AS [CustomerId], " +
        "o.[PlacedAt] AS [PlacedAt], o.[IsCancelled] AS [IsCancelled] " +
        "FROM [{{schema}}].[ShopOrders] o " +
        "WHERE o.[PlacedAt] >= @since";

    public static List<ShopOrder> FindOrdersSince(IDbConnection connection, DateTime since)
    {
        // NHibernate sends the DateTime parameter as datetime2 (full precision).
        // Dapper's default would send it as datetime (rounded to 1/300 s), which changes
        // the result of the comparison at the boundary, so the type is set explicitly.
        var parameters = new DynamicParameters();
        parameters.Add("since", since, DbType.DateTime2);

        return connection.Query<ShopOrder>(Sql, parameters).ToList();
    }
}
```

FILE: FindOrderLines.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderLinesQuery
{
    private const string Sql =
        "SELECT l.[CompanyId] AS [CompanyId], l.[OrderId] AS [OrderId], l.[LineNumber] AS [LineNumber], " +
        "l.[ProductId] AS [ProductId], l.[Quantity] AS [Quantity], l.[UnitPrice] AS [UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] l " +
        "WHERE l.[CompanyId] = @companyId AND l.[OrderId] = @orderId";

    public static List<ShopOrderLine> FindOrderLines(IDbConnection connection, int companyId, int orderId)
    {
        return connection.Query<ShopOrderLine>(Sql, new { companyId, orderId }).ToList();
    }
}
```

FILE: FindCustomerByEmail.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindCustomerByEmailQuery
{
    // NOT TRANSLATED. The source maps ShopCustomer.Email through the custom type
    // Shop.Infrastructure.EncryptedStringType, which transforms the value both when the
    // parameter is bound and when the column is read. Its code (algorithm, key, encoding)
    // is not part of the input, so an equivalent query cannot be written. Comparing the
    // plain parameter with the stored value and returning the stored value would silently
    // return other rows and other Email values than the source, so the method fails instead.
    public static List<ShopCustomer> FindCustomerByEmail(IDbConnection connection, string email)
    {
        throw new NotSupportedException(
            "FindCustomerByEmail cannot be translated: the column Email is mapped with " +
            "Shop.Infrastructure.EncryptedStringType, whose implementation was not supplied.");
    }
}
```

FILE: FindCustomerNames.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindCustomerNamesQuery
{
    private const string Sql =
        "SELECT c.[CustomerId] AS [CustomerId], c.[Name] AS [Name] " +
        "FROM [{{schema}}].[ShopCustomers] c";

    public static List<dynamic> FindCustomerNames(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    private const string Sql =
        "SELECT p.[ProductId] AS [ProductId], p.[ProductName] AS [ProductName], p.[Sku] AS [Sku], " +
        "p.[UnitPrice] AS [UnitPrice], p.[IsDiscontinued] AS [IsDiscontinued] " +
        "FROM [{{schema}}].[ShopProducts] p " +
        "WHERE p.[UnitPrice] > @minPrice";

    public static List<ShopProduct> FindProductsAbovePrice(IDbConnection connection, decimal minPrice)
    {
        return connection.Query<ShopProduct>(Sql, new { minPrice }).ToList();
    }
}
```

FILE: FindClearanceProducts.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;

namespace Shop;

public static class FindClearanceProductsQuery
{
    // NOT TRANSLATED. The source runs the named query "ShopProduct.Clearance", but no
    // supplied file defines it (Shop.hbm.xml contains no <query> or <sql-query> element).
    // Its text is unknown, and inventing a condition would return rows that only look
    // right, so the method fails instead.
    public static List<ShopProduct> FindClearanceProducts(IDbConnection connection, decimal maxPrice)
    {
        throw new NotSupportedException(
            "FindClearanceProducts cannot be translated: the named query 'ShopProduct.Clearance' " +
            "is not defined in the supplied input.");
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
    "The interface attached a system reminder with the e-mail address of the user's account. It was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name). Only the model name was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "FindClearanceProducts is NOT translated. It runs the named query 'ShopProduct.Clearance', which no supplied file defines, so its text is unknown. I did not invent one: the method compiles with the required signature and throws NotSupportedException. The definition of the named query is needed to finish it.",
    "FindCustomerByEmail is NOT translated. Email is mapped with the custom type Shop.Infrastructure.EncryptedStringType, whose code (algorithm, key, encoding) is not in the input. NHibernate transforms the parameter before comparing and the column value after reading; neither can be reproduced. A plain comparison would silently return different rows and Email values, so the method throws NotSupportedException instead. Once the type is known, the SQL is SELECT CustomerId, Name, Email FROM [{{schema}}].[ShopCustomers] WHERE Email = @email, with the parameter encrypted and the read value decrypted the way the type does.",
    "ShopCustomer.Email is declared as string, after the VARCHAR(200) column. No translated query currently fills it.",
    "The filter 'tenant' on ShopOrder is assumed to be disabled. NHibernate filters are off unless session.EnableFilter is called, and no supplied code calls it; FindOrdersSince also has no companyId parameter. So FindOrdersSince has no CompanyId condition. If the caller's session enables the filter, the source returns fewer rows than this translation.",
    "FindOrdersSince binds 'since' explicitly as DbType.DateTime2. I assumed NHibernate runs with an SQL Server 2008-or-later dialect and so sends DateTime as datetime2 with full precision. Dapper's default would send datetime, rounded to 1/300 s, which changes the >= comparison against the DATETIME2(3) column at the boundary.",
    "No ORDER BY is added, because the source queries have none. Row order is unspecified in both the source and the translation.",
    "Decimal parameters are passed with Dapper's default (precision and scale inferred from the value), whereas NHibernate uses a fixed default precision and scale. The results are the same for values that NHibernate's default scale can hold, which includes every value with at most the four decimals of the column.",
    "FindCustomerNames returns List<dynamic> rows with the columns CustomerId and Name, in place of the object[] rows of the source.",
    "Shop.hbm.xml has no file of its own in the translation, since Dapper has no mapping file. Its table, schema and column mapping is carried by the entity classes in Shop.cs and by the SQL texts.",
    "Each query's static class is named <MethodName>Query, because C# does not allow a method to have the name of its enclosing class.",
    "In the entity classes, 'virtual' was dropped, string properties are initialised to string.Empty to compile cleanly with nullable reference types, and the Equals/GetHashCode overrides of ShopOrder and ShopOrderLine were kept.",
    "No command timeout is set in the code; the caller's connection and environment are left unchanged.",
    "No tool was used and nothing was searched, opened or run. The translation was written from the message and from prior knowledge only, and was not compiled or executed."
  ]
}
```
````

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

The check gave the verdict `ran` and reached level 3 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework: none.

Queries:
- `FindOrdersSince`: differs. It returned other rows than the source query returns over the same data.
- `FindOrderLines`: agrees. It returned the same rows as the source query.
- `FindCustomerByEmail`: failed. NotSupportedException: FindCustomerByEmail cannot be translated: the column Email is mapped with Shop.Infrastructure.EncryptedStringType, whose implementation was not supplied.
- `FindCustomerNames`: agrees. It returned the same rows as the source query.
- `FindProductsAbovePrice`: agrees. It returned the same rows as the source query.
- `FindClearanceProducts`: failed. NotSupportedException: FindClearanceProducts cannot be translated: the named query 'ShopProduct.Clearance' is not defined in the supplied input.

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
