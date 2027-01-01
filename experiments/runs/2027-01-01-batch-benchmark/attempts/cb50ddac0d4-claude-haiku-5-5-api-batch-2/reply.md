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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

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
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" type="String" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" type="String" />
    <property name="HASUNIT" column="HASUNIT" type="String" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" type="String" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" />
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

  <class name="Fiben.FINANCIALREPORT" table="FINANCIALREPORT" schema="{{schema}}">
    <id name="FINANCIALREPORTID" column="FINANCIALREPORTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="Int64" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" />
  </class>

  <class name="Fiben.REVENUE" table="REVENUE" schema="{{schema}}">
    <id name="REVENUEID" column="REVENUEID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" type="String" />
  </class>

</hibernate-mapping>
```

FILE: Fiben135.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben135Queries
{
    private const string hql = """
        select count(oOuterCorporation.HASLEGALNAME) as AggResult1
        from CORPORATION oOuterCorporation
        where oOuterCorporation.HASLEGALNAME in (
            select oCorporation.HASLEGALNAME
            from REVENUE oRevenue, ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1, ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1, FINANCIALREPORT FinancialReport1, CORPORATION oCorporation
            where oRevenue.REVENUEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
              and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
              and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
              and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
              and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
              and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
              and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2016
            group by oCorporation.HASLEGALNAME
            having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 1000000.0)
        """;

    public static IQuery Fiben135(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben135.hql | HqlQuery
```hql
select count(oOuterCorporation.HASLEGALNAME) as AggResult1
from CORPORATION oOuterCorporation
where oOuterCorporation.HASLEGALNAME in (
    select oCorporation.HASLEGALNAME
    from REVENUE oRevenue, ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1, ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1, FINANCIALREPORT FinancialReport1, CORPORATION oCorporation
    where oRevenue.REVENUEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
      and ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
      and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
      and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
      and ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
      and ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2016
    group by oCorporation.HASLEGALNAME
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 1000000.0)
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The five entities are mapped as one mapping document, Fiben.hbm.xml, with auto-import=true; class names are written as Fiben.<NAME> with no assembly attribute on the root, so the caller's build resolves the assembly.",
    "Every table is mapped with schema={{schema}} on its class element; no other schema text appears in the answer.",
    "All foreign-key columns (ISPROVIDEDBY, ISMEMBEROF, ISCLASSIFIEDBY, ISDOMICILEDIN, ELEMENTOFFINANCIALSTATEMENTID/REVENUEID as keys) are mapped as plain scalar properties, not many-to-one or one-to-many associations, because the given entity classes have no navigation properties; the query therefore uses theta-style joins in the where clause instead of association joins.",
    "Primary keys use the assigned generator, since the tables have no identity and the input assigns no generation strategy.",
    "Property types are explicit for long (Int64), long? (Int64), string (String) and double? (Double). DateOnly? properties have no type attribute and rely on NHibernate's default type inference for DateOnly, which I assume exists in NHibernate 5.7.0 (I did not verify this).",
    "The CHAR(5) column ISCOMPUTED is mapped as a string; values are returned padded as SQL Server returns them, which matches the source SQL. The query does not depend on it.",
    "Fiben135 is translated to HQL, not native SQL, so no SqlQuery file is produced. The HQL text is repeated as a private constant in the C# query file so that CreateQuery receives it.",
    "The literal 1.0E6 of the source is written as 1000000.0 in HQL, to avoid depending on exponent-literal support in the HQL grammar; both compare the same AVG value.",
    "The HQL select has one item, so NHibernate returns each row as a scalar (a long for count) rather than as a one-element object array. I did not add a second select item, because the specification lists only AggResult1. The caller must read the scalar as the single field AggResult1 of each row.",
    "count(HASLEGALNAME) counts only non-null values, and the IN subquery excludes NULL group keys under SQL three-valued logic; both the source SQL and the HQL use the same SQL semantics, since HQL is executed by SQL Server.",
    "The query method is named Fiben135 and lives in a static class Fiben135Queries, because a class cannot share the name of its method in the same scope; the namespace is Fiben, as in the input.",
    "The inner joins of the source are written as theta joins with equivalent conditions; their semantics are the same for inner joins."
  ]
}
```