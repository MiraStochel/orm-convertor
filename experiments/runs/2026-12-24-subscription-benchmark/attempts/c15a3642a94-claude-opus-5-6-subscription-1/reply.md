FILE: FINANCIALSERVICEACCOUNT.cs | CSharpEntity
```csharp
using System;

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

FILE: PERSON.cs | CSharpEntity
```csharp
using System;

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

FILE: FINANCIALSERVICEACCOUNT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" />
  </class>
</hibernate-mapping>
```

FILE: HOLDING.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" />
    <property name="REFERSTO" column="REFERSTO" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" length="1024" />
    <property name="HASCOUNT" column="HASCOUNT" />
  </class>
</hibernate-mapping>
```

FILE: LISTEDSECURITY.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" length="1024" />
  </class>
</hibernate-mapping>
```

FILE: PERSON.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" />
    <property name="HASGENDER" column="HASGENDER" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" length="1024" />
  </class>
</hibernate-mapping>
```

FILE: Fiben215.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben215Query
{
    private const string Hql = """
        select sum(oHolding.HASCOUNT) as AggResult1, oPerson.HASPERSONNAME as oPerson_hasPersonName
        from HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT financialServiceAccount1, PERSON oPerson
        where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
          and oHolding.ISHELDBY = financialServiceAccount1.FINANCIALSERVICEACCOUNTID
          and financialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
          and oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
        group by oPerson.HASPERSONNAME
        having sum(oHolding.HASCOUNT) < (
            select sum(oInnerHolding.HASCOUNT)
            from HOLDING oInnerHolding, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1, PERSON oInnerPerson
            where oInnerHolding.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
              and oInnerHolding.ISHELDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
              and innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
              and oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT'
              and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
        )
        """;

    public static IQuery Fiben215(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben215.hql | HqlQuery
```sql
select sum(oHolding.HASCOUNT) as AggResult1, oPerson.HASPERSONNAME as oPerson_hasPersonName
from HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT financialServiceAccount1, PERSON oPerson
where oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oHolding.ISHELDBY = financialServiceAccount1.FINANCIALSERVICEACCOUNTID
  and financialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
  and oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
group by oPerson.HASPERSONNAME
having sum(oHolding.HASCOUNT) < (
    select sum(oInnerHolding.HASCOUNT)
    from HOLDING oInnerHolding, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1, PERSON oInnerPerson
    where oInnerHolding.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerHolding.ISHELDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
      and innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
      and oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT'
      and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was not used for the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report.",
    "The interface supplied system instructions for the agent (among them a note on time estimates and on handling downloaded files); they were not used for the translation."
  ],
  "assumptions": [
    "The foreign key columns stay scalar long? properties, as in the input classes; no many-to-one associations were added.",
    "The inner joins of the source are written as comma-separated entities with the join conditions in the where clause, which is equivalent for inner joins, because the mapping has no associations to join over.",
    "The primary keys are mapped with the generator 'assigned', since the tables have no identity columns.",
    "The alias FinancialServiceAccount1 is written financialServiceAccount1 in the HQL; it does not appear in the result.",
    "The class that holds the query method is named Fiben215Query, because a C# class cannot contain a method with its own name; the method keeps the name Fiben215.",
    "The mapping documents name the namespace Fiben but no assembly, which the caller's build supplies.",
    "The translation was neither compiled nor run."
  ]
}
```