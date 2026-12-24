You are given the data-access code of an application written for Hibernate ORM 7.4.5.Final. Translate it into Dapper 2.1.79, so that the translated code maps the same tables and its queries return the same rows from the same database.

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

Each query method takes the open connection (`IDbConnection connection`) first and then one parameter for each parameter of its source query, under the name the source gives it (`since` and `placedAt` are `DateTime` values). A source `.jpql` file is the HQL text the application passes to `em.createQuery`. A query that selects an entity returns objects of the translated entity class, the others return objects whose members carry the aliases of the source query's select list. The caller compiles the translation, runs every query and compares its rows, value by value, with the rows the source query returns over the same data.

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

Its source files, written for Hibernate ORM:

FILE: Shipper.java
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Shippers", schema = "{{schema}}")
public class Shipper {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ShipperId")
    private Integer ShipperId;

    @Column(name = "FullName", nullable = false)
    private String FullName;

    @Column(name = "Remarks")
    private String Remarks;

    public Integer getShipperId() {
        return ShipperId;
    }

    public void setShipperId(Integer value) {
        ShipperId = value;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String value) {
        FullName = value;
    }

    public String getRemarks() {
        return Remarks;
    }

    public void setRemarks(String value) {
        Remarks = value;
    }
}
```

FILE: Voyage.java
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "Voyages", schema = "{{schema}}")
@IdClass(Voyage.VoyageKey.class)
public class Voyage {

    @Id
    @Column(name = "PortId")
    private Integer PortId;

    @Id
    @Column(name = "VoyageId")
    private Integer VoyageId;

    @Column(name = "ShipperId", nullable = false)
    private Integer ShipperId;

    @Column(name = "DepartedAt", nullable = false)
    private LocalDateTime DepartedAt;

    @Column(name = "IsAborted", nullable = false)
    private boolean IsAborted;

    public Integer getPortId() {
        return PortId;
    }

    public void setPortId(Integer value) {
        PortId = value;
    }

    public Integer getVoyageId() {
        return VoyageId;
    }

    public void setVoyageId(Integer value) {
        VoyageId = value;
    }

    public Integer getShipperId() {
        return ShipperId;
    }

    public void setShipperId(Integer value) {
        ShipperId = value;
    }

    public LocalDateTime getDepartedAt() {
        return DepartedAt;
    }

    public void setDepartedAt(LocalDateTime value) {
        DepartedAt = value;
    }

    public boolean isIsAborted() {
        return IsAborted;
    }

    public void setIsAborted(boolean value) {
        IsAborted = value;
    }

    public static class VoyageKey implements Serializable {
        private Integer PortId;
        private Integer VoyageId;

        public VoyageKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof VoyageKey other
                && Objects.equals(PortId, other.PortId)
                && Objects.equals(VoyageId, other.VoyageId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PortId, VoyageId);
        }
    }
}
```

FILE: Container.java
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "Containers", schema = "{{schema}}")
@IdClass(Container.ContainerKey.class)
public class Container {

    @Id
    @Column(name = "PortId")
    private Integer PortId;

    @Id
    @Column(name = "VoyageId")
    private Integer VoyageId;

    @Id
    @Column(name = "SlotNumber")
    private Integer SlotNumber;

    @Column(name = "CargoId", nullable = false)
    private Integer CargoId;

    @Column(name = "Contents", nullable = false)
    private String Contents;

    @Column(name = "Pieces", nullable = false)
    private int Pieces;

    @Column(name = "Weight", nullable = false)
    private BigDecimal Weight;

    public Integer getPortId() {
        return PortId;
    }

    public void setPortId(Integer value) {
        PortId = value;
    }

    public Integer getVoyageId() {
        return VoyageId;
    }

    public void setVoyageId(Integer value) {
        VoyageId = value;
    }

    public Integer getSlotNumber() {
        return SlotNumber;
    }

    public void setSlotNumber(Integer value) {
        SlotNumber = value;
    }

    public Integer getCargoId() {
        return CargoId;
    }

    public void setCargoId(Integer value) {
        CargoId = value;
    }

    public String getContents() {
        return Contents;
    }

    public void setContents(String value) {
        Contents = value;
    }

    public int getPieces() {
        return Pieces;
    }

    public void setPieces(int value) {
        Pieces = value;
    }

    public BigDecimal getWeight() {
        return Weight;
    }

    public void setWeight(BigDecimal value) {
        Weight = value;
    }

    public static class ContainerKey implements Serializable {
        private Integer PortId;
        private Integer VoyageId;
        private Integer SlotNumber;

        public ContainerKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ContainerKey other
                && Objects.equals(PortId, other.PortId)
                && Objects.equals(VoyageId, other.VoyageId)
                && Objects.equals(SlotNumber, other.SlotNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PortId, VoyageId, SlotNumber);
        }
    }
}
```

FILE: Cargo.java
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Cargoes", schema = "{{schema}}")
public class Cargo {

    @Id
    @Column(name = "CargoId")
    private Integer CargoId;

    @Column(name = "CargoName", nullable = false)
    private String CargoName;

    @Column(name = "TariffCode", nullable = false)
    private String TariffCode;

    @Column(name = "Rate", nullable = false)
    private BigDecimal Rate;

    @Column(name = "IsHazardous", nullable = false)
    private boolean IsHazardous;

    public Integer getCargoId() {
        return CargoId;
    }

    public void setCargoId(Integer value) {
        CargoId = value;
    }

    public String getCargoName() {
        return CargoName;
    }

    public void setCargoName(String value) {
        CargoName = value;
    }

    public String getTariffCode() {
        return TariffCode;
    }

    public void setTariffCode(String value) {
        TariffCode = value;
    }

    public BigDecimal getRate() {
        return Rate;
    }

    public void setRate(BigDecimal value) {
        Rate = value;
    }

    public boolean isIsHazardous() {
        return IsHazardous;
    }

    public void setIsHazardous(boolean value) {
        IsHazardous = value;
    }
}
```

FILE: ListContainerContentsQuery.java
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ListContainerContentsQuery {

    public static Query listContainerContents(EntityManager em) {
        return em.createQuery(
                "select ct.Contents as Goods, ct.Pieces as Amount from Container ct");
    }
}
```

FILE: ListHeavyContainersQuery.java
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ListHeavyContainersQuery {

    public static TypedQuery<Container> listHeavyContainers(EntityManager em) {
        return em.createQuery(
                "select ct from Container ct where (ct.Pieces > 4 or ct.Weight >= 250.5) and ct.Contents is not null and not (ct.CargoId = 2)",
                Container.class);
    }
}
```

FILE: ListShippedContentsQuery.java
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ListShippedContentsQuery {

    public static Query listShippedContents(EntityManager em) {
        return em.createQuery(
                "select ct.Contents as Goods, v.ShipperId as ShipperId "
                + "from Container ct "
                + "inner join Voyage v on v.PortId = ct.PortId and v.VoyageId = ct.VoyageId "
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
CREATE TABLE [{{schema}}].[Customers] (
    [CustomerId]   INT             NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [City]         NVARCHAR(60)    NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[Products] (
    [ProductId]    INT             NOT NULL,
    [Name]         NVARCHAR(100)   NOT NULL,
    [UnitPrice]    DECIMAL(18,2)   NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId])
);
GO
CREATE TABLE [{{schema}}].[Orders] (
    [OrderId]      INT             NOT NULL,
    [CustomerId]   INT             NOT NULL,
    [PlacedAt]     DATETIME2(7)    NOT NULL,
    [Total]        DECIMAL(18,2)   NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_Orders_Customers] FOREIGN KEY ([CustomerId])
        REFERENCES [{{schema}}].[Customers] ([CustomerId])
);
GO
CREATE TABLE [{{schema}}].[OrderLines] (
    [LineId]       INT             NOT NULL,
    [OrderId]      INT             NOT NULL,
    [ProductId]    INT             NOT NULL,
    [Quantity]     INT             NOT NULL,
    CONSTRAINT [PK_OrderLines] PRIMARY KEY ([LineId]),
    CONSTRAINT [FK_OrderLines_Orders] FOREIGN KEY ([OrderId])
        REFERENCES [{{schema}}].[Orders] ([OrderId]),
    CONSTRAINT [FK_OrderLines_Products] FOREIGN KEY ([ProductId])
        REFERENCES [{{schema}}].[Products] ([ProductId])
);
GO
```

## The input

FILE: Customer.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {
    @Id
    @Column(name = "CustomerId")
    private Integer customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "City", length = 60)
    private String city;

    @OneToMany(mappedBy = "customer")
    private List<Order> orders = new ArrayList<>();
}
```

FILE: Product.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Products", schema = "{{schema}}")
public class Product {
    @Id
    @Column(name = "ProductId")
    private Integer productId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 2)
    private BigDecimal unitPrice;
}
```

FILE: Order.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {
    @Id
    @Column(name = "OrderId")
    private Integer orderId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CustomerId", nullable = false)
    private Customer customer;

    @Column(name = "PlacedAt", nullable = false, columnDefinition = "datetime2(7)")
    private LocalDateTime placedAt;

    @Column(name = "Total", nullable = false, precision = 18, scale = 2)
    private BigDecimal total;

    @OneToMany(mappedBy = "order")
    private List<OrderLine> lines = new ArrayList<>();
}
```

FILE: OrderLine.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "OrderLines", schema = "{{schema}}")
public class OrderLine {
    @Id
    @Column(name = "LineId")
    private Integer lineId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "OrderId", nullable = false)
    private Order order;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ProductId", nullable = false)
    private Product product;

    @Column(name = "Quantity", nullable = false)
    private int quantity;
}
```

FILE: FindCustomersWithLargeOrders.jpql
```jpql
select c
from Customer c
join c.orders o
where o.total >= 1000
```

FILE: FindProductsInBulkLines.jpql
```jpql
select p
from OrderLine l
join l.product p
where l.quantity >= 5
```

FILE: FindCustomersWithSmallOrders.jpql
```jpql
select c
from Customer c
join Order o on o.customer = c
where o.total < 500
```

FILE: FindCustomersBuyingChisels.jpql
```jpql
select c
from Customer c, OrderLine l
where l.order.customer = c
  and l.product.name = 'Chisel'
```

FILE: FindOrdersPlacedSince.jpql
```jpql
select o.orderId as orderId, o.total as total
from Order o
where o.placedAt >= :since
```

FILE: FindOrdersPlacedAt.jpql
```jpql
select o.orderId as orderId, o.customer.name as customerName
from Order o
where o.placedAt = :placedAt
```

FILE: FindOrderCountsPerCustomer.jpql
```jpql
select c.customerId as customerId, count(o) as orderCount
from Customer c
left join c.orders o
group by c.customerId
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
