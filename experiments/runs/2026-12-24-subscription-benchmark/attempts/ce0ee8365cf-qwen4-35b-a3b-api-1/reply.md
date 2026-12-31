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

FILE: EXPENSE.cs | CSharpEntity

```csharp
namespace Fiben;

public class EXPENSE
{
    public virtual long EXPENSEID { get; set; }

    public virtual string? HASNAME { get; set; }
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

FILE: Fiben.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Fiben.CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="Int64" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="Int64" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="Fiben.ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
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
    <property name="ISCOMPUTED" column="ISCOMPUTED" type="String" length="5" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" type="Double" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" type="Int64" />
    <property name="HASURL" column="HASURL" type="String" length="1024" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" type="String" length="1024" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" type="String" length="1024" />
  </class>

  <class name="Fiben.ELEMENTSOFFINANCIALREPORT" table="ELEMENTSOFFINANCIALREPORT" schema="{{schema}}">
    <id name="ELEMENTSOFFINANCIALREPORTID" column="ELEMENTSOFFINANCIALREPORTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISMEMBEROF" column="ISMEMBEROF" type="Int64" />
  </class>

  <class name="Fiben.EXPENSE" table="EXPENSE" schema="{{schema}}">
    <id name="EXPENSEID" column="EXPENSEID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" type="String" length="1024" />
  </class>

  <class name="Fiben.FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
    <id name="FINANCIALREPORTID" column="FINANCIALREPORTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="Int64" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" length="1024" />
  </class>

</hibernate-mapping>
```

FILE: Fiben137.cs | CSharpQuery

```csharp
using NHibernate;

namespace Fiben;

public static class Fiben137Query
{
    private const string Hql = @"select count(oOuterCorporation.HASLEGALNAME)
from Fiben.CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (
    select oCorporation.HASLEGALNAME
    from Fiben.EXPENSE oExpense,
         Fiben.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1,
         Fiben.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
         Fiben.FINANCIALREPORT FinancialReport1,
         Fiben.CORPORATION oCorporation
    where oExpense.EXPENSEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
      and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
      and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
      and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
      and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
    group by oCorporation.HASLEGALNAME
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 100000.0)";

    public static IQuery Fiben137(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben137.hql | HqlQuery

```
select count(oOuterCorporation.HASLEGALNAME)
from Fiben.CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (
    select oCorporation.HASLEGALNAME
    from Fiben.EXPENSE oExpense,
         Fiben.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1,
         Fiben.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
         Fiben.FINANCIALREPORT FinancialReport1,
         Fiben.CORPORATION oCorporation
    where oExpense.EXPENSEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
      and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
      and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
      and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
      and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
    group by oCorporation.HASLEGALNAME
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 100000.0)
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this interface; reported as the model I am)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input had no NHibernate mapping documents, so I derived them from the given T-SQL DDL: every table in {{schema}}, columns and CLR types as in the input entity classes; identifiers are BIGINT primary keys with no IDENTITY, so the id generator is 'assigned'.",
    "Entity names in the mapping are the fully qualified CLR type names (Fiben.CORPORATION, ...) and the HQL uses those same qualified names; the root <hibernate-mapping> carries no assembly attribute, so the caller's build resolves the type names against its own assembly.",
    "The input classes have no navigation properties, so the four INNER JOINs of the source query are expressed as theta joins (comma-separated from-clause plus equality predicates in the where clause), which NHibernate renders as inner cross joins with the same predicates.",
    "The source's floating point literal 1.0E5 is written as 100000.0 in the HQL, because HQL number literals are safer written without exponent notation; the value is identical.",
    "HASMETRICSTARTDATE and HASMETRICENDDATE are DateOnly? in the input but I mapped them with the built-in NHibernate type 'Date' (System.DateTime, date only) because the built-in NHibernate type registry may not contain a DateOnly type in the referenced version, and an unmapped or unknown type would break the session factory at start-up. Neither column participates in the query, and the query is a scalar projection, so no entity (and therefore no DateOnly property) is ever hydrated.",
    "The projection is a single HQL aggregate. NHibernate returns a single-item HQL select list as a scalar value rather than a one-element object array; I assume the caller treats a one-field projection this way and reads it as AggResult1. count() yields a .NET long where the original T-SQL COUNT yields an int.",
    "File names were not fixed by the input, so I kept the input's entity file names, used Fiben.hbm.xml for the single shared mapping document and Fiben137.cs / Fiben137.hql for the query (the static class is named Fiben137Query holding the required method Fiben137).",
    "String lengths from the DDL (1024, and 5 for the CHAR(5) column) are declared in the mapping; they affect DDL generation only, which the caller never runs."
  ]
}
```