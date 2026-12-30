Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

````markdown
You are given the data-access code of an application written for Hibernate ORM 7.4.5.Final. Translate it into NHibernate 5.7.0, so that the translated code maps the same tables and its queries return the same rows from the same database.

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

The JPQL of each `.jpql` file is one query of the application, run by `em.createQuery(text)` with its parameters set and listed with `getResultList()`; the target method is named after the file. Each query method takes the open session (`ISession session`) first and then one parameter for each named parameter of its JPQL, under that name (`FindCustomersInCity` takes `city`, a string; `FindProductsTagged` takes `tag`, a string; `FindProductsAbovePrice` takes `minPrice`, a decimal). A query that selects several values returns one row per result row, an `object[]` whose values stand in the order of the select list (a LINQ query returns objects whose members carry the names of its aliases); a query that selects one value returns that value. The caller compiles the translation, lists every query and compares its rows, value by value, with the rows the JPQL returns through Hibernate over the same data.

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
CREATE TABLE [{{schema}}].[ShopParties] (
    [PartyId]      INT            NOT NULL,
    [PartyType]    CHAR(1)        NOT NULL,
    [Name]         NVARCHAR(100)  NOT NULL,
    [CreditLimit]  DECIMAL(18,2)  NULL,
    [SupplierSku]  VARCHAR(32)    NULL,
    CONSTRAINT [PK_ShopParties] PRIMARY KEY ([PartyId])
);
GO

CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]      INT            NOT NULL,
    [CustomerNumber]  INT            NOT NULL,
    [Name]            NVARCHAR(100)  NOT NULL,
    [ShipStreet]      NVARCHAR(100)  NULL,
    [ShipCity]        NVARCHAR(50)   NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [UQ_ShopCustomers_CustomerNumber] UNIQUE ([CustomerNumber])
);
GO

CREATE TABLE [{{schema}}].[ShopOrders] (
    [OrderId]      INT            NOT NULL,
    [CustomerId]   INT            NOT NULL,
    [Amount]       DECIMAL(18,2)  NOT NULL,
    [IsCancelled]  BIT            NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_ShopOrders_ShopCustomers] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopInvoices] (
    [InvoiceId]       INT            NOT NULL,
    [CustomerNumber]  INT            NOT NULL,
    [Amount]          DECIMAL(18,2)  NOT NULL,
    CONSTRAINT [PK_ShopInvoices] PRIMARY KEY ([InvoiceId]),
    CONSTRAINT [FK_ShopInvoices_ShopCustomers] FOREIGN KEY ([CustomerNumber]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerNumber])
);
GO

CREATE TABLE [{{schema}}].[ShopProducts] (
    [ProductId]       INT            NOT NULL,
    [ProductName]     NVARCHAR(100)  NOT NULL,
    [UnitPrice]       DECIMAL(18,2)  NOT NULL,
    [IsDiscontinued]  BIT            NOT NULL,
    CONSTRAINT [PK_ShopProducts] PRIMARY KEY ([ProductId])
);
GO

CREATE TABLE [{{schema}}].[ShopProductTags] (
    [ProductId]  INT          NOT NULL,
    [Tag]        VARCHAR(32)  NOT NULL,
    CONSTRAINT [PK_ShopProductTags] PRIMARY KEY ([ProductId], [Tag]),
    CONSTRAINT [FK_ShopProductTags_ShopProducts] FOREIGN KEY ([ProductId]) REFERENCES [{{schema}}].[ShopProducts] ([ProductId])
);
GO
```

## The input

FILE: ShopParty.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.DiscriminatorColumn;
import jakarta.persistence.DiscriminatorType;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Inheritance;
import jakarta.persistence.InheritanceType;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopParties", schema = "{{schema}}")
@Inheritance(strategy = InheritanceType.SINGLE_TABLE)
@DiscriminatorColumn(name = "PartyType", discriminatorType = DiscriminatorType.STRING, length = 1)
public abstract class ShopParty {
    @Id
    @Column(name = "PartyId")
    private Integer PartyId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;
}
```

FILE: ShopBuyer.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.DiscriminatorValue;
import jakarta.persistence.Entity;
import java.math.BigDecimal;

@Entity
@DiscriminatorValue("B")
public class ShopBuyer extends ShopParty {
    @Column(name = "CreditLimit", precision = 18, scale = 2)
    private BigDecimal CreditLimit;
}
```

FILE: ShopVendor.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.DiscriminatorValue;
import jakarta.persistence.Entity;

@Entity
@DiscriminatorValue("V")
public class ShopVendor extends ShopParty {
    @Column(name = "SupplierSku", length = 32)
    private String SupplierSku;
}
```

FILE: ShopAddress.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Embeddable;

@Embeddable
public class ShopAddress {
    @Column(name = "ShipStreet", length = 100)
    private String Street;

    @Column(name = "ShipCity", length = 50)
    private String City;
}
```

FILE: ShopCustomer.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Embedded;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.List;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer implements Serializable {
    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "CustomerNumber", nullable = false, unique = true)
    private Integer CustomerNumber;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Embedded
    private ShopAddress ShipTo;

    @OneToMany(mappedBy = "Customer")
    private List<ShopOrder> Orders;
}
```

FILE: ShopOrder.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
public class ShopOrder {
    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CustomerId")
    private ShopCustomer Customer;

    @Column(name = "Amount", nullable = false, precision = 18, scale = 2)
    private BigDecimal Amount;

    @Column(name = "IsCancelled", nullable = false)
    private boolean IsCancelled;
}
```

FILE: ShopInvoice.java
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "ShopInvoices", schema = "{{schema}}")
public class ShopInvoice {
    @Id
    @Column(name = "InvoiceId")
    private Integer InvoiceId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CustomerNumber", referencedColumnName = "CustomerNumber")
    private ShopCustomer Customer;

    @Column(name = "Amount", nullable = false, precision = 18, scale = 2)
    private BigDecimal Amount;
}
```

FILE: ShopProduct.java
```java
package Shop;

import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.util.HashSet;
import java.util.Set;
import org.hibernate.annotations.SQLRestriction;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
@SQLRestriction("IsDiscontinued = 0")
public class ShopProduct {
    @Id
    @Column(name = "ProductId")
    private Integer ProductId;

    @Column(name = "ProductName", nullable = false, length = 100)
    private String ProductName;

    @Column(name = "UnitPrice", nullable = false, precision = 18, scale = 2)
    private BigDecimal UnitPrice;

    @Column(name = "IsDiscontinued", nullable = false)
    private boolean IsDiscontinued;

    @ElementCollection
    @CollectionTable(name = "ShopProductTags", schema = "{{schema}}", joinColumns = @JoinColumn(name = "ProductId"))
    @Column(name = "Tag", length = 32)
    private Set<String> Tags = new HashSet<>();
}
```

FILE: FindBuyers.jpql
```jpql
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit
from ShopBuyer b
```

FILE: FindCustomersInCity.jpql
```jpql
select c.CustomerId as CustomerId, c.ShipTo.Street as Street
from ShopCustomer c
where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.jpql
```jpql
select i.InvoiceId as InvoiceId, c.Name as Name
from ShopInvoice i
    join i.Customer c
```

FILE: FindProductsTagged.jpql
```jpql
select distinct p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
    join p.Tags t
where t = :tag
```

FILE: FindProductsAbovePrice.jpql
```jpql
select p.ProductId as ProductId, p.ProductName as ProductName
from ShopProduct p
where p.UnitPrice > :minPrice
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
FILE: ShopParty.cs | CSharpEntity
```csharp
namespace Shop;

public abstract class ShopParty
{
    public virtual int PartyId { get; set; }

    public virtual string Name { get; set; } = string.Empty;
}
```

FILE: ShopBuyer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopBuyer : ShopParty
{
    public virtual decimal? CreditLimit { get; set; }
}
```

FILE: ShopVendor.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopVendor : ShopParty
{
    public virtual string? SupplierSku { get; set; }
}
```

FILE: ShopAddress.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopAddress
{
    public virtual string? Street { get; set; }

    public virtual string? City { get; set; }
}
```

FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual int CustomerNumber { get; set; }

    public virtual string Name { get; set; } = string.Empty;

    public virtual ShopAddress? ShipTo { get; set; }

    public virtual IList<ShopOrder> Orders { get; set; } = new List<ShopOrder>();
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int OrderId { get; set; }

    public virtual ShopCustomer Customer { get; set; } = null!;

    public virtual decimal Amount { get; set; }

    public virtual bool IsCancelled { get; set; }
}
```

FILE: ShopInvoice.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopInvoice
{
    public virtual int InvoiceId { get; set; }

    public virtual ShopCustomer Customer { get; set; } = null!;

    public virtual decimal Amount { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }

    public virtual string ProductName { get; set; } = string.Empty;

    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }

    public virtual ISet<string> Tags { get; set; } = new HashSet<string>();
}
```

FILE: ShopMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopParty, CallerAssembly"
         table="ShopParties"
         schema="{{schema}}"
         abstract="true">
    <id name="PartyId" column="PartyId" type="Int32">
      <generator class="assigned" />
    </id>
    <discriminator column="PartyType" type="AnsiString" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <subclass name="Shop.ShopBuyer, CallerAssembly" discriminator-value="B">
      <property name="CreditLimit" column="CreditLimit" type="Decimal" precision="18" scale="2" />
    </subclass>
    <subclass name="Shop.ShopVendor, CallerAssembly" discriminator-value="V">
      <property name="SupplierSku" column="SupplierSku" type="AnsiString" length="32" />
    </subclass>
  </class>

  <class name="Shop.ShopCustomer, CallerAssembly"
         table="ShopCustomers"
         schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CustomerNumber" column="CustomerNumber" type="Int32" not-null="true" unique="true" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <component name="ShipTo" class="Shop.ShopAddress, CallerAssembly">
      <property name="Street" column="ShipStreet" type="String" length="100" />
      <property name="City" column="ShipCity" type="String" length="50" />
    </component>
    <bag name="Orders" inverse="true" lazy="true">
      <key column="CustomerId" not-null="true" />
      <one-to-many class="Shop.ShopOrder, CallerAssembly" />
    </bag>
  </class>

  <class name="Shop.ShopOrder, CallerAssembly"
         table="ShopOrders"
         schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer"
                 class="Shop.ShopCustomer, CallerAssembly"
                 column="CustomerId"
                 not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopInvoice, CallerAssembly"
         table="ShopInvoices"
         schema="{{schema}}">
    <id name="InvoiceId" column="InvoiceId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer"
                 class="Shop.ShopCustomer, CallerAssembly"
                 column="CustomerNumber"
                 property-ref="CustomerNumber"
                 not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" precision="18" scale="2" not-null="true" />
  </class>

  <class name="Shop.ShopProduct, CallerAssembly"
         table="ShopProducts"
         schema="{{schema}}"
         where="IsDiscontinued = 0">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="2" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
    <set name="Tags"
         table="ShopProductTags"
         schema="{{schema}}"
         lazy="true">
      <key column="ProductId" not-null="true" />
      <element column="Tag" type="AnsiString" length="32" not-null="true" />
    </set>
  </class>
</hibernate-mapping>
```

FILE: FindBuyers.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindBuyersQuery
{
    public static IQuery FindBuyers(ISession session)
    {
        const string hql = "select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from Shop.ShopBuyer b";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindBuyers.hql | HqlQuery
```text
select b.PartyId as PartyId, b.Name as Name, b.CreditLimit as CreditLimit from Shop.ShopBuyer b
```

FILE: FindCustomersInCity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCustomersInCityQuery
{
    public static IQuery FindCustomersInCity(ISession session, string city)
    {
        const string hql = "select c.CustomerId as CustomerId, c.ShipTo.Street as Street from Shop.ShopCustomer c where c.ShipTo.City = :city";
        return session.CreateQuery(hql).SetParameter("city", city);
    }
}
```

FILE: FindCustomersInCity.hql | HqlQuery
```text
select c.CustomerId as CustomerId, c.ShipTo.Street as Street from Shop.ShopCustomer c where c.ShipTo.City = :city
```

FILE: FindInvoicesWithCustomer.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInvoicesWithCustomerQuery
{
    public static IQuery FindInvoicesWithCustomer(ISession session)
    {
        const string hql = "select i.InvoiceId as InvoiceId, c.Name as Name from Shop.ShopInvoice i join i.Customer c";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInvoicesWithCustomer.hql | HqlQuery
```text
select i.InvoiceId as InvoiceId, c.Name as Name from Shop.ShopInvoice i join i.Customer c
```

FILE: FindProductsTagged.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsTaggedQuery
{
    public static IQuery FindProductsTagged(ISession session, string tag)
    {
        const string hql = "select distinct p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p join p.Tags t where p.IsDiscontinued = false and t = :tag";
        return session.CreateQuery(hql).SetParameter("tag", tag);
    }
}
```

FILE: FindProductsTagged.hql | HqlQuery
```text
select distinct p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p join p.Tags t where p.IsDiscontinued = false and t = :tag
```

FILE: FindProductsAbovePrice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductsAbovePriceQuery
{
    public static IQuery FindProductsAbovePrice(ISession session, decimal minPrice)
    {
        const string hql = "select p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p where p.UnitPrice > :minPrice and p.IsDiscontinued = false";
        return session.CreateQuery(hql).SetParameter("minPrice", minPrice);
    }
}
```

FILE: FindProductsAbovePrice.hql | HqlQuery
```text
select p.ProductId as ProductId, p.ProductName as ProductName from Shop.ShopProduct p where p.UnitPrice > :minPrice and p.IsDiscontinued = false
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model name and version not disclosed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder assembly name CallerAssembly in assembly-qualified HBM class names is replaced by the caller's actual assembly name; the hibernate-mapping root has no assembly attribute.",
    "Java wrapper types over non-null primary and foreign keys are represented as C# int values, while nullable database columns are represented with nullable C# types.",
    "SQL Server nvarchar columns use NHibernate String types, and varchar columns use NHibernate AnsiString types.",
    "The ShopAddress embeddable is represented as a C# component class in a CSharpEntity file because the output roles provide no separate embeddable role.",
    "The SQLRestriction on ShopProduct is mapped with the HBM class where attribute and is also stated explicitly in the two product HQL queries.",
    "The C# query files contain the same HQL text as their companion .hql files so that each C# file compiles independently.",
    "HQL uses fully qualified mapped class names to avoid dependence on HQL imports or short-name resolution."
  ]
}
```
````

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

The check gave the verdict `not accepted` and reached level 2 of 3 (0 unreadable, 1 every file read, 2 compiled, 3 the framework accepted the mapping and built the queries).

Errors of the compiler and the framework:
- building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class Shop.ShopParty, CallerAssembly not found ---> FileNotFoundException: Could not load file or assembly 'CallerAssembly, Culture=neutral, PublicKeyToken=null'. The system cannot find the file specified.

Queries:
- `FindBuyers`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class Shop.ShopParty, CallerAssembly not found ---> FileNotFoundException: Could not load file or assembly 'CallerAssembly, Culture=neutral, PublicKeyToken=null'. The system cannot find the file specified.
- `FindCustomersInCity`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class Shop.ShopParty, CallerAssembly not found ---> FileNotFoundException: Could not load file or assembly 'CallerAssembly, Culture=neutral, PublicKeyToken=null'. The system cannot find the file specified.
- `FindInvoicesWithCustomer`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class Shop.ShopParty, CallerAssembly not found ---> FileNotFoundException: Could not load file or assembly 'CallerAssembly, Culture=neutral, PublicKeyToken=null'. The system cannot find the file specified.
- `FindProductsTagged`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class Shop.ShopParty, CallerAssembly not found ---> FileNotFoundException: Could not load file or assembly 'CallerAssembly, Culture=neutral, PublicKeyToken=null'. The system cannot find the file specified.
- `FindProductsAbovePrice`: failed. building the session factory: MappingException: Could not compile the mapping document: (string) ---> MappingException: persistent class Shop.ShopParty, CallerAssembly not found ---> FileNotFoundException: Could not load file or assembly 'CallerAssembly, Culture=neutral, PublicKeyToken=null'. The system cannot find the file specified.

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
