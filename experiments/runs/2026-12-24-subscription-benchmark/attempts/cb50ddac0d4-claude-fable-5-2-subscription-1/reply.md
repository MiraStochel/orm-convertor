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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben" auto-import="true">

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
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" type="Date" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" length="1024" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" length="1024" />
    <property name="HASUNIT" column="HASUNIT" length="1024" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" length="1024" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" length="1024" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" type="Date" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" type="AnsiString" length="5" />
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

FILE: Fiben135.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben135Query
{
    private const string Hql = """
        select count(oOuterCorporation.HASLEGALNAME)
        from CORPORATION oOuterCorporation
        where oOuterCorporation.HASLEGALNAME in (
            select oCorporation.HASLEGALNAME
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
              and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2016
            group by oCorporation.HASLEGALNAME
            having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 1000000.0
        )
        """;

    public static IQuery Fiben135(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben135.hql | HqlQuery
```hql
select count(oOuterCorporation.HASLEGALNAME)
from CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (
    select oCorporation.HASLEGALNAME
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
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2016
    group by oCorporation.HASLEGALNAME
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 1000000.0
)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface carrying the user's e-mail address (ignored, not used in the translation)",
    "An environment description supplied by the interface: working directory, platform, shell, OS version, current date, model name (ignored except for naming the model in this report)"
  ],
  "assumptions": [
    "NHibernate 5.7.0 is assumed to have no built-in type for System.DateOnly, so HASMETRICSTARTDATE and HASMETRICENDDATE are declared as DateTime? and mapped with type=\"Date\"; the property names are unchanged and Fiben135 does not read these columns.",
    "ISCOMPUTED (CHAR(5)) is mapped as AnsiString with length 5; values come back padded with trailing blanks, as Dapper returns them.",
    "No associations are mapped: the foreign-key columns stay scalar properties as in the input, and the INNER JOINs of the subquery are written as HQL theta joins (several entities in the from clause with the join conditions in the where clause), which is equivalent for inner joins.",
    "The float literal 1.0E6 is written as 1000000.0 because the NHibernate HQL literal processor may not parse exponent notation; the value is exactly representable, so the comparison with AVG over the FLOAT column gives the same result.",
    "HQL count() is typed as Int64, while T-SQL COUNT returns INT; AggResult1 therefore comes back as a long with the same numeric value, and the caller is assumed to compare numeric values rather than CLR types.",
    "NHibernate's avg may render the argument as a cast to double precision, which is the same type as the FLOAT column and does not change the result.",
    "All ids are mapped with generator \"assigned\", since the tables define no identity columns and the translation only reads.",
    "The static class is named Fiben135Query because a C# class cannot contain a member with its own name; the method is named Fiben135 as required.",
    "The query has a single select item, so NHibernate returns each row as a scalar value rather than as an object[]; the caller is assumed to handle a one-field projection.",
    "The schema placeholder {{schema}} is written unquoted in the schema attribute of every class element, as the source SQL writes it unquoted."
  ]
}
```