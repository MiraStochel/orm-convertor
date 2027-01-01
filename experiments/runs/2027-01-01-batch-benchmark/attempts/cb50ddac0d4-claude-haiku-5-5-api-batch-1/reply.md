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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Fiben.CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="long" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="long" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" length="1024" />
  </class>

  <class name="Fiben.ELEMENTOFFINANCIALSTATEMENT" table="ELEMENTOFFINANCIALSTATEMENT" schema="{{schema}}">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" type="long" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" type="string" length="1024" />
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" type="string" length="1024" />
    <property name="HASUNIT" column="HASUNIT" type="string" length="1024" />
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" type="string" length="1024" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="string" length="1024" />
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" type="string" length="5" />
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" type="double" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" type="long" />
    <property name="HASURL" column="HASURL" type="string" length="1024" />
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" type="string" length="1024" />
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" type="string" length="1024" />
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
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="string" length="1024" />
  </class>

  <class name="Fiben.REVENUE" table="REVENUE" schema="{{schema}}">
    <id name="REVENUEID" column="REVENUEID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" type="string" length="1024" />
  </class>

</hibernate-mapping>
```

FILE: Fiben135.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben135Queries
{
    public static IQuery Fiben135(ISession session)
    {
        const string hql = """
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
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 1000000.0
)
""";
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
    having avg(ElementOfFinancialStatement1.HASMETRICVALUE) > 1000000.0
)
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben135 is a native SQL query in the input; it is translated to HQL (Fiben135.hql, embedded also as a raw string literal in Fiben135.cs) rather than to CreateSQLQuery, so no SqlQuery file is produced. The method is Fiben135(ISession session) returning session.CreateQuery(hql), in a static class named Fiben135Queries.",
    "The input entities hold foreign-key columns as scalar properties (e.g. ISPROVIDEDBY), not as associations, and the entity files must keep those properties; therefore no many-to-one or set mappings are created, and the joins are written as theta-style joins in the WHERE clause instead of navigating associations.",
    "Theta-style joins are used in HQL rather than explicit joins with an ON clause, to avoid depending on ad-hoc join support; the join predicates and filters are the same as in the SQL.",
    "The literal 1.0E6 is written as 1000000.0 in HQL to avoid depending on exponent-literal parsing; both denote the same value compared against a FLOAT average.",
    "The HQL keeps the original aliases (oOuterCorporation, oCorporation, oRevenue, ElementOfFinancialStatement1, ElementsOfFinancialReport1, FinancialReport1); the redundant pair of bounds on HASMETRICYEARFISCAL is kept as written.",
    "Entity names are the unqualified class names, which work in HQL through the default auto-import; mapping names are Fiben.<ClassName>, and the root element carries no assembly attribute as required.",
    "All primary keys are BIGINT and mapped with the 'assigned' generator, since the input does not say how keys are generated.",
    "Property types: BIGINT as type long, NVARCHAR(1024) as type string with length 1024, CHAR(5) as type string with length 5, FLOAT as type double. The DATE properties (DateOnly?) have no explicit type attribute and rely on NHibernate's reflection-based type guessing for DateOnly; I did not verify that an explicit type name is needed for NHibernate 5.7.0.",
    "Column collations (Latin1_General_100_BIN2) are not mapped; they are database-side properties and do not change the mapping.",
    "Mapping is a single file Fiben.hbm.xml containing all five classes; the schema placeholder {{schema}} is written as the schema attribute of every class.",
    "Nullable value-type properties (long?, double?) are mapped with the non-nullable type names long and double; NHibernate handles NULL by its null-aware type base, so no separate nullable type is used.",
    "The count in the projection is named AggResult1 and is read as a single-element array per row, as the caller expects; the row order is not significant.",
    "The session factory and the default schema are as specified by the caller; no connection, naming strategy or other configuration is included."
  ]
}
```