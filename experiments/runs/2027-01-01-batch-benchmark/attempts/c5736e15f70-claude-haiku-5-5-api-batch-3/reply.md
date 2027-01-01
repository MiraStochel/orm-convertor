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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">

  <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" length="1024" />
  </class>

  <class name="ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" length="1024" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" length="1024" />
    <property name="HASUNIT" column="HASUNIT" length="1024" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" length="1024" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" length="1024" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" length="5" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" />
    <property name="HASURL" column="HASURL" length="1024" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" length="1024" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" length="1024" />
  </class>

  <class name="ELEMENTSOFFINANCIALREPORT" table="ELEMENTSOFFINANCIALREPORT" schema="{{schema}}">
    <id name="ELEMENTSOFFINANCIALREPORTID" column="ELEMENTSOFFINANCIALREPORTID">
      <generator class="assigned" />
    </id>
    <property name="ISMEMBEROF" column="ISMEMBEROF" />
  </class>

  <class name="FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
    <id name="FINANCIALREPORTID" column="FINANCIALREPORTID">
      <generator class="assigned" />
    </id>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" length="1024" />
  </class>

  <class name="REVENUE" table="REVENUE" schema="{{schema}}">
    <id name="REVENUEID" column="REVENUEID">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" length="1024" />
  </class>

</hibernate-mapping>
```

FILE: Fiben168.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben168Query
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
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben168 is translated as native SQL through session.CreateSQLQuery, with the SQL text kept verbatim (only {{schema}} placeholders). This keeps the joins on columns that have no mapped association, the HAVING clause and its scalar subquery exactly as in the source. Rows come back as object[] with AggResult1 (double? from FLOAT) and HASLEGALNAME (string) in that order.",
    "The SQL is stored both as the SqlQuery file Fiben168.sql and as a private constant inside the query class; the two copies are identical.",
    "The query class is named Fiben168Query because a member cannot have the same name as its enclosing type; the public static method is Fiben168(ISession session) and takes no further parameters, since the source query has none.",
    "The namespace Fiben is taken from the input entity files and used for entities and the query class.",
    "Entities contain only the scalar columns of the input. No navigation properties or many-to-one/one-to-many associations are added, because the input has none and the query does not need them.",
    "Each mapped class is in one mapping document, Fiben.hbm.xml, which has no assembly attribute; the schema {{schema}} is set on each class element via the schema attribute and the table name equals the class name.",
    "Primary keys use the assigned generator, because the tables have no identity columns and the input supplies the key values.",
    "Nullable value-type properties (long?, double?) and DateOnly? are mapped by type inference from the .NET property type. It is assumed that NHibernate 5.7 maps DateOnly to the SQL Server DATE column without an explicit type attribute.",
    "length attributes are set from the column definitions (NVARCHAR(1024) -> 1024, CHAR(5) -> 5). They do not change reads; ISCOMPUTED is a string mapped to CHAR(5).",
    "Property names are identical to column names, so no column attribute differs from the property name.",
    "Column and table names are case-insensitive in SQL Server with the given collation, so the mapping uses the spelling of the input."
  ]
}
```