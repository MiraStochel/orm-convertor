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

## Where such a translation fails

The harmful failure of such a translation is not code that is refused. It is code that runs and returns other rows than the source query, while nobody is told. It mostly comes from a belief about how Hibernate ORM, Dapper or the database behaves that does not hold for the version named here.

Before you answer, go through the translation query by query and mapping by mapping:

1. Find every behaviour of Hibernate ORM 7.4.5.Final, of Dapper 2.1.79 and of the database that the equality of the rows rests on and that this message does not state.
2. Ask of each whether you are certain of it for that version. Where you are not, write the translation so that it does not rest on it, if you can.
3. Where it still rests on something you are not certain of, write that into `assumptions`: the name of the query, the behaviour you assumed, and how the rows would differ if it does not hold.
4. Never state such a behaviour as a fact because it sounds familiar. For a query that rests on nothing uncertain, write no assumption: a warning on every query warns of nothing.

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
