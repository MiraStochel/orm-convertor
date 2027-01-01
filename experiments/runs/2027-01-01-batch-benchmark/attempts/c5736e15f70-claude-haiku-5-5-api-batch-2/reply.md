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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben" auto-import="true">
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

FILE: Fiben168.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben168Query
{
    public static IQuery Fiben168(ISession session)
    {
        const string hql = """
            select max(ElementOfFinancialStatement1.HASMETRICVALUE) as AggResult1, oCorporation.HASLEGALNAME
            from REVENUE oRevenue, ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1, ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1, FINANCIALREPORT FinancialReport1, CORPORATION oCorporation
            where oRevenue.REVENUEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
              and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
              and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
              and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
              and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
              and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
              and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
            group by oCorporation.HASLEGALNAME
            having max(ElementOfFinancialStatement1.HASMETRICVALUE) < (
                select min(innerElementOfFinancialStatement1.HASMETRICVALUE)
                from REVENUE oInnerRevenue, ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1, ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1, FINANCIALREPORT innerFinancialReport1, CORPORATION oInnerCorporation
                where oInnerRevenue.REVENUEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                  and innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                  and innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
                  and innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
                  and innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
                  and oInnerCorporation.HASLEGALNAME = 'Broadcom'
                  and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
                  and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
            )
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben168.hql | HqlQuery
```text
select max(ElementOfFinancialStatement1.HASMETRICVALUE) as AggResult1, oCorporation.HASLEGALNAME
from REVENUE oRevenue, ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1, ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1, FINANCIALREPORT FinancialReport1, CORPORATION oCorporation
where oRevenue.REVENUEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
  and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
  and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
  and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
  and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
  and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
  and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
group by oCorporation.HASLEGALNAME
having max(ElementOfFinancialStatement1.HASMETRICVALUE) < (
    select min(innerElementOfFinancialStatement1.HASMETRICVALUE)
    from REVENUE oInnerRevenue, ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1, ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1, FINANCIALREPORT innerFinancialReport1, CORPORATION oInnerCorporation
    where oInnerRevenue.REVENUEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
      and innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
      and innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
      and innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
      and innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and oInnerCorporation.HASLEGALNAME = 'Broadcom'
      and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
      and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
)
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not reported by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input Fiben168.sql is translated as an HQL query (CSharpQuery plus HqlQuery), not as native SQL, so no SqlQuery file is produced.",
    "Fiben168 takes only ISession session, since the source query has no parameters. Its literals ('yearly', 'Broadcom', 2016, 2018, 2019) are kept as literals.",
    "The C# method is Fiben168 in the static class Fiben168Query, because C# forbids a member named like its enclosing type. The HQL text is repeated as a const raw string in the C# file, so the file compiles without reading the .hql file. The two texts are identical.",
    "The source joins are written as theta-style joins in the from clause with the join conditions in the where clause. This is the inner join semantics of the source and avoids relying on the entity-join ON syntax.",
    "The HAVING subquery is uncorrelated, as in the source, and is kept in the having clause.",
    "Each table is mapped to its own entity with all of its columns as scalar properties. No many-to-one or one-to-one associations are mapped, so the foreign-key columns are used only through the explicit join conditions.",
    "The primary keys are mapped with the assigned generator, because the DDL defines no identity.",
    "The mapping file is one hbm.xml document with namespace Fiben and auto-import true, so unqualified entity names work in HQL. No assembly attribute is written.",
    "Property types are left to NHibernate's reflection-based default: long and long? to Int64, string to string, double? to Double. DateOnly and DateOnly? are assumed to be supported by NHibernate 5.7 without a custom type; the caller registers no user type.",
    "The CHAR(5) column ISCOMPUTED is mapped as a string. The query does not use it, so the difference between CHAR and NVARCHAR does not affect the result.",
    "String comparisons use the column collation Latin1_General_100_BIN2 as in the source. The literal values are sent the same way in both forms.",
    "The schema {{schema}} is written only in the mapping attributes, since the HQL contains no table names."
  ]
}
```