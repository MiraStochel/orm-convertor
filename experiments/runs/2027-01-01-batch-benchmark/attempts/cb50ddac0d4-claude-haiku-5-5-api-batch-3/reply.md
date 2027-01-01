FILE: Fiben.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben" default-access="property">
  <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" />
  </class>

  <class name="ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" />
    <property name="HASUNIT" column="HASUNIT" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" />
    <property name="HASURL" column="HASURL" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" />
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
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" />
  </class>

  <class name="REVENUE" table="REVENUE" schema="{{schema}}">
    <id name="REVENUEID" column="REVENUEID">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" />
  </class>
</hibernate-mapping>
```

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

FILE: Fiben135.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben135Queries
{
    private const string Sql = @"SELECT COUNT(oOuterCorporation.HASLEGALNAME) AS AggResult1
FROM {{schema}}.CORPORATION oOuterCorporation
WHERE oOuterCorporation.HASLEGALNAME IN (
    SELECT oCorporation.HASLEGALNAME
    FROM {{schema}}.REVENUE oRevenue
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oRevenue.REVENUEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
    WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2016
    GROUP BY oCorporation.HASLEGALNAME
    HAVING AVG(ElementOfFinancialStatement1.HASMETRICVALUE) > 1.0E6)";

    public static IQuery Fiben135(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("AggResult1", NHibernateUtil.Int32);
    }
}
```

FILE: Fiben135.sql | SqlQuery
```sql
SELECT COUNT(oOuterCorporation.HASLEGALNAME) AS AggResult1
FROM {{schema}}.CORPORATION oOuterCorporation
WHERE oOuterCorporation.HASLEGALNAME IN (
    SELECT oCorporation.HASLEGALNAME
    FROM {{schema}}.REVENUE oRevenue
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oRevenue.REVENUEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
    WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
      AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2016
    GROUP BY oCorporation.HASLEGALNAME
    HAVING AVG(ElementOfFinancialStatement1.HASMETRICVALUE) > 1.0E6)
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben135 is the only query. Its source is native SQL, so it is translated as session.CreateSQLQuery with the same SQL text, kept both as a C# constant and as a separate SqlQuery file, and not rewritten as HQL or LINQ.",
    "The C# class holding the method is named Fiben135Queries, because a member cannot have the same name as its enclosing type in C#.",
    "The single COUNT column is declared with AddScalar(\"AggResult1\", NHibernateUtil.Int32), since SQL Server COUNT returns INT. The SQL has no parameters, so the method takes only the session.",
    "The row shape of a single scalar column in a native SQL query (a bare value or a one-element array per row) is decided by NHibernate, not by this translation. The caller is assumed to read the value accordingly.",
    "The entity classes are mapped flat: the foreign-key columns (ISCLASSIFIEDBY, ISDOMICILEDIN, ISMEMBEROF, ISPROVIDEDBY) are plain properties, not many-to-one associations, because the input classes have them as plain long? properties. The query does not use the mapping.",
    "All five tables are in one mapping document, Fiben.hbm.xml, with namespace=\"Fiben\" and no assembly attribute. Every table carries schema=\"{{schema}}\".",
    "Primary keys use the 'assigned' generator, since the tables have no identity or sequence and the translation creates no rows.",
    "DateOnly and DateOnly? properties are mapped without an explicit type attribute, assuming NHibernate 5.7.0 resolves DateOnly by reflection to its built-in date-only type.",
    "Column types and lengths (NVARCHAR(1024), CHAR(5), FLOAT, DATE, BIGINT) are left to the database, since the translation creates no schema. Property types follow the input classes.",
    "Collations declared in the tables are not restated in the mapping; the query's comparisons use the database's own collation as stated by the caller.",
    "The entity classes are not sealed and all mapped properties are public virtual, as required for NHibernate proxies and lazy loading."
  ]
}
```