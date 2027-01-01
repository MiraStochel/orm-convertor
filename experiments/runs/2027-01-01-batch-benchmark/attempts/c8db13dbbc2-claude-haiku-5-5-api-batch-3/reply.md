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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" length="1024" />
  </class>
</hibernate-mapping>
```

FILE: SECURITIESTRANSACTION.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="Int64" />
    <property name="HASPRICE" column="HASPRICE" type="Int64" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" />
    <property name="HASTYPE" column="HASTYPE" type="string" length="1024" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" />
    <property name="HASCOUNT" column="HASCOUNT" type="double" />
  </class>
</hibernate-mapping>
```

FILE: Fiben52.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben52Query
{
    public static IQuery Fiben52(ISession session)
    {
        const string hql = """
            select sum(oSecuritiesTransaction.HASCOUNT), oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
            from SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity
            where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
              and oSecuritiesTransaction.HASTYPE = :hasType
              and oListedSecurity.HASLEGALNAME = :legalName
              and oSecuritiesTransaction.HASSETTLEMENTDATE >= :settlementFrom
              and oSecuritiesTransaction.HASSETTLEMENTDATE <= :settlementTo
            group by oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
            """;

        return session.CreateQuery(hql)
            .SetString("hasType", "1")
            .SetString("legalName", "International Business Machines Corporation")
            .SetDateTime("settlementFrom", new DateTime(2016, 1, 1, 0, 0, 0))
            .SetDateTime("settlementTo", new DateTime(2016, 12, 31, 23, 59, 0));
    }
}
```

FILE: Fiben52.hql | HqlQuery
```hql
select sum(oSecuritiesTransaction.HASCOUNT), oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
from SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.HASTYPE = :hasType
  and oListedSecurity.HASLEGALNAME = :legalName
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= :settlementFrom
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= :settlementTo
group by oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity namespace is Fiben, the namespace of the input; each entity class is mapped in its own hbm.xml file, with the root element carrying no assembly attribute and the class names written with their namespace.",
    "All primary keys are assigned by the application (the DDL has no IDENTITY), so the id generator is 'assigned'.",
    "REFERSTO stays a scalar property, as in the input entity; it is not mapped as a many-to-one, because that would change the property type of the input class.",
    "Column types follow the entity property types: BIGINT as Int64, DATETIME2 as DateTime, NVARCHAR(1024) as string with length 1024, FLOAT as double.",
    "The source SQL is translated to HQL, so no SqlQuery file is written. The query is a theta-style join (comma-separated entities with a where condition), which gives the same inner join as the source INNER JOIN ... ON.",
    "Entity names are the short class names LISTEDSECURITY and SECURITIESTRANSACTION; they resolve in HQL through NHibernate's default auto-import.",
    "The literals of the source query are passed as named HQL parameters set in C#: the string '1' and the legal name as strings, and the two settlement-date bounds as DateTime values 2016-01-01 00:00:00 and 2016-12-31 23:59:00. The values are the same as the source literals.",
    "The HQL select clause has no 'as' aliases, because the caller reads the three fields by position and NHibernate's HQL select aliases are not relied on. The order of the fields is the source order.",
    "The HQL text is embedded in the C# method as a constant raw string, identical to the .hql file.",
    "Query method and class names: the method is Fiben52 with the single parameter ISession session, in the static class Fiben52Query, in file Fiben52.cs.",
    "The SUM over the nullable FLOAT column yields a double or null, as in the source query."
  ]
}
```