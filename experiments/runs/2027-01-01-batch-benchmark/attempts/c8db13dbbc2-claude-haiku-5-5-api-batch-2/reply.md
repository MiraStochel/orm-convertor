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

FILE: Fiben.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">
  <class name="Fiben.LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="Fiben.SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="Int64" />
    <property name="HASPRICE" column="HASPRICE" type="Int64" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" />
    <property name="HASTYPE" column="HASTYPE" type="String" length="1024" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" />
  </class>
</hibernate-mapping>
```

FILE: Fiben52.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben52Queries
{
    public static IQuery Fiben52(ISession session)
    {
        const string hql = "select sum(s.HASCOUNT), l.HASTICKERSYMBOL, l.HASLEGALNAME from SECURITIESTRANSACTION s, LISTEDSECURITY l where s.REFERSTO = l.LISTEDSECURITYID and s.HASTYPE = '1' and l.HASLEGALNAME = 'International Business Machines Corporation' and s.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000' and s.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000' group by l.HASTICKERSYMBOL, l.HASLEGALNAME";
        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben52.hql | HqlQuery
```sql
select sum(s.HASCOUNT), l.HASTICKERSYMBOL, l.HASLEGALNAME from SECURITIESTRANSACTION s, LISTEDSECURITY l where s.REFERSTO = l.LISTEDSECURITYID and s.HASTYPE = '1' and l.HASLEGALNAME = 'International Business Machines Corporation' and s.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000' and s.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000' group by l.HASTICKERSYMBOL, l.HASLEGALNAME
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben52 is translated to HQL rather than to native SQL, so no SqlQuery file is written. The HQL uses the theta-style join 'from SECURITIESTRANSACTION s, LISTEDSECURITY l where s.REFERSTO = l.LISTEDSECURITYID', which gives the same inner-join semantics as the source.",
    "REFERSTO stays a plain long? property, as the input class has it, so no many-to-one association is mapped and the entity shapes are unchanged. The foreign key in the database is not mapped.",
    "The projection has no 'as' aliases in the HQL select clause. The source aliases (AggResult1, oListedSecurity_hasTickerSymbol, oListedSecurity_hasLegalName) are carried by position, since Fiben52 reads the rows by order.",
    "The date and text literals of the source are kept verbatim in the HQL, so the comparisons run on the same values as in the source SQL. The literal dates contain colons inside quoted strings; HQL treats quoted literals as tokens, so they are not read as parameters. No parameters are added, because the source query has none.",
    "Entity names in HQL are the unqualified class names, which works because auto-import is true on the hibernate-mapping root. The mapping class names are fully qualified (Fiben.LISTEDSECURITY, Fiben.SECURITIESTRANSACTION) and the root carries no assembly attribute, as the rules require.",
    "Both primary keys are BIGINT NOT NULL without identity in the database, so the id generator is 'assigned'.",
    "The DATETIME2(6) columns are mapped with the DateTime type, which NHibernate reads without loss. The FLOAT column is mapped with Double, and the NVARCHAR(1024) columns with String and length 1024.",
    "The entity files carry 'using System;' for DateTime, because the entity shape names no implicit usings. The query file carries 'using NHibernate;' and uses the implicit usings as named.",
    "The schema placeholder {{schema}} is written in the schema attribute of each class element, as the rules require.",
    "The names of the query class (Fiben52Queries) and the file names (Fiben52.cs, Fiben52.hql, Fiben.hbm.xml) are chosen by the translation. The namespace Fiben is the namespace of the input entity classes."
  ]
}
```