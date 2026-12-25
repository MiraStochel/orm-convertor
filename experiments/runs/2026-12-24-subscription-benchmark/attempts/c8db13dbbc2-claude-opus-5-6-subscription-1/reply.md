FILE: LISTEDSECURITY.cs | CSharpEntity
```csharp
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>
</hibernate-mapping>
```

FILE: SECURITIESTRANSACTION.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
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

public static class Fiben52Query
{
    private const string Hql = """
        select sum(oSecuritiesTransaction.HASCOUNT) as AggResult1, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName
        from SECURITIESTRANSACTION oSecuritiesTransaction
        inner join LISTEDSECURITY oListedSecurity with oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
        where oSecuritiesTransaction.HASTYPE = '1'
          and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
          and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
          and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
        group by oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
        """;

    public static IQuery Fiben52(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben52.hql | HqlQuery
```sql
select sum(oSecuritiesTransaction.HASCOUNT) as AggResult1, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName
from SECURITIESTRANSACTION oSecuritiesTransaction
inner join LISTEDSECURITY oListedSecurity with oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
where oSecuritiesTransaction.HASTYPE = '1'
  and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
group by oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was ignored.",
    "The interface supplied environment information (working directory, operating system, shell, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "REFERSTO stays a plain nullable long property, as in the input class, and is not mapped as a many-to-one association; the join is therefore written as an HQL entity join with an explicit 'with' condition.",
    "The primary keys are assigned by the application (generator 'assigned'), because the tables declare no identity column and no sequence.",
    "The constants of the source query stay literals in the HQL, including the date bounds, which SQL Server converts to datetime2 as it does in the source query; the method therefore takes only the session.",
    "The static class is named Fiben52Query because a C# class cannot contain a method with its own name; the method keeps the name Fiben52.",
    "The entity files and the query file rely on the implicit usings System, System.Collections.Generic and System.Linq that the caller supplies.",
    "The mapping documents name the namespace Fiben but no assembly, which the caller's build supplies.",
    "The code was neither compiled nor run."
  ]
}
```