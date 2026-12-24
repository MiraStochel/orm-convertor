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
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" type="Date" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" type="String" length="1024" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" type="String" length="1024" />
    <property name="HASUNIT" column="HASUNIT" type="String" length="1024" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" type="String" length="1024" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" length="1024" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" type="Date" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" type="AnsiStringFixedLength" length="5" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" type="Double" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" />
    <property name="HASURL" column="HASURL" type="String" length="1024" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" type="String" length="1024" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" type="String" length="1024" />
  </class>

  <class name="ELEMENTSOFFINANCIALREPORT" table="ELEMENTSOFFINANCIALREPORT" schema="{{schema}}">
    <id name="ELEMENTSOFFINANCIALREPORTID" column="ELEMENTSOFFINANCIALREPORTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISMEMBEROF" column="ISMEMBEROF" />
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
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" />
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
    private const string Hql = @"select count(oOuterCorporation.HASLEGALNAME) as AggResult1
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
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 100000.0
)";

    public static IQuery Fiben137(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben137.hql | HqlQuery
```hql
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
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 100000.0
)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The two DATE columns (HASMETRICSTARTDATE, HASMETRICENDDATE) are declared as DateTime? and mapped with the NHibernate type Date instead of DateOnly?, because I am not certain that NHibernate 5.7.0 has a built-in type for System.DateOnly; the property names are unchanged and the query does not use these columns.",
    "The static class holding the query method is named Fiben137Query, because C# does not allow a method to have the same name as its enclosing type; the method itself is named Fiben137.",
    "No associations are mapped, since the input classes carry only scalar foreign-key properties. The INNER JOINs of the subquery are therefore written as theta joins (comma-separated from elements with the join conditions in the where clause), which is equivalent for inner joins.",
    "The T-SQL float literal 1.0E5 is written as 100000.0, because the HQL literal processing does not reliably accept exponent notation. SQL Server converts it to float for the comparison with AVG of a FLOAT column, so the comparison is unchanged.",
    "HQL count() yields a System.Int64 value, whereas T-SQL COUNT yields int; the numeric value is the same. I assume the caller compares the numeric value and not the CLR type.",
    "With a single item in the select clause, NHibernate returns each row as the scalar value itself rather than as an object[]; I assume the caller handles that.",
    "All identifiers are mapped with the generator 'assigned', as the tables have no identity columns and the code only reads.",
    "ISCOMPUTED (CHAR(5)) is mapped as AnsiStringFixedLength of length 5; the NVARCHAR(1024) columns are mapped as String of length 1024.",
    "The schema is written as the schema attribute of every class in the mapping document ({{schema}}), unquoted, as in the source SQL."
  ]
}
```