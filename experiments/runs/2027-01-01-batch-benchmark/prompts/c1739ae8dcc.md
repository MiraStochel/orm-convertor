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

Each query method takes the open session (`ISession session`) first and then one parameter for each parameter of its source query, under the name the source gives it. The caller compiles the translation, runs every query below and compares its rows with the rows the source query returns over the same data.

- `Fiben201`: The caller passes the open session (`ISession session`) and no other argument. It reads every row of the result by these fields, in this order: `oPerson_hasPersonName`, `oListedSecurity_hasTickerSymbol`, `oListedSecurity_hasLegalName`, `oHolding_hasCount`, `oHolding_hasDescription`. The query returns a projection: in HQL the `select` clause lists these fields in this order and each row comes back as an array of them; in the LINQ form each element is an object whose members carry these names. The order of the rows is not compared.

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
CREATE TABLE [{{schema}}].[CONTRACT] (
    [CONTRACTID] BIGINT NOT NULL,
    [HASCONTRACTPARTY] BIGINT NULL,
    [ISMANAGEDBY] BIGINT NULL,
    [HASEFFECTIVEDATE] DATETIME2(6) NULL,
    [HASPOSITION] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASEXPIRATIONDATE] DATETIME2(6) NULL,
    [HASTITLE] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_CONTRACT] PRIMARY KEY ([CONTRACTID])
);
GO
CREATE TABLE [{{schema}}].[CONTRACTPARTY] (
    [CONTRACTPARTYID] BIGINT NOT NULL,
    CONSTRAINT [PK_CONTRACTPARTY] PRIMARY KEY ([CONTRACTPARTYID])
);
GO
CREATE TABLE [{{schema}}].[CORPORATION] (
    [CORPORATIONID] BIGINT NOT NULL,
    [ISCLASSIFIEDBY] BIGINT NULL,
    [ISDOMICILEDIN] BIGINT NULL,
    [HASTICKERSYMBOL] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASLEGALNAME] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_CORPORATION] PRIMARY KEY ([CORPORATIONID])
);
GO
CREATE TABLE [{{schema}}].[FINANCIALSERVICEACCOUNT] (
    [FINANCIALSERVICEACCOUNTID] BIGINT NOT NULL,
    [ISOWNEDBY] BIGINT NULL,
    [ISMANAGEDBY] BIGINT NULL,
    [HASACCOUNTNUMBER] INT NULL,
    [HASSTARTDATE] DATETIME2(6) NULL,
    CONSTRAINT [PK_FINANCIALSERVICEACCOUNT] PRIMARY KEY ([FINANCIALSERVICEACCOUNTID])
);
GO
CREATE TABLE [{{schema}}].[HOLDING] (
    [HOLDINGID] BIGINT NOT NULL,
    [ISHELDBY] BIGINT NULL,
    [REFERSTO] BIGINT NULL,
    [HASDESCRIPTION] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASCOUNT] FLOAT NULL,
    CONSTRAINT [PK_HOLDING] PRIMARY KEY ([HOLDINGID])
);
GO
CREATE TABLE [{{schema}}].[LISTEDSECURITY] (
    [LISTEDSECURITYID] BIGINT NOT NULL,
    [HASLASTTRADEDVALUE] BIGINT NULL,
    [HASLISTINGDATE] DATETIME2(6) NULL,
    [HASTICKERSYMBOL] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASLEGALNAME] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_LISTEDSECURITY] PRIMARY KEY ([LISTEDSECURITYID])
);
GO
CREATE TABLE [{{schema}}].[PERSON] (
    [PERSONID] BIGINT NOT NULL,
    [HASPLACEOFBIRTH] BIGINT NULL,
    [HASCITIZENSHIP] BIGINT NULL,
    [HASGENDER] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASDATEOFBIRTH] DATETIME2(6) NULL,
    [HASPERSONNAME] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASLASTNAME] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASFIRSTNAME] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASMIDDLENAMEORINITIAL] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_PERSON] PRIMARY KEY ([PERSONID])
);
GO
CREATE TABLE [{{schema}}].[SECURITY] (
    [SECURITYID] BIGINT NOT NULL,
    [ISTRADEDON] BIGINT NULL,
    [ISPROVIDEDBY] BIGINT NULL,
    CONSTRAINT [PK_SECURITY] PRIMARY KEY ([SECURITYID])
);
GO
ALTER TABLE [{{schema}}].[CONTRACT] ADD CONSTRAINT [FK_CONTRACT_HASCONTRACTPARTY_CONTRACTPARTY] FOREIGN KEY ([HASCONTRACTPARTY]) REFERENCES [{{schema}}].[CONTRACTPARTY] ([CONTRACTPARTYID]);
GO
ALTER TABLE [{{schema}}].[CONTRACT] ADD CONSTRAINT [FK_CONTRACT_ISMANAGEDBY_CORPORATION] FOREIGN KEY ([ISMANAGEDBY]) REFERENCES [{{schema}}].[CORPORATION] ([CORPORATIONID]);
GO
ALTER TABLE [{{schema}}].[CONTRACTPARTY] ADD CONSTRAINT [FK_PERSON_CONTRACTPARTY] FOREIGN KEY ([CONTRACTPARTYID]) REFERENCES [{{schema}}].[PERSON] ([PERSONID]);
GO
ALTER TABLE [{{schema}}].[FINANCIALSERVICEACCOUNT] ADD CONSTRAINT [FK_FINANCIALSERVICEACCOUNT_ISMANAGEDBY_PERSON] FOREIGN KEY ([ISMANAGEDBY]) REFERENCES [{{schema}}].[PERSON] ([PERSONID]);
GO
ALTER TABLE [{{schema}}].[FINANCIALSERVICEACCOUNT] ADD CONSTRAINT [FK_FINANCIALSERVICEACCOUNT_ISOWNEDBY_PERSON] FOREIGN KEY ([ISOWNEDBY]) REFERENCES [{{schema}}].[PERSON] ([PERSONID]);
GO
ALTER TABLE [{{schema}}].[HOLDING] ADD CONSTRAINT [FK_HOLDING_ISHELDBY_FINANCIALSERVICEACCOUNT] FOREIGN KEY ([ISHELDBY]) REFERENCES [{{schema}}].[FINANCIALSERVICEACCOUNT] ([FINANCIALSERVICEACCOUNTID]);
GO
ALTER TABLE [{{schema}}].[HOLDING] ADD CONSTRAINT [FK_HOLDING_REFERSTO_LISTEDSECURITY] FOREIGN KEY ([REFERSTO]) REFERENCES [{{schema}}].[LISTEDSECURITY] ([LISTEDSECURITYID]);
GO
ALTER TABLE [{{schema}}].[LISTEDSECURITY] ADD CONSTRAINT [FK_SECURITY_LISTEDSECURITY] FOREIGN KEY ([LISTEDSECURITYID]) REFERENCES [{{schema}}].[SECURITY] ([SECURITYID]);
GO
ALTER TABLE [{{schema}}].[SECURITY] ADD CONSTRAINT [FK_SECURITY_ISPROVIDEDBY_CORPORATION] FOREIGN KEY ([ISPROVIDEDBY]) REFERENCES [{{schema}}].[CORPORATION] ([CORPORATIONID]);
GO
```

## The input

FILE: CONTRACT.cs
```csharp
namespace Fiben;

public class CONTRACT
{
    public long CONTRACTID { get; set; }

    public long? HASCONTRACTPARTY { get; set; }

    public long? ISMANAGEDBY { get; set; }

    public DateTime? HASEFFECTIVEDATE { get; set; }

    public string? HASPOSITION { get; set; }

    public DateTime? HASEXPIRATIONDATE { get; set; }

    public string? HASTITLE { get; set; }
}
```

FILE: CONTRACTPARTY.cs
```csharp
namespace Fiben;

public class CONTRACTPARTY
{
    public long CONTRACTPARTYID { get; set; }
}
```

FILE: CORPORATION.cs
```csharp
namespace Fiben;

public class CORPORATION
{
    public long CORPORATIONID { get; set; }

    public long? ISCLASSIFIEDBY { get; set; }

    public long? ISDOMICILEDIN { get; set; }

    public string? HASTICKERSYMBOL { get; set; }

    public string? HASLEGALNAME { get; set; }
}
```

FILE: FINANCIALSERVICEACCOUNT.cs
```csharp
namespace Fiben;

public class FINANCIALSERVICEACCOUNT
{
    public long FINANCIALSERVICEACCOUNTID { get; set; }

    public long? ISOWNEDBY { get; set; }

    public long? ISMANAGEDBY { get; set; }

    public int? HASACCOUNTNUMBER { get; set; }

    public DateTime? HASSTARTDATE { get; set; }
}
```

FILE: HOLDING.cs
```csharp
namespace Fiben;

public class HOLDING
{
    public long HOLDINGID { get; set; }

    public long? ISHELDBY { get; set; }

    public long? REFERSTO { get; set; }

    public string? HASDESCRIPTION { get; set; }

    public double? HASCOUNT { get; set; }
}
```

FILE: LISTEDSECURITY.cs
```csharp
namespace Fiben;

public class LISTEDSECURITY
{
    public long LISTEDSECURITYID { get; set; }

    public long? HASLASTTRADEDVALUE { get; set; }

    public DateTime? HASLISTINGDATE { get; set; }

    public string? HASTICKERSYMBOL { get; set; }

    public string? HASLEGALNAME { get; set; }
}
```

FILE: PERSON.cs
```csharp
namespace Fiben;

public class PERSON
{
    public long PERSONID { get; set; }

    public long? HASPLACEOFBIRTH { get; set; }

    public long? HASCITIZENSHIP { get; set; }

    public string? HASGENDER { get; set; }

    public DateTime? HASDATEOFBIRTH { get; set; }

    public string? HASPERSONNAME { get; set; }

    public string? HASLASTNAME { get; set; }

    public string? HASFIRSTNAME { get; set; }

    public string? HASMIDDLENAMEORINITIAL { get; set; }
}
```

FILE: SECURITY.cs
```csharp
namespace Fiben;

public class SECURITY
{
    public long SECURITYID { get; set; }

    public long? ISTRADEDON { get; set; }

    public long? ISPROVIDEDBY { get; set; }
}
```

FILE: Fiben201.sql
```sql
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oHolding.HASCOUNT AS oHolding_hasCount, oHolding.HASDESCRIPTION AS oHolding_hasDescription
FROM {{schema}}.HOLDING oHolding
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.SECURITY Security1 ON oListedSecurity.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN {{schema}}.CORPORATION oCorporation ON Security1.ISPROVIDEDBY=oCorporation.CORPORATIONID
  AND oCorporation.HASLEGALNAME NOT IN (
    SELECT oInnerCorporation.HASLEGALNAME AS oInnerCorporation_HASLEGALNAME
    FROM {{schema}}.CONTRACT oInnerContract
    INNER JOIN {{schema}}.CONTRACTPARTY oInnerContractParty ON oInnerContract.HASCONTRACTPARTY=oInnerContractParty.CONTRACTPARTYID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON oInnerContract.ISMANAGEDBY=oInnerCorporation.CORPORATIONID
    INNER JOIN {{schema}}.PERSON innerPerson1 ON oInnerContractParty.CONTRACTPARTYID=innerPerson1.PERSONID
    WHERE innerPerson1.HASPERSONNAME = oPerson.HASPERSONNAME
)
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
