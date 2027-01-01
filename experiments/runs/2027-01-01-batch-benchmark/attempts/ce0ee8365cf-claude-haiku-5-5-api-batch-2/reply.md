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
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" />
  </class>

  <class name="Fiben.ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" type="Int64" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" type="DateOnly" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" type="String" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" type="String" />
    <property name="HASUNIT" column="HASUNIT" type="String" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" type="String" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" type="DateOnly" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" type="String" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" type="Double" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" type="Int64" />
    <property name="HASURL" column="HASURL" type="String" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" type="String" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" type="String" />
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
    <property name="HASNAME" column="HASNAME" type="String" />
  </class>

  <class name="Fiben.FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
    <id name="FINANCIALREPORTID" column="FINANCIALREPORTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="Int64" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" />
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
    from EXPENSE oExpense, ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1, ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1, FINANCIALREPORT FinancialReport1, CORPORATION oCorporation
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
```hql
select count(oOuterCorporation.HASLEGALNAME) as AggResult1
from CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (
    select oCorporation.HASLEGALNAME
    from EXPENSE oExpense, ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1, ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1, FINANCIALREPORT FinancialReport1, CORPORATION oCorporation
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
  "model": "Claude (Anthropic); exact version not certain from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input, Fiben, is kept for the entity classes, the query class and the mapping class names.",
    "The query Fiben137 is translated to HQL with theta-style joins in the where clause, because the input joins unrelated entities without associations. No many-to-one or other associations are mapped, and the foreign-key constraints of the database are not mapped.",
    "Each entity uses the assigned id generator, since the tables have no identity columns.",
    "The DateOnly properties are mapped with type name DateOnly, assumed to be NHibernate's built-in DateOnly type, which I believe exists from NHibernate 5.3 onward; I could not verify this.",
    "Literal 1.0E5 in the HAVING clause is written as 100000.0, which has the same value.",
    "The HQL count() returns a 64-bit integer, while the SQL COUNT returns a 32-bit integer; the values are equal.",
    "Because the HQL select clause has one field, NHibernate returns each row as a scalar value rather than as a one-element array; the caller is assumed to read the value by the field name AggResult1.",
    "The query class is named Fiben137Query, because a class cannot share the name of its method in C#. The method is Fiben137.",
    "The HQL text is held as a private constant in the C# file and is also written as the Fiben137.hql file; the two are identical.",
    "The mapping uses fully qualified class names, such as Fiben.CORPORATION, with the HQL short names resolved by NHibernate's default auto-import.",
    "The mapping is written as a single file, Fiben.hbm.xml, and carries no assembly attribute.",
    "The schema {{schema}} is written only in the table attribute of each class mapping; the HQL text refers to entities, not tables, so it contains no schema.",
    "The input's native SQL file is translated to HQL rather than kept as CreateSQLQuery, so no SqlQuery file is produced."
  ]
}
```