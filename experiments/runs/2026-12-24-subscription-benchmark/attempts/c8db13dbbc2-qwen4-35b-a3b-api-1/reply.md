FILE: LISTEDSECURITY.cs | CSharpEntity
```csharp
using System;

namespace Fiben;

public class LISTEDSECURITY
{
    public virtual long LISTEDSECURITYID { get; set; }

    public virtual long? HASLASTTRADEDVALUE { get; set; }

    public virtual DateTime? HASLISTINGDATE { get; set; }

    public virtual string? HASTICKERSYMBOL { get; set; }

    public virtual string? HASLEGALNAME { get; set; }
}
```

FILE: SECURITIESTRANSACTION.cs | CSharpEntity
```csharp
using System;

namespace Fiben;

public class SECURITIESTRANSACTION
{
    public virtual long SECURITIESTRANSACTIONID { get; set; }

    public virtual long? ISFACILITATEDBY { get; set; }

    public virtual long? HASPRICE { get; set; }

    public virtual long? REFERSTO { get; set; }

    public virtual string? HASTYPE { get; set; }

    public virtual DateTime? HASSETTLEMENTDATE { get; set; }

    public virtual double? HASCOUNT { get; set; }
}
```

FILE: LISTEDSECURITY.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   auto-import="true"
                   default-access="property"
                   default-lazy="false">

  <class name="Fiben.LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>

    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" not-null="false"/>
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" not-null="false"/>
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" not-null="false"/>
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" not-null="false"/>
  </class>

</hibernate-mapping>
```

FILE: SECURITIESTRANSACTION.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   auto-import="true"
                   default-access="property"
                   default-lazy="false">

  <class name="Fiben.SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>

    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="Int64" not-null="false"/>
    <property name="HASPRICE" column="HASPRICE" type="Int64" not-null="false"/>
    <property name="REFERSTO" column="REFERSTO" type="Int64" not-null="false"/>
    <property name="HASTYPE" column="HASTYPE" type="String" length="1024" not-null="false"/>
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" not-null="false"/>
    <property name="HASCOUNT" column="HASCOUNT" type="Double" not-null="false"/>
  </class>

</hibernate-mapping>
```

FILE: Fiben52.cs | CSharpQuery
```csharp
using System;
using NHibernate;

namespace Fiben;

public static class Fiben52
{
    private const string Hql =
        "select sum(o.HASCOUNT), s.HASTICKERSYMBOL, s.HASLEGALNAME " +
        "from Fiben.SECURITIESTRANSACTION o, Fiben.LISTEDSECURITY s " +
        "where o.REFERSTO = s.LISTEDSECURITYID " +
        "and o.HASTYPE = :hastype " +
        "and s.HASLEGALNAME = :haslegalname " +
        "and o.HASSETTLEMENTDATE >= :fromdate " +
        "and o.HASSETTLEMENTDATE <= :todate " +
        "group by s.HASTICKERSYMBOL, s.HASLEGALNAME";

    public static IQuery Fiben52(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetParameter("hastype", "1")
            .SetParameter("haslegalname", "International Business Machines Corporation")
            .SetParameter("fromdate", new DateTime(2016, 1, 1, 0, 0, 0))
            .SetParameter("todate", new DateTime(2016, 12, 31, 23, 59, 0));
    }
}
```

FILE: Fiben52.hql | HqlQuery
```hql
select sum(o.HASCOUNT), s.HASTICKERSYMBOL, s.HASLEGALNAME
from Fiben.SECURITIESTRANSACTION o, Fiben.LISTEDSECURITY s
where o.REFERSTO = s.LISTEDSECURITYID
  and o.HASTYPE = :hastype
  and s.HASLEGALNAME = :haslegalname
  and o.HASSETTLEMENTDATE >= :fromdate
  and o.HASSETTLEMENTDATE <= :todate
group by s.HASTICKERSYMBOL, s.HASLEGALNAME
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping documents carry no assembly attribute on <hibernate-mapping> and no assembly part in the <class name> attributes (they hold only the namespace-qualified class name, e.g. Fiben.LISTEDSECURITY), on the reading that the caller's build supplies/replaces the assembly name; the caller must resolve the bare names against its own assembly.",
    "The entity classes use property access (default-access=\"property\"), since the input classes are auto-implemented properties with no accessible backing fields.",
    "The foreign key REFERSTO -> LISTEDSECURITY.LISTEDSECURITYID is not mapped as a navigation property (the input classes expose only scalars), so the query joins the two entities ad hoc in the from clause (cross join filtered by o.REFERSTO = s.LISTEDSECURITYID), which SQL Server evaluates as the same row set as the source INNER JOIN.",
    "The source query has no named parameters; its literals were turned into four query parameters invented by me (hastype, haslegalname, fromdate, todate) and are bound inside the method, because the method takes only the session. The date bounds are bound as DateTime(2016,1,1,0,0,0) and DateTime(2016,12,31,23,59,0), matching '2016-01-01 00:00:00.000' and '2016-12-31 23:59:00.000'.",
    "The result is an HQL tuple projection in the order sum(HASCOUNT), HASTICKERSYMBOL, HASLEGALNAME (columns AggResult1, oListedSecurity_hasTickerSymbol, oListedSecurity_hasLegalName); no aliases were written because the rows are read positionally as arrays.",
    "The static holder class of the query is named Fiben52, the same as the query name, and holds the single method Fiben52(ISession).",
    "Identifiers are written exactly as the database spells them (LISTEDSECURITY, SECURITIESTRANSACTION, LISTEDSECURITYID, ...); with hbm2ddl.keywords = none no quoting is emitted and none of these names is a T-SQL reserved word.",
    "The schema {{schema}} is written explicitly on both class mappings; no default_schema is assumed.",
    "Ids use generator class=\"assigned\" with unsaved-value=\"0\" because the columns are not IDENTITY; the translated code only reads, it never inserts or updates.",
    "Property types follow the DDL: BIGINT -> Int64, DATETIME2 -> DateTime, NVARCHAR(1024) -> String(1024), FLOAT -> Double."
  ]
}
```