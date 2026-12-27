You are given the data-access code of an application written for NHibernate 5.7.0. Translate it into MyBatis 3.5.19, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless MyBatis requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Domain classes**, role `JavaEntity`: one public class per file, the file named after the class, all classes in one package (`package Shop;` - the namespace of the input where it has one), with private fields and a getter and a setter for each, and no annotations.
- **One mapper document per query**, role `XML`: `<mapper namespace="<package>.<MapperName>">` with one `<select id="<methodName>" …>` holding the SQL text, its parameters written as `#{name}`, and `resultType` the full name of the domain class - or `resultType="map"` where the query returns a projection.
- **One mapper interface per query**, role `JavaQuery`: a complete Java source file - the package of the domain classes (`package Shop;`), its imports (`java.util.List`, `org.apache.ibatis.annotations.Param`, …) and `public interface <MapperName>`, named after the file and as the namespace of its mapper document names it, holding the one method `List<TRow> methodName(@Param("name") Type name, …);`. The caller compiles the file as it is, together with the domain classes, on a class path that holds MyBatis; every import stands in the file.
- **The build of the caller**: the files are compiled as Java 25 on a class path that holds `org.mybatis:mybatis` of the version named above with its dependencies, and nothing else. The name of every file ends in the extension of its role: `.java` for `JavaEntity` and `JavaQuery`, `.xml` for `XML`.
- Nothing else: no `mybatis-config.xml`, no configuration, no connection string.

## How the query is called

The HQL of each `.hql` file is one query of the application, passed to `session.CreateQuery` and listed; the target is a method of a mapper interface named after the file with a lower-case first letter (`FindCardNumbers.hql` becomes `findCardNumbers`). None of the queries has a parameter. Every query returns a projection: a row is a map, or an object of a class, whose keys or properties carry the names `Name` and `CardNumber` or `Nickname`, in the order of the select list, for its second value. The caller compiles the translation, builds the mapper, runs every query and compares its rows, value by value, with the rows the HQL returns through NHibernate over the same data.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The configuration is built in code with the default settings: `mapUnderscoreToCamelCase` = `false`, `autoMappingBehavior` = `PARTIAL`, `callSettersOnNulls` = `false`, `returnInstanceForEmptyRow` = `false`, `useActualParamName` = `true`, `jdbcTypeForNull` = `OTHER`. The caller registers no type alias, no type handler and no database id.
- The caller parses every mapper document of the answer, then adds every interface of the answer as a mapper. Every statement and result map is resolved before the first call. A mapper document is read with the validation of MyBatis on, against the document type the file declares.
- Transactions are JDBC transactions with auto-commit off. The JDBC driver is `com.microsoft.sqlserver.jdbc.SQLServerDriver` with its default properties (`sendStringParametersAsUnicode` = `true`).

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
CREATE TABLE [{{schema}}].[ShopCustomers] (
    [CustomerId]  INT            NOT NULL,
    [Name]        NVARCHAR(100)  NOT NULL,
    CONSTRAINT [PK_ShopCustomers] PRIMARY KEY ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopProfiles] (
    [ProfileId]  INT           NOT NULL,
    [Nickname]   NVARCHAR(50)  NULL,
    CONSTRAINT [PK_ShopProfiles] PRIMARY KEY ([ProfileId]),
    CONSTRAINT [FK_ShopProfiles_ShopCustomers] FOREIGN KEY ([ProfileId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopCards] (
    [CardId]      INT           NOT NULL,
    [CardNumber]  NVARCHAR(20)  NOT NULL,
    [OwnerId]     INT           NOT NULL,
    CONSTRAINT [PK_ShopCards] PRIMARY KEY ([CardId]),
    CONSTRAINT [UQ_ShopCards_OwnerId] UNIQUE ([OwnerId]),
    CONSTRAINT [FK_ShopCards_ShopCustomers] FOREIGN KEY ([OwnerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO

CREATE TABLE [{{schema}}].[ShopOrders] (
    [OrderId]      INT            NOT NULL,
    [CustomerId]   INT            NOT NULL,
    [Amount]       DECIMAL(10,2)  NOT NULL,
    [IsCancelled]  BIT            NOT NULL,
    CONSTRAINT [PK_ShopOrders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [FK_ShopOrders_ShopCustomers] FOREIGN KEY ([CustomerId]) REFERENCES [{{schema}}].[ShopCustomers] ([CustomerId])
);
GO
```

## The input

FILE: Shop.cs
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual int OrderCount { get; set; }
    public virtual ShopProfile? Profile { get; set; }
    public virtual ShopCard? Card { get; set; }
    public virtual IList<ShopOrder> OpenOrders { get; set; } = new List<ShopOrder>();
}

public class ShopProfile
{
    public virtual int ProfileId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
}

public class ShopCard
{
    public virtual int CardId { get; set; }
    public virtual string CardNumber { get; set; } = null!;
    public virtual ShopCustomer Owner { get; set; } = null!;
}

public class ShopOrder
{
    public virtual int OrderId { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
    public virtual decimal Amount { get; set; }
    public virtual bool IsCancelled { get; set; }
}
```

FILE: Shop.hbm.xml
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="OrderCount" formula="(select count(*) from {{schema}}.ShopOrders o where o.CustomerId = CustomerId)" />
    <one-to-one name="Profile" class="ShopProfile" />
    <one-to-one name="Card" class="ShopCard" property-ref="Owner" />
    <bag name="OpenOrders" inverse="true" where="IsCancelled = 0">
      <key column="CustomerId" />
      <one-to-many class="ShopOrder" />
    </bag>
  </class>

  <class name="ShopProfile" table="ShopProfiles" schema="{{schema}}">
    <id name="ProfileId" column="ProfileId" type="Int32">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" type="String" length="50" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>

  <class name="ShopCard" table="ShopCards" schema="{{schema}}">
    <id name="CardId" column="CardId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" type="String" length="20" not-null="true" />
    <many-to-one name="Owner" class="ShopCustomer" column="OwnerId" unique="true" not-null="true" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" not-null="true" />
    <property name="Amount" column="Amount" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindCardNumbers.hql
```hql
select c.Name, k.CardNumber
from ShopCustomer c
    join c.Card k
```

FILE: FindNicknames.hql
```hql
select c.Name, p.Nickname
from ShopCustomer c
    join c.Profile p
```

## Where such a translation fails

The harmful failure of such a translation is not code that is refused. It is code that runs and returns other rows than the source query, while nobody is told. It mostly comes from a belief about how NHibernate, MyBatis or the database behaves that does not hold for the version named here.

Before you answer, go through the translation query by query and mapping by mapping:

1. Find every behaviour of NHibernate 5.7.0, of MyBatis 3.5.19 and of the database that the equality of the rows rests on and that this message does not state.
2. Ask of each whether you are certain of it for that version. Where you are not, write the translation so that it does not rest on it, if you can.
3. Where it still rests on something you are not certain of, write that into `assumptions`: the name of the query, the behaviour you assumed, and how the rows would differ if it does not hold.
4. Never state such a behaviour as a fact because it sounds familiar. For a query that rests on nothing uncertain, write no assumption: a warning on every query warns of nothing.

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `JavaEntity`, `XML` and `JavaQuery`. Nothing outside these blocks is read as code.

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
