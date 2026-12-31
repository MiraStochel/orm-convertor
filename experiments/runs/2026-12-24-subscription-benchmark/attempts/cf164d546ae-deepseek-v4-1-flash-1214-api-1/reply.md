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

FILE: FibenMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" not-null="false" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" not-null="false" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" not-null="false" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" not-null="false" />
  </class>

  <class name="HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="Int64" not-null="false" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" not-null="false" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="String" length="1024" not-null="false" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" not-null="false" />
  </class>

  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" not-null="false" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" not-null="false" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" not-null="false" />
  </class>

  <class name="PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="Int64" not-null="false" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="Int64" not-null="false" />
    <property name="HASGENDER" column="HASGENDER" type="String" length="1024" not-null="false" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" not-null="false" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="String" length="1024" not-null="false" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="String" length="1024" not-null="false" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="String" length="1024" not-null="false" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="String" length="1024" not-null="false" />
  </class>
</hibernate-mapping>
```

FILE: Fiben160.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben160Query
{
    public static IQuery Fiben160(ISession session)
    {
        const string hql = """
            select count(oOuterPerson.HASPERSONNAME) as AggResult1
            from PERSON oOuterPerson
            where oOuterPerson.HASPERSONNAME in (
                select oPerson.HASPERSONNAME
                from HOLDING oHolding,
                     LISTEDSECURITY oListedSecurity,
                     FINANCIALSERVICEACCOUNT FinancialServiceAccount1,
                     PERSON oPerson
                where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
                  and oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                  and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
                group by oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
                having sum(oHolding.HASCOUNT) > 1000.0
            )
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben160.hql | HqlQuery
```hql
select count(oOuterPerson.HASPERSONNAME) as AggResult1
from PERSON oOuterPerson
where oOuterPerson.HASPERSONNAME in (
    select oPerson.HASPERSONNAME
    from HOLDING oHolding,
         LISTEDSECURITY oListedSecurity,
         FINANCIALSERVICEACCOUNT FinancialServiceAccount1,
         PERSON oPerson
    where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
      and oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
      and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
    group by oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
    having sum(oHolding.HASCOUNT) > 1000.0
)
```

REPORT:
```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace was kept as Fiben, matching the input entity files.",
    "The SQL INNER JOINs were expressed as HQL comma joins with equivalent equality predicates in the WHERE clause.",
    "Foreign-key columns were mapped as nullable scalar properties because the input entities expose them as scalar properties; no association properties were added.",
    "The SQL Server datetime2(6) columns were mapped with NHibernate's DateTime type, which is sufficient for querying and reading because schema generation and validation are not performed.",
    "The query was translated to HQL rather than native SQL, so no SqlQuery file is emitted.",
    "The {{schema}} placeholder is used in every HBM class mapping and is left for the caller to replace."
  ]
}
```