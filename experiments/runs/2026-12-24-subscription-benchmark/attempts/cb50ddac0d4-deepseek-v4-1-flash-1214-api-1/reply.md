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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Fiben">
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
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" type="DateOnly" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" type="String" length="1024" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" type="String" length="1024" />
    <property name="HASUNIT" column="HASUNIT" type="String" length="1024" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" type="String" length="1024" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" length="1024" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" type="DateOnly" />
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

FILE: Fiben135.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben135Query
{
    public static IQuery Fiben135(ISession session)
    {
        const string hql = @"select count(oOuterCorporation.HASLEGALNAME) as AggResult1
from Fiben.CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (
    select oCorporation.HASLEGALNAME
    from Fiben.REVENUE oRevenue,
         Fiben.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1,
         Fiben.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
         Fiben.FINANCIALREPORT FinancialReport1,
         Fiben.CORPORATION oCorporation
    where oRevenue.REVENUEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
      and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
      and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
      and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
      and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2016
    group by oCorporation.HASLEGALNAME
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 1000000.0
)";

        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben135.hql | HqlQuery
```hql
select count(oOuterCorporation.HASLEGALNAME) as AggResult1
from Fiben.CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (
    select oCorporation.HASLEGALNAME
    from Fiben.REVENUE oRevenue,
         Fiben.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1,
         Fiben.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
         Fiben.FINANCIALREPORT FinancialReport1,
         Fiben.CORPORATION oCorporation
    where oRevenue.REVENUEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
      and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
      and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
      and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
      and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2016
    group by oCorporation.HASLEGALNAME
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 1000000.0
)
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query name Fiben135 was taken from the source SQL file name and used as the static method name.",
    "The subquery joins were translated as HQL comma-separated theta joins because the entity classes contain only scalar foreign-key properties and no navigation associations were added.",
    "All primary keys use NHibernate's assigned generator because the existing tables do not define identity columns.",
    "The DateOnly properties use NHibernate 5.7's built-in DateOnly type, and the CHAR(5) column is mapped as AnsiString.",
    "The count projection is aliased AggResult1 to preserve the source result field name."
  ]
}
```