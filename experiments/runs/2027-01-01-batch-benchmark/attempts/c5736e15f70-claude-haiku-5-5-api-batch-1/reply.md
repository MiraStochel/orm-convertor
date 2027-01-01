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

    public virtual DateTime? HASMETRICSTARTDATE { get; set; }

    public virtual string? HASDOCUMENTTYPE { get; set; }

    public virtual string? HASMETRICENDQUARTER { get; set; }

    public virtual string? HASUNIT { get; set; }

    public virtual string? APPLICABLEPERIOD { get; set; }

    public virtual string? HASUNIQUEIDENTIFIER { get; set; }

    public virtual DateTime? HASMETRICENDDATE { get; set; }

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
    <id name="CORPORATIONID" column="CORPORATIONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="long" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="long" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" />
  </class>

  <class name="Fiben.ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" type="long" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" type="date" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" type="string" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" type="string" />
    <property name="HASUNIT" column="HASUNIT" type="string" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" type="string" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="string" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" type="date" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" type="string" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" type="double" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" type="long" />
    <property name="HASURL" column="HASURL" type="string" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" type="string" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" type="string" />
  </class>

  <class name="Fiben.ELEMENTSOFFINANCIALREPORT" table="ELEMENTSOFFINANCIALREPORT" schema="{{schema}}">
    <id name="ELEMENTSOFFINANCIALREPORTID" column="ELEMENTSOFFINANCIALREPORTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISMEMBEROF" column="ISMEMBEROF" type="long" />
  </class>

  <class name="Fiben.FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
    <id name="FINANCIALREPORTID" column="FINANCIALREPORTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="long" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="string" />
  </class>

  <class name="Fiben.REVENUE" table="REVENUE" schema="{{schema}}">
    <id name="REVENUEID" column="REVENUEID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" type="string" />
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
            select max(ElementOfFinancialStatement1.HASMETRICVALUE), oCorporation.HASLEGALNAME
            from REVENUE oRevenue,
                 ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1,
                 ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
                 FINANCIALREPORT FinancialReport1,
                 CORPORATION oCorporation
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
                from REVENUE oInnerRevenue,
                     ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1,
                     ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1,
                     FINANCIALREPORT innerFinancialReport1,
                     CORPORATION oInnerCorporation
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
select max(ElementOfFinancialStatement1.HASMETRICVALUE), oCorporation.HASLEGALNAME
from REVENUE oRevenue,
     ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1,
     ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
     FINANCIALREPORT FinancialReport1,
     CORPORATION oCorporation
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
    from REVENUE oInnerRevenue,
         ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1,
         ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1,
         FINANCIALREPORT innerFinancialReport1,
         CORPORATION oInnerCorporation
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
  "model": "Claude (Anthropic); exact model version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate 5.7 has no mapping for DateOnly, and the caller registers no user type, so the DATE columns are mapped to DateTime? (type=\"date\") in the entity classes instead of DateOnly?. Values read are the same calendar dates at midnight.",
    "Entity classes keep the namespace Fiben from the input and keep all class and property names; properties are public virtual with no attributes.",
    "The mapping is one file, Fiben.hbm.xml, with one class element per table. The root has no assembly attribute; class names are written as Fiben.<Name>, which resolves once the caller adds the assembly name.",
    "Every table is written with schema=\"{{schema}}\". Primary keys use the assigned generator because the tables have no identity columns.",
    "No association is mapped. The join conditions of the source query are written in HQL as theta-style joins (from-list plus where-clause equalities), which is equivalent to the source INNER JOIN chain.",
    "Entity names are referenced unqualified (REVENUE, CORPORATION, ...), relying on NHibernate's default auto-import of the unqualified class name.",
    "The query is written in HQL, not as native SQL, so no SqlQuery file is supplied. It is assumed that NHibernate 5.7's HQL grammar accepts a scalar subquery on the right side of a comparison in a HAVING clause.",
    "The select clause has no aliases (AggResult1 is not written as an alias). The caller reads the two columns by position, which the requirement allows.",
    "Query method is Fiben168(ISession session) in the static class Fiben168Query, in file Fiben168.cs. It returns session.CreateQuery(hql), with the HQL text held in a local constant of the same text as Fiben168.hql, because the file must hold the HQL and the method must pass it to CreateQuery.",
    "The Fiben168 query takes no parameters beyond the session, and the literals 'yearly', 'Broadcom', 2016, 2018, 2019 stay inline as in the source.",
    "Lazy loading is left at its default (proxies enabled). All mapped properties are virtual, as required for proxies.",
    "Column lengths, the CHAR(5) length of ISCOMPUTED and the NVARCHAR(1024) lengths are not declared in the mapping, since they do not affect reading or the comparisons of this query.",
    "Collation behavior of the comparisons comes from the column collation Latin1_General_100_BIN2 in the database, which the translation does not change."
  ]
}
```