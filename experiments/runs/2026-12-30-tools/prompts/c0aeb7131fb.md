You are given the data-access code of an application written for Hibernate ORM 7.4.5.Final. Translate it into NHibernate 5.7.0, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message, from what you already know and from what the tools of this request return (see "Tools" below). Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any tool other than the tools of this request. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. There will be no message from a person and no answer to a question: where something is unclear, decide, and write the assumption into the report. The only answers you get are the results of the tools you call.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless NHibernate requires another spelling.
6. Your final answer is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## Tools

This request defines two tools. Call them as often as you find useful, up to a limit on the calls of both together that a result names when it is reached.

- `check`: its one argument `reply` is a whole answer in the form given at the end of this message. The caller compiles the files of that answer against NHibernate 5.7.0, lets the framework accept the mapping, runs every query over test data and compares its rows with the rows the source query returns over the same data. The result names the level the answer reached, the errors of the compiler and the framework, and for every query whether it returned the same rows; it never shows the expected rows.
- `search_documentation`: its one argument `query` is the words to search for. The result is the passages of the documentation of NHibernate 5.7.0 that match the words best, found by a search by words without a model, each with its source and section; they may be irrelevant. Where no documentation of NHibernate is available, the result says so.

Your final answer is the whole document in the form given at the end of this message, written as plain text in a message without a tool call. Only that answer counts: an answer passed to a tool is not the final answer.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: public classes in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one) whose mapped properties are `public virtual`, with no attributes.
- **Mapping documents**, role `XML`: `hbm.xml` documents (`<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" …>`), one per entity class or one for all of them, the file name ending in `.hbm.xml`. The root element carries no `assembly` attribute: the caller's build supplies the name of its own assembly, and a name written into the document is replaced by it.
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using NHibernate;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static IQuery MethodName(ISession session, …)`, which returns `session.CreateQuery(hql)` with every parameter set and does not list it; beside it the HQL text alone as a file of role `HqlQuery` (`MethodName.hql`). Where you write the query with NHibernate's LINQ provider instead, the method is `public static IQueryable<TEntity> MethodName(ISession session, …)` over `session.Query<TEntity>()` (`using NHibernate.Linq;`), the role of the file is `CSharpLinqQuery`, and there is no HQL file. The caller compiles the file as it is, together with the entity files, in a project that references NHibernate and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file.
- Where you write a query as native SQL (`session.CreateSQLQuery`), add its SQL statement as one more file of role `SqlQuery`.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the package `NHibernate` of the version named above with its dependencies, and no other package. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity`, `CSharpQuery` and `CSharpLinqQuery`, `.xml` for `XML`, `.hql` for `HqlQuery`, `.sql` for `SqlQuery`.
- Nothing else: no session factory, no configuration, no connection string.

## How the query is called

The JPQL of each `.jpql` file is one query of the application, run by `em.createQuery(text)` and listed with `getResultList()`; the target method is named after the file. Each query method takes the open session (`ISession session`) first; none of the queries has a parameter. A query returns one row per result row, an `object[]` whose values stand in the order of the select list (a LINQ query returns objects whose members carry the names of its aliases). The caller compiles the translation, builds the session factory from the mapping documents, lists every query and compares its rows, value by value, with the rows the JPQL returns through Hibernate over the same data.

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
    [CustomerId]  INT            NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopCards] (
    [CardId]      INT           NOT NULL,
    [CardNumber]  NVARCHAR(20)  NOT NULL,
    [CustomerId]  INT           NOT NULL,
    CONSTRAINT [PK_ShopCards] PRIMARY KEY ([CardId]),
    CONSTRAINT [UQ_ShopCards_CustomerId] UNIQUE ([CustomerId]),
    CONSTRAINT [FK_ShopCards_ShopCustomers] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopProfiles] (
    [CustomerId]  INT           NOT NULL,
    [Nickname]    NVARCHAR(50)  NULL,
    CONSTRAINT [PK_ShopProfiles] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [FK_ShopProfiles_ShopCustomers] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrders] (
    [CompanyId]  INT           NOT NULL,
    [OrderId]    INT           NOT NULL,
    [PlacedBy]   NVARCHAR(50)  NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([CompanyId], [OrderId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrderNotes] (
    [OrderId]    INT            NOT NULL,
    [CompanyId]  INT            NOT NULL,
    [Text]       NVARCHAR(200)  NOT NULL,
    CONSTRAINT [PK_ShopOrderNotes] PRIMARY KEY ([OrderId], [CompanyId]),
    CONSTRAINT [FK_ShopOrderNotes_ShopOrders] FOREIGN KEY ([CompanyId], [OrderId]) REFERENCES [{{schema}}].[ShopOrders] ([CompanyId], [OrderId])
);
GO

CREATE TABLE [{{schema}}].[ShopShipments] (
    [ShipmentId]  INT           NOT NULL,
    [Carrier]     NVARCHAR(50)  NOT NULL,
    [OrderRef]    INT           NOT NULL,
    [CompanyRef]  INT           NOT NULL,
    CONSTRAINT [PK_ShopShipments] PRIMARY KEY ([ShipmentId]),
    CONSTRAINT [FK_ShopShipments_ShopOrders] FOREIGN KEY ([CompanyRef], [OrderRef]) REFERENCES [{{schema}}].[ShopOrders] ([CompanyId], [OrderId])
);
GO
```

## The input

FILE: ShopCustomer.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {
    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer")
    private ShopCard Card;

    @OneToOne(mappedBy = "Customer")
    private ShopProfile Profile;
}
```

FILE: ShopCard.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCards", schema = "{{schema}}")
public class ShopCard {
    @Id
    @Column(name = "CardId")
    private Integer CardId;

    @Column(name = "CardNumber", nullable = false, length = 20)
    private String CardNumber;

    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", nullable = false, unique = true)
    private ShopCustomer Customer;
}
```

FILE: ShopProfile.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {
    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @MapsId
    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId")
    private ShopCustomer Customer;
}
```

FILE: ShopOrder.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrder.Key.class)
public class ShopOrder {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "PlacedBy", nullable = false, length = 50)
    private String PlacedBy;

    @OneToOne(mappedBy = "Order")
    private ShopOrderNote Note;

    public static class Key implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;

        public Key() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId);
        }
    }
}
```

FILE: ShopOrderNote.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinColumns;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderNotes", schema = "{{schema}}")
@IdClass(ShopOrderNote.Key.class)
public class ShopOrderNote {
    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Column(name = "Text", nullable = false, length = 200)
    private String Text;

    @OneToOne(optional = false)
    @JoinColumns({
        @JoinColumn(name = "OrderId", referencedColumnName = "OrderId", insertable = false, updatable = false),
        @JoinColumn(name = "CompanyId", referencedColumnName = "CompanyId", insertable = false, updatable = false)
    })
    private ShopOrder Order;

    public static class Key implements Serializable {
        private Integer OrderId;
        private Integer CompanyId;

        public Key() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(CompanyId, other.CompanyId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(OrderId, CompanyId);
        }
    }
}
```

FILE: ShopShipment.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinColumns;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopShipments", schema = "{{schema}}")
public class ShopShipment {
    @Id
    @Column(name = "ShipmentId")
    private Integer ShipmentId;

    @Column(name = "Carrier", nullable = false, length = 50)
    private String Carrier;

    @ManyToOne(optional = false)
    @JoinColumns({
        @JoinColumn(name = "OrderRef", referencedColumnName = "OrderId"),
        @JoinColumn(name = "CompanyRef", referencedColumnName = "CompanyId")
    })
    private ShopOrder Order;
}
```

FILE: FindCardNumbers.jpql
```jpql
select c.Name as Name, k.CardNumber as CardNumber
from ShopCustomer c
    join c.Card k
```

FILE: FindNicknames.jpql
```jpql
select c.Name as Name, p.Nickname as Nickname
from ShopCustomer c
    join c.Profile p
```

FILE: FindOrderNotes.jpql
```jpql
select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
from ShopOrder o
    join o.Note n
```

FILE: FindShipmentOrders.jpql
```jpql
select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
from ShopShipment s
    join s.Order o
```

## The form of the answer

The whole final answer, and every answer passed to `check`, is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the answer itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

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

In the report, name the model you are. List every tool you or your interface used beyond the tools of this request, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. What the tools of this request returned is no source you consulted. List the assumptions you made.
