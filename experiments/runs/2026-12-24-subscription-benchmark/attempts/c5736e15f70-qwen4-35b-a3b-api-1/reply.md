FILE: CORPORATION.cs | CSharpEntity
```csharp
namespace Fiben;

public class CORPORATION
{
    public virtual long CORPORATIONID { get; set; }

    public virtual long? ISCLASSIFIEDBY { get; set; }

    public virtual long? ISDOMICILEDIN { get; set; }

    public virtual string? HASTICKERSYMBOL { get; set; }

    public virtual string? HASLEGALNAME { get; set; }
}
```

FILE: ELEMENTOFFINANCIALSTATEMENT.cs | CSharpEntity
```csharp
namespace Fiben;

public class ELEMENTOFFINANCIALSTATEMENT
{
    public virtual long ELEMENTOFFINANCIALSTATEMENTID { get; set; }

    public virtual long? HASMETRICYEARCALENDAR { get; set; }

    public virtual DateOnly? HASMETRICSTARTDATE { get; set; }

    public virtual string? HASDOCUMENTTYPE { get; set; }

    public virtual string? HASMETRICENDQUARTER { get; set; }

    public virtual string? HASUNIT { get; set; }

    public virtual string? APPLICABLEPERIOD { get; set; }

    public virtual string? HASUNIQUEIDENTIFIER { get; set; }

    public virtual DateOnly? HASMETRICENDDATE { get; set; }

    public virtual string? ISCOMPUTED { get; set; }

    public virtual double? HASMETRICVALUE { get; set; }

    public virtual long? HASMETRICYEARFISCAL { get; set; }

    public virtual string? HASURL { get; set; }

    public virtual string? HASMETRICCONTEXTDIMENSIONS { get; set; }

    public virtual string? HASMETRICSTARTQUARTER { get; set; }
}
```

FILE: ELEMENTSOFFINANCIALREPORT.cs | CSharpEntity
```csharp
namespace Fiben;

public class ELEMENTSOFFINANCIALREPORT
{
    public virtual long ELEMENTSOFFINANCIALREPORTID { get; set; }

    public virtual long? ISMEMBEROF { get; set; }
}
```

FILE: FINANCIALREPORT.cs | CSharpEntity
```csharp
namespace Fiben;

public class FINANCIALREPORT
{
    public virtual long FINANCIALREPORTID { get; set; }

    public virtual long? ISPROVIDEDBY { get; set; }

    public virtual string? HASUNIQUEIDENTIFIER { get; set; }
}
```

FILE: REVENUE.cs | CSharpEntity
```csharp
namespace Fiben;

public class REVENUE
{
    public virtual long REVENUEID { get; set; }

    public virtual string? HASNAME { get; set; }
}
```

FILE: Fiben.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Fiben.CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="Int64" unsaved-value="undefined">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="Int64" not-null="false" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="Int64" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" not-null="false" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" not-null="false" />
  </class>

  <class name="Fiben.ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID" type="Int64" unsaved-value="undefined">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" type="Int64" not-null="false" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" type="Date" not-null="false" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" type="String" length="1024" not-null="false" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" type="String" length="1024" not-null="false" />
    <property name="HASUNIT" column="HASUNIT" type="String" length="1024" not-null="false" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" type="String" length="1024" not-null="false" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" length="1024" not-null="false" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" type="Date" not-null="false" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" type="String" length="5" not-null="false" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" type="Double" not-null="false" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" type="Int64" not-null="false" />
    <property name="HASURL" column="HASURL" type="String" length="1024" not-null="false" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" type="String" length="1024" not-null="false" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" type="String" length="1024" not-null="false" />
  </class>

  <class name="Fiben.ELEMENTSOFFINANCIALREPORT" table="ELEMENTSOFFINANCIALREPORT" schema="{{schema}}">
    <id name="ELEMENTSOFFINANCIALREPORTID" column="ELEMENTSOFFINANCIALREPORTID" type="Int64" unsaved-value="undefined">
      <generator class="assigned" />
    </id>
    <property name="ISMEMBEROF" column="ISMEMBEROF" type="Int64" not-null="false" />
  </class>

  <class name="Fiben.FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
    <id name="FINANCIALREPORTID" column="FINANCIALREPORTID" type="Int64" unsaved-value="undefined">
      <generator class="assigned" />
    </id>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="Int64" not-null="false" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" length="1024" not-null="false" />
  </class>

  <class name="Fiben.REVENUE" table="REVENUE" schema="{{schema}}">
    <id name="REVENUEID" column="REVENUEID" type="Int64" unsaved-value="undefined">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" type="String" length="1024" not-null="false" />
  </class>

</hibernate-mapping>
```

FILE: Fiben168.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben168
{
    private const string Sql = @"SELECT MAX(ElementOfFinancialStatement1.HASMETRICVALUE) AS AggResult1, oCorporation.HASLEGALNAME
FROM {{schema}}.REVENUE oRevenue
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oRevenue.REVENUEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
GROUP BY oCorporation.HASLEGALNAME
HAVING MAX(ElementOfFinancialStatement1.HASMETRICVALUE) < (
    SELECT MIN(innerElementOfFinancialStatement1.HASMETRICVALUE) AS oInnerAggResult1
    FROM {{schema}}.REVENUE oInnerRevenue
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 ON oInnerRevenue.REVENUEID=innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF=innerFinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY=oInnerCorporation.CORPORATIONID
    WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND oInnerCorporation.HASLEGALNAME = 'Broadcom'
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
)";

    public static IQuery Fiben168(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: Fiben168.sql | SqlQuery
```sql
SELECT MAX(ElementOfFinancialStatement1.HASMETRICVALUE) AS AggResult1, oCorporation.HASLEGALNAME
FROM {{schema}}.REVENUE oRevenue
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oRevenue.REVENUEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
GROUP BY oCorporation.HASLEGALNAME
HAVING MAX(ElementOfFinancialStatement1.HASMETRICVALUE) < (
    SELECT MIN(innerElementOfFinancialStatement1.HASMETRICVALUE) AS oInnerAggResult1
    FROM {{schema}}.REVENUE oInnerRevenue
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 ON oInnerRevenue.REVENUEID=innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF=innerFinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY=oInnerCorporation.CORPORATIONID
    WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND oInnerCorporation.HASLEGALNAME = 'Broadcom'
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
)
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben168 is issued as native SQL through session.CreateSQLQuery rather than as HQL, because the source statement compares an aggregate in HAVING against an independent scalar subquery; repeating the statement verbatim guarantees the same rows, the same aggregate types (DOUBLE, NVARCHAR) and the same NULL semantics as the source. Its rows come back as object arrays whose element 0 is AggResult1 (double?) and element 1 is HASLEGALNAME (string), i.e. the select order required by the caller. No AddScalar/AddEntity result mapping was added, so NHibernate returns the raw reader values.",
    "The query method is named Fiben168 and lives in a static class also named Fiben168 (the name of the source query); the class name and the method name being identical is legal C#.",
    "The entity classes keep the input namespace Fiben, the input property names and types; only 'virtual' was added as NHibernate requires for lazy proxying.",
    "The foreign keys of the database are not modelled as NHibernate associations (the Dapper input only carried the raw long? columns), so every relation column (ISCLASSIFIEDBY, ISDOMICILEDIN, ISMEMBEROF, ISPROVIDEDBY, REVENUEID) is mapped as a plain Int64 property and the joins stay inside the query.",
    "Identifiers are mapped with the 'assigned' generator: the input only reads rows and the translation must never insert, so no identity/native generation is implied.",
    "HASMETRICSTARTDATE and HASMETRICENDDATE (SQL Server DATE) keep the CLR type DateOnly? of the input and are mapped with NHibernate's built-in 'Date' type. NHibernate 5.7 may not have a dedicated System.DateOnly basic type; since Fiben168 is native SQL and never hydrates these entities, the columns are only mapped (not read), so this cannot change any returned row. If a value were ever read into DateOnly? a DateTime would have to be converted.",
    "NVARCHAR(1024) columns are mapped as String with length 1024 and ISCOMPUTED (CHAR(5)) as String with length 5; the lengths are informational only because the caller performs no schema generation or validation.",
    "Every table carries schema=\"{{schema}}\" (or the {{schema}} prefix in the SQL text) as required, even though the input SQL already qualified them.",
    "The single mapping document Fiben.hbm.xml holds all five classes; it carries no assembly attribute so the caller's build supplies it."
  ]
}
```