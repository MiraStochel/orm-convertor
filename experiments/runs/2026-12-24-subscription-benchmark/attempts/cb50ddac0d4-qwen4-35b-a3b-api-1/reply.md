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

  <class entity-name="CORPORATION" name="Fiben.CORPORATION" table="{{schema}}.CORPORATION" lazy="false">
    <id name="CORPORATIONID" column="CORPORATIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="Int64" not-null="false" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="Int64" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" not-null="false">
      <length max="1024" />
    </property>
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" not-null="false">
      <length max="1024" />
    </property>
  </class>

  <class entity-name="ELEMENTOFFINANCIALSTATEMENT" name="Fiben.ELEMENTOFFINANCIALSTATEMENT" table="{{schema}}.ELEMENTOFFINANCIALSTATEMENT" lazy="false">
    <id name="ELEMENTOFFINANCIALSTATEMENTID" column="ELEMENTOFFINANCIALSTATEMENTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASMETRICYEARCALENDAR" column="HASMETRICYEARCALENDAR" type="Int64" not-null="false" />
    <property name="HASMETRICSTARTDATE" column="HASMETRICSTARTDATE" type="Date" not-null="false" />
    <property name="HASDOCUMENTTYPE" column="HASDOCUMENTTYPE" type="String" not-null="false">
      <length max="1024" />
    </property>
    <property name="HASMETRICENDQUARTER" column="HASMETRICENDQUARTER" type="String" not-null="false">
      <length max="1024" />
    </property>
    <property name="HASUNIT" column="HASUNIT" type="String" not-null="false">
      <length max="1024" />
    </property>
    <property name="APPLICABLEPERIOD" column="APPLICABLEPERIOD" type="String" not-null="false">
      <length max="1024" />
    </property>
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" not-null="false">
      <length max="1024" />
    </property>
    <property name="HASMETRICENDDATE" column="HASMETRICENDDATE" type="Date" not-null="false" />
    <property name="ISCOMPUTED" column="ISCOMPUTED" type="String" not-null="false">
      <length max="5" />
    </property>
    <property name="HASMETRICVALUE" column="HASMETRICVALUE" type="Double" not-null="false" />
    <property name="HASMETRICYEARFISCAL" column="HASMETRICYEARFISCAL" type="Int64" not-null="false" />
    <property name="HASURL" column="HASURL" type="String" not-null="false">
      <length max="1024" />
    </property>
    <property name="HASMETRICCONTEXTDIMENSIONS" column="HASMETRICCONTEXTDIMENSIONS" type="String" not-null="false">
      <length max="1024" />
    </property>
    <property name="HASMETRICSTARTQUARTER" column="HASMETRICSTARTQUARTER" type="String" not-null="false">
      <length max="1024" />
    </property>
  </class>

  <class entity-name="ELEMENTSOFFINANCIALREPORT" name="Fiben.ELEMENTSOFFINANCIALREPORT" table="{{schema}}.ELEMENTSOFFINANCIALREPORT" lazy="false">
    <id name="ELEMENTSOFFINANCIALREPORTID" column="ELEMENTSOFFINANCIALREPORTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISMEMBEROF" column="ISMEMBEROF" type="Int64" not-null="false" />
  </class>

  <class entity-name="FINANCIALREPORT" name="Fiben.FINANCIALREPORT" table="{{schema}}.FINANCIALREPORT" lazy="false">
    <id name="FINANCIALREPORTID" column="FINANCIALREPORTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="Int64" not-null="false" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" not-null="false">
      <length max="1024" />
    </property>
  </class>

  <class entity-name="REVENUE" name="Fiben.REVENUE" table="{{schema}}.REVENUE" lazy="false">
    <id name="REVENUEID" column="REVENUEID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASNAME" column="HASNAME" type="String" not-null="false">
      <length max="1024" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: Fiben135.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben135Query
{
    private const string Hql = @"select count(oOuterCorporation.HASLEGALNAME)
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
)";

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
  "model": "Claude Opus 4.5 (as delivered through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input (Fiben) was kept for the entity classes and the query file, following the rule that the input namespace is used when it has one.",
    "Every table is written with the schema prefix {{schema}} in the table annotations of the single hbm.xml mapping document; no table is created, altered or dropped.",
    "One mapping document (Fiben.hbm.xml) holds all five classes. Each class carries an explicit entity-name equal to its simple class name (CORPORATION, ELEMENTOFFINANCIALSTATEMENT, ELEMENTSOFFINANCIALREPORT, FINANCIALREPORT, REVENUE), and the class name attribute uses the full type name Fiben.<Class>, so the HQL can refer to the short entity names. The root element carries no assembly attribute.",
    "The primary keys are BIGINT NOT NULL columns with no IDENTITY in the DDL, so each id is mapped with type Int64 and generator class assigned.",
    "No NHibernate associations (one-to-one/many-to-one) were mapped for the foreign keys; the input classes expose plain long? columns and the query joins the unrelated entities explicitly in HQL. This keeps the mapped columns identical to the table columns.",
    "The joins of the source SQL were rewritten as HQL theta-joins (comma-separated aliases with equality conditions in the WHERE clause) rather than entity association joins, because no associations are mapped. The join graph and therefore the row set is the same.",
    "The literal 1.0E6 of the source was written as 1000000.0 in the HQL HAVING clause; AVG of the DOUBLE mapped column is compared with the same value.",
    "The outer aggregate count(oOuterCorporation.HASLEGALNAME) is emitted as count(column) in HQL, counting non-null values exactly as COUNT(oOuterCorporation.HASLEGALNAME) does in T-SQL. Because the outer WHERE restricts HASLEGALNAME to the subquery result (which never yields a match for NULL), counting non-null values and counting rows agree here.",
    "The projection has a single field (AggResult1); NHibernate returns that single field as a scalar per row for a one-column HQL select rather than as an object array. The HQL text lists the single field in the required order.",
    "The two DATE columns (HASMETRICSTARTDATE, HASMETRICENDDATE) are kept as DateOnly? in the entity class as in the input, but are explicitly mapped with NHibernate's built-in Date type so that the session factory builds without needing a CLR type the driver version may not know. This affects only entity materialisation of those columns, which the query does not read; the query only touches CORPORATION.HASLEGALNAME, ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD, HASMETRICYEARFISCAL and HASMETRICVALUE.",
    "Column lengths from the DDL (1024 for the NVARCHAR columns, 5 for the CHAR(5) ISCOMPUTED) are declared with <length>; they do not affect the generated SELECT. The binary collation of the string columns needs no mapping construct.",
    "The query method is named Fiben135 as in the source and takes only the ISession; it has no parameters, so no parameter is set on the returned IQuery.",
    "The translation is written in HQL (roles CSharpQuery + HqlQuery); no native SQL file was produced because no session.CreateSQLQuery is used."
  ]
}
```