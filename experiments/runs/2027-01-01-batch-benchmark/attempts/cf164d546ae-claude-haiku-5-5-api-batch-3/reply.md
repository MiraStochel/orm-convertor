FILE: FINANCIALSERVICEACCOUNT.cs | CSharpEntity
```csharp
namespace Fiben;

public class FINANCIALSERVICEACCOUNT
{
    public virtual long FINANCIALSERVICEACCOUNTID { get; set; }

    public virtual long? ISOWNEDBY { get; set; }

    public virtual long? ISMANAGEDBY { get; set; }

    public virtual int? HASACCOUNTNUMBER { get; set; }

    public virtual DateTime? HASSTARTDATE { get; set; }
}
```

FILE: HOLDING.cs | CSharpEntity
```csharp
namespace Fiben;

public class HOLDING
{
    public virtual long HOLDINGID { get; set; }

    public virtual long? ISHELDBY { get; set; }

    public virtual long? REFERSTO { get; set; }

    public virtual string? HASDESCRIPTION { get; set; }

    public virtual double? HASCOUNT { get; set; }
}
```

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

FILE: PERSON.cs | CSharpEntity
```csharp
namespace Fiben;

public class PERSON
{
    public virtual long PERSONID { get; set; }

    public virtual long? HASPLACEOFBIRTH { get; set; }

    public virtual long? HASCITIZENSHIP { get; set; }

    public virtual string? HASGENDER { get; set; }

    public virtual DateTime? HASDATEOFBIRTH { get; set; }

    public virtual string? HASPERSONNAME { get; set; }

    public virtual string? HASLASTNAME { get; set; }

    public virtual string? HASFIRSTNAME { get; set; }

    public virtual string? HASMIDDLENAMEORINITIAL { get; set; }
}
```

FILE: Fiben.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="long" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="long" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="int" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
  </class>
  <class name="HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="long" />
    <property name="REFERSTO" column="REFERSTO" type="long" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="string" />
    <property name="HASCOUNT" column="HASCOUNT" type="double" />
  </class>
  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="long" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" />
  </class>
  <class name="PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="long" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="long" />
    <property name="HASGENDER" column="HASGENDER" type="string" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="string" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="string" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="string" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="string" />
  </class>
</hibernate-mapping>
```

FILE: Fiben160.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben160Queries
{
    private const string Hql = """
select count(oOuterPerson.HASPERSONNAME) as AggResult1
from PERSON oOuterPerson
where oOuterPerson.HASPERSONNAME in (
    select oPerson.HASPERSONNAME
    from HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson
    where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
      and oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
      and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
    group by oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
    having sum(oHolding.HASCOUNT) > 1000.0)
""";

    public static IQuery Fiben160(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben160.hql | HqlQuery
```hql
select count(oOuterPerson.HASPERSONNAME) as AggResult1
from PERSON oOuterPerson
where oOuterPerson.HASPERSONNAME in (
    select oPerson.HASPERSONNAME
    from HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson
    where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
      and oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
      and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
    group by oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
    having sum(oHolding.HASCOUNT) > 1000.0)
```

REPORT:
```json
{
  "model": "Claude, Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the input namespace Fiben and the input class and property names; mapped properties are public virtual with the input's nullability.",
    "The mapping is one file, Fiben.hbm.xml, with namespace=\"Fiben\" and no assembly attribute; every table carries schema=\"{{schema}}\".",
    "Columns are mapped as plain properties, not as many-to-one associations, because the input entities hold the foreign keys as long? values; ids use the assigned generator because the caller inserts nothing.",
    "Property types: long for BIGINT, int for INT, double for FLOAT, string for NVARCHAR, DateTime for DATETIME2; NHibernate maps these to the columns of the given tables.",
    "Fiben160 is written in HQL rather than as native SQL or LINQ, so that each row comes back in the projection shape the caller expects (an array per row with the field AggResult1). The HQL uses theta-style joins in the from and where clauses, which are equivalent to the source INNER JOINs, because HQL ad-hoc ON joins on unrelated entities are not relied upon.",
    "The HQL subquery keeps the GROUP BY and HAVING of the source; the literal 1000.0 and the SUM over the nullable FLOAT column keep the source semantics.",
    "The query class is named Fiben160Queries, because a class named Fiben160 would clash with the method Fiben160; the file is named Fiben160.cs as the query.",
    "The HQL text is held in a raw string constant in Fiben160.cs and also written alone in Fiben160.hql; the two are identical.",
    "Because the HQL count is the only aggregate and the query is not parameterised, the method takes only ISession session."
  ]
}
```