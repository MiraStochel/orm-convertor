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

Each query method takes the open connection (`IDbConnection connection`) first and then one parameter for each parameter of its source query, under the name the source gives it (`FindDepartmentsNotUnder` takes `parentName`, a string; `FindDepartmentsBesideBranch` takes `departmentId`, a 32-bit integer). A source `.hql` file is the HQL text the application passes to `session.CreateQuery`; in a source `.query.cs` file, `session` is the application's open `ISession` and every other free variable is a parameter of the query. Every query returns a projection: each row is a `dynamic` row whose columns carry the names of the source query's columns (the aliases of the HQL select list, the members of the LINQ projection). The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the source query returns over the same data.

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

Its source files, written for NHibernate:

FILE: Harbour.cs
```csharp
using System;

namespace Harbour;

public class Shipper
{
    public virtual int ShipperId { get; set; }
    public virtual string FullName { get; set; }
    public virtual string? Remarks { get; set; }
}

[Serializable]
public class Voyage
{
    public virtual int PortId { get; set; }
    public virtual int VoyageId { get; set; }
    public virtual int ShipperId { get; set; }
    public virtual DateTime DepartedAt { get; set; }
    public virtual bool IsAborted { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not Voyage other)
        {
            return false;
        }

        return Equals(PortId, other.PortId)
            && Equals(VoyageId, other.VoyageId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PortId, VoyageId);
    }
}

[Serializable]
public class Container
{
    public virtual int PortId { get; set; }
    public virtual int VoyageId { get; set; }
    public virtual int SlotNumber { get; set; }
    public virtual int CargoId { get; set; }
    public virtual string Contents { get; set; }
    public virtual int Pieces { get; set; }
    public virtual decimal Weight { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not Container other)
        {
            return false;
        }

        return Equals(PortId, other.PortId)
            && Equals(VoyageId, other.VoyageId)
            && Equals(SlotNumber, other.SlotNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PortId, VoyageId, SlotNumber);
    }
}

public class Cargo
{
    public virtual int CargoId { get; set; }
    public virtual string CargoName { get; set; }
    public virtual string TariffCode { get; set; }
    public virtual decimal Rate { get; set; }
    public virtual bool IsHazardous { get; set; }
}
```

FILE: Harbour.hbm.xml
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Harbour">
  <class name="Shipper" table="Shippers" schema="{{schema}}">
    <id name="ShipperId" column="ShipperId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FullName" column="FullName" type="String" not-null="true" />
    <property name="Remarks" column="Remarks" type="String" />
  </class>
  <class name="Voyage" table="Voyages" schema="{{schema}}">
    <composite-id>
      <key-property name="PortId" column="PortId" type="Int32" />
      <key-property name="VoyageId" column="VoyageId" type="Int32" />
    </composite-id>
    <property name="ShipperId" column="ShipperId" type="Int32" not-null="true" />
    <property name="DepartedAt" column="DepartedAt" type="DateTime" not-null="true" />
    <property name="IsAborted" column="IsAborted" type="Boolean" not-null="true" />
  </class>
  <class name="Container" table="Containers" schema="{{schema}}">
    <composite-id>
      <key-property name="PortId" column="PortId" type="Int32" />
      <key-property name="VoyageId" column="VoyageId" type="Int32" />
      <key-property name="SlotNumber" column="SlotNumber" type="Int32" />
    </composite-id>
    <property name="CargoId" column="CargoId" type="Int32" not-null="true" />
    <property name="Contents" column="Contents" type="String" not-null="true" />
    <property name="Pieces" column="Pieces" type="Int32" not-null="true" />
    <property name="Weight" column="Weight" type="Decimal" not-null="true" />
  </class>
  <class name="Cargo" table="Cargoes" schema="{{schema}}">
    <id name="CargoId" column="CargoId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CargoName" column="CargoName" type="String" not-null="true" />
    <property name="TariffCode" column="TariffCode" type="AnsiString" not-null="true" />
    <property name="Rate" column="Rate" type="Decimal" not-null="true" />
    <property name="IsHazardous" column="IsHazardous" type="Boolean" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: ListContainerContentsQuery.cs
```csharp
using NHibernate;

namespace Harbour;

public static class ListContainerContentsQuery
{
    public static IQuery ListContainerContents(ISession session)
    {
        return session.CreateQuery(
            "select ct.Contents as Goods, ct.Pieces as Amount from Container ct");
    }
}
```

FILE: ListHeavyContainersQuery.cs
```csharp
using NHibernate;

namespace Harbour;

public static class ListHeavyContainersQuery
{
    public static IQuery ListHeavyContainers(ISession session)
    {
        return session.CreateQuery(
            "from Container ct where (ct.Pieces > 4 or ct.Weight >= 250.5) and ct.Contents is not null and not (ct.CargoId = 2)");
    }
}
```

FILE: ListShippedContentsQuery.cs
```csharp
using NHibernate;

namespace Harbour;

public static class ListShippedContentsQuery
{
    public static IQuery ListShippedContents(ISession session)
    {
        return session.CreateQuery(
            "select ct.Contents as Goods, v.ShipperId as ShipperId "
            + "from Container ct "
            + "inner join Voyage v with v.PortId = ct.PortId and v.VoyageId = ct.VoyageId "
            + "where v.ShipperId > 0");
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

FILE: Shop.cs
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
    public virtual string? Notes { get; set; }
}

[Serializable]
public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

[Serializable]
public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; }
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

[Serializable]
public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLineAllocation other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber)
            && Equals(AllocationId, other.AllocationId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual ShopDepartment? Parent { get; set; }
    public virtual string Name { get; set; }
}

public class ShopProductLink
{
    public virtual int LinkId { get; set; }
    public virtual int FromProductId { get; set; }
    public virtual int ToProductId { get; set; }
}
```

FILE: Shop.hbm.xml
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>
  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>
  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
  </class>
  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>
  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>
  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" insert="false" update="false" />
    <many-to-one name="Parent" class="ShopDepartment" column="ParentDepartmentId" />
    <property name="Name" column="Name" type="String" not-null="true" />
  </class>
  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="Int32" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindDepartmentsNotUnderTools.query.cs
```csharp
public void FindDepartmentsNotUnderTools()
{
    var q = session.Query<ShopDepartment>()
        .Where(d => d.Parent.Name != "Tools")
        .Select(d => new { DepartmentId = d.DepartmentId })
        .ToList();
}
```

FILE: FindLineTotals.hql
```hql
select ol.LineNumber as LineNumber, ol.Quantity * ol.UnitPrice as Total
from ShopOrderLine ol
```

FILE: FindDepartmentsNotUnder.query.cs
```csharp
public void FindDepartmentsNotUnder()
{
    var q = session.Query<ShopDepartment>()
        .Where(d => d.Parent.Name != parentName)
        .Select(d => new { DepartmentId = d.DepartmentId, Name = d.Name })
        .ToList();
}
```

FILE: FindOrderTotals.hql
```hql
select ol.CompanyId as CompanyId, ol.OrderId as OrderId, sum(ol.Quantity * ol.UnitPrice) as Total
from ShopOrderLine ol
group by ol.CompanyId, ol.OrderId
```

FILE: FindDepartmentsBesideBranch.query.cs
```csharp
public void FindDepartmentsBesideBranch()
{
    var q = session.Query<ShopDepartment>()
        .Where(d => d.Parent.ParentDepartmentId != departmentId)
        .Select(d => new { DepartmentId = d.DepartmentId, Name = d.Name })
        .ToList();
}
```

FILE: FindTopLineValues.hql
```hql
select ol.ProductId as ProductId, max(ol.Quantity * ol.UnitPrice) as TopLineValue
from ShopOrderLine ol
group by ol.ProductId
```

FILE: FindDepartmentsWithOtherGrandparent.query.cs
```csharp
public void FindDepartmentsWithOtherGrandparent()
{
    var q = session.Query<ShopDepartment>()
        .Where(d => d.Parent.Parent.Name != "Tools")
        .Select(d => new { DepartmentId = d.DepartmentId, Name = d.Name })
        .ToList();
}
```

FILE: FindInstallments.hql
```hql
select p.ProductId as ProductId, p.UnitPrice / 4 as Installment
from ShopProduct p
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
