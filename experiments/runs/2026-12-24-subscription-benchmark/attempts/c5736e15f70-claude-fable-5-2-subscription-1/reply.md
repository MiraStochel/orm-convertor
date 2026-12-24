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
using System;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">

  <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="Int64" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="Int64" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" type="Int64" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" type="Date" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" type="String" length="1024" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" type="String" length="1024" />
    <property name="HASUNIT" column="HASUNIT" type="String" length="1024" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" type="String" length="1024" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" length="1024" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" type="Date" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" type="AnsiString" length="5" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" type="Double" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" type="Int64" />
    <property name="HASURL" column="HASURL" type="String" length="1024" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" type="String" length="1024" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" type="String" length="1024" />
  </class>

  <class name="ELEMENTSOFFINANCIALREPORT" table="ELEMENTSOFFINANCIALREPORT" schema="{{schema}}">
    <id name="ELEMENTSOFFINANCIALREPORTID" column="ELEMENTSOFFINANCIALREPORTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISMEMBEROF" column="ISMEMBEROF" type="Int64" />
  </class>

  <class name="FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
    <id name="FINANCIALREPORTID" column="FINANCIALREPORTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="Int64" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" length="1024" />
  </class>

  <class name="REVENUE" table="REVENUE" schema="{{schema}}">
    <id name="REVENUEID" column="REVENUEID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" type="String" length="1024" />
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
        const string hql =
            "select max(ElementOfFinancialStatement1.HASMETRICVALUE) as AggResult1, oCorporation.HASLEGALNAME as HASLEGALNAME " +
            "from REVENUE oRevenue, ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1, ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1, FINANCIALREPORT FinancialReport1, CORPORATION oCorporation " +
            "where oRevenue.REVENUEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID " +
            "and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID " +
            "and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID " +
            "and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID " +
            "and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly' " +
            "and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016 " +
            "and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019 " +
            "group by oCorporation.HASLEGALNAME " +
            "having max(ElementOfFinancialStatement1.HASMETRICVALUE) < (" +
            "select min(innerElementOfFinancialStatement1.HASMETRICVALUE) " +
            "from REVENUE oInnerRevenue, ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1, ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1, FINANCIALREPORT innerFinancialReport1, CORPORATION oInnerCorporation " +
            "where oInnerRevenue.REVENUEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID " +
            "and innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID " +
            "and innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID " +
            "and innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID " +
            "and innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly' " +
            "and oInnerCorporation.HASLEGALNAME = 'Broadcom' " +
            "and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018 " +
            "and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019)";

        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben168.hql | HqlQuery
```hql
select max(ElementOfFinancialStatement1.HASMETRICVALUE) as AggResult1, oCorporation.HASLEGALNAME as HASLEGALNAME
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
and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that contained the user's email address - ignored, not used in the translation and not repeated here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name) - ignored except for the model name reported above."
  ],
  "assumptions": [
    "NHibernate 5.7.0 is assumed to have no built-in mapping for System.DateOnly, so HASMETRICSTARTDATE and HASMETRICENDDATE are declared as DateTime? and mapped with the NHibernate type 'Date' (SQL DATE). The query does not read them.",
    "The inner joins of the source are written as HQL theta joins (several entities in the from clause, join conditions in the where clause), in the outer query and in the subquery. This is equivalent to the inner joins and needs no association mapping, so the entities keep their scalar foreign-key properties as in the input.",
    "The literals 'yearly', 'Broadcom', 2016, 2018 and 2019 stay literals in the HQL, as the source query has no parameters.",
    "The select clause returns AggResult1 (double?) and HASLEGALNAME (string) in this order as an object[] per row; the HQL aliases carry the same names.",
    "The static class is named Fiben168Query, because a C# class cannot contain a method with its own name; the method is Fiben168.",
    "All identifiers use the 'assigned' generator, since the tables have no identity columns and the translation only reads.",
    "ISCOMPUTED (CHAR(5)) is mapped as AnsiString with length 5; values come back padded with spaces, as the database returns them.",
    "The schema is written as schema=\"{{schema}}\" on every class element of the single mapping document Fiben.hbm.xml; the root element carries only the namespace 'Fiben' and no assembly attribute.",
    "No tool was used and nothing was compiled or run; the code was written from knowledge of NHibernate 5.x only."
  ]
}
```