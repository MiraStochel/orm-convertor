You are given the data-access code of an application written for Dapper 2.1.79. Translate it into MyBatis 3.5.19, so that the translated code maps the same tables and its queries return the same rows from the same database.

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

Each mapper method takes one parameter for each parameter of its source query, under the name the source gives it. The caller compiles the translation, runs every query below and compares its rows with the rows the source query returns over the same data.

- `fiben233`: The caller calls the mapper method with no argument. It reads every row of the result by these fields, in this order: `oIndustrySectorClassifier_hasFormalName`, `oCorporation_hasLegalName`, `oRevenue_hasMetricValue`. The query returns a projection: each row is a map (`resultType="map"`) whose keys are these column labels. The order of the rows is not compared.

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
CREATE TABLE [{{schema}}].[CORPORATION] (
    [CORPORATIONID] BIGINT NOT NULL,
    [ISCLASSIFIEDBY] BIGINT NULL,
    [ISDOMICILEDIN] BIGINT NULL,
    [HASTICKERSYMBOL] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASLEGALNAME] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_CORPORATION] PRIMARY KEY ([CORPORATIONID])
);
GO
CREATE TABLE [{{schema}}].[ELEMENTOFFINANCIALSTATEMENT] (
    [ELEMENTOFFINANCIALSTATEMENTID] BIGINT NOT NULL,
    [HASMETRICYEARCALENDAR] BIGINT NULL,
    [HASMETRICSTARTDATE] DATE NULL,
    [HASDOCUMENTTYPE] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASMETRICENDQUARTER] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASUNIT] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [APPLICABLEPERIOD] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASUNIQUEIDENTIFIER] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASMETRICENDDATE] DATE NULL,
    [ISCOMPUTED] CHAR(5) COLLATE Latin1_General_100_BIN2 NULL,
    [HASMETRICVALUE] FLOAT NULL,
    [HASMETRICYEARFISCAL] BIGINT NULL,
    [HASURL] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASMETRICCONTEXTDIMENSIONS] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASMETRICSTARTQUARTER] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_ELEMENTOFFINANCIALSTATEMENT] PRIMARY KEY ([ELEMENTOFFINANCIALSTATEMENTID])
);
GO
CREATE TABLE [{{schema}}].[ELEMENTSOFFINANCIALREPORT] (
    [ELEMENTSOFFINANCIALREPORTID] BIGINT NOT NULL,
    [ISMEMBEROF] BIGINT NULL,
    CONSTRAINT [PK_ELEMENTSOFFINANCIALREPORT] PRIMARY KEY ([ELEMENTSOFFINANCIALREPORTID])
);
GO
CREATE TABLE [{{schema}}].[FINANCIALREPORT] (
    [FINANCIALREPORTID] BIGINT NOT NULL,
    [ISPROVIDEDBY] BIGINT NULL,
    [HASUNIQUEIDENTIFIER] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_FINANCIALREPORT] PRIMARY KEY ([FINANCIALREPORTID])
);
GO
CREATE TABLE [{{schema}}].[INDUSTRYSECTORCLASSIFIER] (
    [INDUSTRYSECTORCLASSIFIERID] BIGINT NOT NULL,
    [ISDEFINEDBY] BIGINT NULL,
    [HASUNIQUEIDENTIFIER] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASDESCRIPTION] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASNUMERICCODE] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    [HASFORMALNAME] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_INDUSTRYSECTORCLASSIFIER] PRIMARY KEY ([INDUSTRYSECTORCLASSIFIERID])
);
GO
CREATE TABLE [{{schema}}].[REVENUE] (
    [REVENUEID] BIGINT NOT NULL,
    [HASNAME] NVARCHAR(1024) COLLATE Latin1_General_100_BIN2 NULL,
    CONSTRAINT [PK_REVENUE] PRIMARY KEY ([REVENUEID])
);
GO
ALTER TABLE [{{schema}}].[CORPORATION] ADD CONSTRAINT [FK_CORPORATION_ISCLASSIFIEDBY_INDUSTRYSECTORCLASSIFIER] FOREIGN KEY ([ISCLASSIFIEDBY]) REFERENCES [{{schema}}].[INDUSTRYSECTORCLASSIFIER] ([INDUSTRYSECTORCLASSIFIERID]);
GO
ALTER TABLE [{{schema}}].[ELEMENTOFFINANCIALSTATEMENT] ADD CONSTRAINT [FK_ELEMENTSOFFINANCIALREPORT_ELEMENTOFFINANCIALSTATEMENT] FOREIGN KEY ([ELEMENTOFFINANCIALSTATEMENTID]) REFERENCES [{{schema}}].[ELEMENTSOFFINANCIALREPORT] ([ELEMENTSOFFINANCIALREPORTID]);
GO
ALTER TABLE [{{schema}}].[ELEMENTSOFFINANCIALREPORT] ADD CONSTRAINT [FK_ELEMENTSOFFINANCIALREPORT_ISMEMBEROF_FINANCIALREPORT] FOREIGN KEY ([ISMEMBEROF]) REFERENCES [{{schema}}].[FINANCIALREPORT] ([FINANCIALREPORTID]);
GO
ALTER TABLE [{{schema}}].[FINANCIALREPORT] ADD CONSTRAINT [FK_FINANCIALREPORT_ISPROVIDEDBY_CORPORATION] FOREIGN KEY ([ISPROVIDEDBY]) REFERENCES [{{schema}}].[CORPORATION] ([CORPORATIONID]);
GO
ALTER TABLE [{{schema}}].[REVENUE] ADD CONSTRAINT [FK_ELEMENTOFFINANCIALSTATEMENT_REVENUE] FOREIGN KEY ([REVENUEID]) REFERENCES [{{schema}}].[ELEMENTOFFINANCIALSTATEMENT] ([ELEMENTOFFINANCIALSTATEMENTID]);
GO
```

## The input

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

FILE: ELEMENTOFFINANCIALSTATEMENT.cs
```csharp
namespace Fiben;

public class ELEMENTOFFINANCIALSTATEMENT
{
    public long ELEMENTOFFINANCIALSTATEMENTID { get; set; }

    public long? HASMETRICYEARCALENDAR { get; set; }

    public DateOnly? HASMETRICSTARTDATE { get; set; }

    public string? HASDOCUMENTTYPE { get; set; }

    public string? HASMETRICENDQUARTER { get; set; }

    public string? HASUNIT { get; set; }

    public string? APPLICABLEPERIOD { get; set; }

    public string? HASUNIQUEIDENTIFIER { get; set; }

    public DateOnly? HASMETRICENDDATE { get; set; }

    public string? ISCOMPUTED { get; set; }

    public double? HASMETRICVALUE { get; set; }

    public long? HASMETRICYEARFISCAL { get; set; }

    public string? HASURL { get; set; }

    public string? HASMETRICCONTEXTDIMENSIONS { get; set; }

    public string? HASMETRICSTARTQUARTER { get; set; }
}
```

FILE: ELEMENTSOFFINANCIALREPORT.cs
```csharp
namespace Fiben;

public class ELEMENTSOFFINANCIALREPORT
{
    public long ELEMENTSOFFINANCIALREPORTID { get; set; }

    public long? ISMEMBEROF { get; set; }
}
```

FILE: FINANCIALREPORT.cs
```csharp
namespace Fiben;

public class FINANCIALREPORT
{
    public long FINANCIALREPORTID { get; set; }

    public long? ISPROVIDEDBY { get; set; }

    public string? HASUNIQUEIDENTIFIER { get; set; }
}
```

FILE: INDUSTRYSECTORCLASSIFIER.cs
```csharp
namespace Fiben;

public class INDUSTRYSECTORCLASSIFIER
{
    public long INDUSTRYSECTORCLASSIFIERID { get; set; }

    public long? ISDEFINEDBY { get; set; }

    public string? HASUNIQUEIDENTIFIER { get; set; }

    public string? HASDESCRIPTION { get; set; }

    public string? HASNUMERICCODE { get; set; }

    public string? HASFORMALNAME { get; set; }
}
```

FILE: REVENUE.cs
```csharp
namespace Fiben;

public class REVENUE
{
    public long REVENUEID { get; set; }

    public string? HASNAME { get; set; }
}
```

FILE: Fiben233.sql
```sql
SELECT oIndustrySectorClassifier.HASFORMALNAME AS oIndustrySectorClassifier_hasFormalName, oCorporation.HASLEGALNAME AS oCorporation_hasLegalName, ElementOfFinancialStatement1.HASMETRICVALUE AS oRevenue_hasMetricValue
FROM {{schema}}.REVENUE oRevenue
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oRevenue.REVENUEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
INNER JOIN {{schema}}.INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier ON oCorporation.ISCLASSIFIEDBY=oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
  AND ElementOfFinancialStatement1.HASMETRICVALUE < (
    SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE) AS innerAggResult1
    FROM {{schema}}.REVENUE oInnerRevenue
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 ON oInnerRevenue.REVENUEID=innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF=innerFinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY=oInnerCorporation.CORPORATIONID
    INNER JOIN {{schema}}.INDUSTRYSECTORCLASSIFIER oInnerIndustrySectorClassifier ON oInnerCorporation.ISCLASSIFIEDBY=oInnerIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
    WHERE oIndustrySectorClassifier.HASFORMALNAME = oInnerIndustrySectorClassifier.HASFORMALNAME
      AND innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2017
)
```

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
