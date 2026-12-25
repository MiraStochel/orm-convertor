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

  <class name="EXPENSE" table="EXPENSE" schema="{{schema}}">
    <id name="EXPENSEID" column="EXPENSEID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" type="String" length="1024" />
  </class>

  <class name="FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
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
    private const string Hql = @"
select count(oOuterCorporation.HASLEGALNAME) as AggResult1
from CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (
    select oCorporation.HASLEGALNAME
    from EXPENSE oExpense,
         ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1,
         ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
         FINANCIALREPORT FinancialReport1,
         CORPORATION oCorporation
    where oExpense.EXPENSEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
      and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
      and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
      and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
      and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
    group by oCorporation.HASLEGALNAME
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 100000)";

    public static IQuery Fiben137(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben137.hql | HqlQuery
```sql
select count(oOuterCorporation.HASLEGALNAME) as AggResult1
from CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (
    select oCorporation.HASLEGALNAME
    from EXPENSE oExpense,
         ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1,
         ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
         FINANCIALREPORT FinancialReport1,
         CORPORATION oCorporation
    where oExpense.EXPENSEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
      and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
      and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
      and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
      and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
    group by oCorporation.HASLEGALNAME
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 100000)
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address in a system reminder; it was ignored.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, model name, current date) and general agent instructions; apart from the model name given in this report, none of it was used for the translation."
  ],
  "assumptions": [
    "The DATE columns HASMETRICSTARTDATE and HASMETRICENDDATE are DateOnly? in the input; they are mapped as DateTime? with the NHibernate type Date, because I was not certain that DateOnly is supported as a built-in type in NHibernate 5.7.0. The property names are unchanged and the query does not read these columns.",
    "The foreign key columns stay plain nullable long properties, as in the input, and no associations are mapped. The inner joins of the source are therefore written in HQL as a comma-separated from list with the join conditions in the where clause, which is equivalent to the inner joins.",
    "The literal 1.0E5 is written as 100000 in HQL; it is compared with a FLOAT average, so the value and the result of the comparison are the same.",
    "NHibernate returns count as Int64, whereas COUNT in the source SQL returns INT; the numeric value is the same.",
    "The query selects a single expression, so NHibernate's untyped List() returns each row as the scalar value itself rather than as a one-element array; the caller is assumed to handle this.",
    "The primary keys use the assigned generator, because the tables have no identity columns.",
    "ISCOMPUTED is CHAR(5) and is mapped as AnsiString with length 5; the NVARCHAR columns are mapped as String.",
    "The query class is named Fiben137Query, because a C# class cannot contain a method with its own name; the method keeps the name Fiben137.",
    "The code was neither compiled nor run."
  ]
}
```