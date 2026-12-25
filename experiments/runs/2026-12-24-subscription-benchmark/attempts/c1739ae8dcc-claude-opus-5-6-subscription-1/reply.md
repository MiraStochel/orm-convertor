FILE: CONTRACT.cs | CSharpEntity
```csharp
namespace Fiben;

public class CONTRACT
{
    public virtual long CONTRACTID { get; set; }

    public virtual long? HASCONTRACTPARTY { get; set; }

    public virtual long? ISMANAGEDBY { get; set; }

    public virtual DateTime? HASEFFECTIVEDATE { get; set; }

    public virtual string? HASPOSITION { get; set; }

    public virtual DateTime? HASEXPIRATIONDATE { get; set; }

    public virtual string? HASTITLE { get; set; }
}
```

FILE: CONTRACTPARTY.cs | CSharpEntity
```csharp
namespace Fiben;

public class CONTRACTPARTY
{
    public virtual long CONTRACTPARTYID { get; set; }
}
```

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

FILE: SECURITY.cs | CSharpEntity
```csharp
namespace Fiben;

public class SECURITY
{
    public virtual long SECURITYID { get; set; }

    public virtual long? ISTRADEDON { get; set; }

    public virtual long? ISPROVIDEDBY { get; set; }
}
```

FILE: Fiben.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">

  <class name="CONTRACT" table="CONTRACT" schema="{{schema}}">
    <id name="CONTRACTID" column="CONTRACTID">
      <generator class="assigned" />
    </id>
    <property name="HASCONTRACTPARTY" column="HASCONTRACTPARTY" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" />
    <property name="HASEFFECTIVEDATE" column="HASEFFECTIVEDATE" />
    <property name="HASPOSITION" column="HASPOSITION" length="1024" />
    <property name="HASEXPIRATIONDATE" column="HASEXPIRATIONDATE" />
    <property name="HASTITLE" column="HASTITLE" length="1024" />
  </class>

  <class name="CONTRACTPARTY" table="CONTRACTPARTY" schema="{{schema}}">
    <id name="CONTRACTPARTYID" column="CONTRACTPARTYID">
      <generator class="assigned" />
    </id>
  </class>

  <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" length="1024" />
  </class>

  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" />
  </class>

  <class name="HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" />
    <property name="REFERSTO" column="REFERSTO" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" length="1024" />
    <property name="HASCOUNT" column="HASCOUNT" />
  </class>

  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" length="1024" />
  </class>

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

  <class name="SECURITY" table="SECURITY" schema="{{schema}}">
    <id name="SECURITYID" column="SECURITYID">
      <generator class="assigned" />
    </id>
    <property name="ISTRADEDON" column="ISTRADEDON" />
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" />
  </class>

</hibernate-mapping>
```

FILE: Fiben201.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben201Query
{
    private const string Hql = """
        select oPerson.HASPERSONNAME as oPerson_hasPersonName,
               oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
               oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
               oHolding.HASCOUNT as oHolding_hasCount,
               oHolding.HASDESCRIPTION as oHolding_hasDescription
        from HOLDING oHolding
        inner join FINANCIALSERVICEACCOUNT financialServiceAccount1 with oHolding.ISHELDBY = financialServiceAccount1.FINANCIALSERVICEACCOUNTID
        inner join PERSON oPerson with financialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
        inner join LISTEDSECURITY oListedSecurity with oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
        inner join SECURITY security1 with oListedSecurity.LISTEDSECURITYID = security1.SECURITYID
        inner join CORPORATION oCorporation with security1.ISPROVIDEDBY = oCorporation.CORPORATIONID
        where oCorporation.HASLEGALNAME not in (
            select oInnerCorporation.HASLEGALNAME
            from CONTRACT oInnerContract, CONTRACTPARTY oInnerContractParty, CORPORATION oInnerCorporation, PERSON innerPerson1
            where oInnerContract.HASCONTRACTPARTY = oInnerContractParty.CONTRACTPARTYID
              and oInnerContract.ISMANAGEDBY = oInnerCorporation.CORPORATIONID
              and oInnerContractParty.CONTRACTPARTYID = innerPerson1.PERSONID
              and innerPerson1.HASPERSONNAME = oPerson.HASPERSONNAME
        )
        """;

    public static IQuery Fiben201(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben201.hql | HqlQuery
```sql
select oPerson.HASPERSONNAME as oPerson_hasPersonName,
       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
       oHolding.HASCOUNT as oHolding_hasCount,
       oHolding.HASDESCRIPTION as oHolding_hasDescription
from HOLDING oHolding
inner join FINANCIALSERVICEACCOUNT financialServiceAccount1 with oHolding.ISHELDBY = financialServiceAccount1.FINANCIALSERVICEACCOUNTID
inner join PERSON oPerson with financialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
inner join LISTEDSECURITY oListedSecurity with oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
inner join SECURITY security1 with oListedSecurity.LISTEDSECURITYID = security1.SECURITYID
inner join CORPORATION oCorporation with security1.ISPROVIDEDBY = oCorporation.CORPORATIONID
where oCorporation.HASLEGALNAME not in (
    select oInnerCorporation.HASLEGALNAME
    from CONTRACT oInnerContract, CONTRACTPARTY oInnerContractParty, CORPORATION oInnerCorporation, PERSON innerPerson1
    where oInnerContract.HASCONTRACTPARTY = oInnerContractParty.CONTRACTPARTYID
      and oInnerContract.ISMANAGEDBY = oInnerCorporation.CORPORATIONID
      and oInnerContractParty.CONTRACTPARTYID = innerPerson1.PERSONID
      and innerPerson1.HASPERSONNAME = oPerson.HASPERSONNAME
)
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK / Claude Code): general instructions, including a note on how to state time estimates; not used for the translation",
    "Environment information supplied by the interface: working directory, platform, shell, operating system version, model name, current date; not used for the translation",
    "The user's e-mail address, attached automatically by Claude Code; ignored"
  ],
  "assumptions": [
    "The foreign key columns stay scalar properties (long?) under their input names and are not mapped as many-to-one associations, so that the property names and types of the input are kept; the query therefore uses HQL entity joins (inner join Entity alias with condition).",
    "The primary keys are mapped with the generator 'assigned', because the tables define no identity column or sequence.",
    "The NOT IN condition of the last inner join's ON clause was moved to the where clause; for inner joins the two are equivalent, and the NULL behaviour of NOT IN is unchanged.",
    "The inner joins of the subquery are written as a comma-separated from list with the join conditions in its where clause, which is equivalent to the inner joins of the source.",
    "The column alias inside the subquery (oInnerCorporation_HASLEGALNAME) was dropped because it has no effect on the result.",
    "The aliases FinancialServiceAccount1 and Security1 are written with a lower-case first letter in HQL; they do not appear in the result.",
    "All eight classes are mapped in one document, Fiben.hbm.xml, whose namespace attribute is Fiben and which carries no assembly attribute.",
    "The class holding the query method is named Fiben201Query, because a C# class cannot contain a method with its own name.",
    "The code was neither compiled nor run."
  ]
}
```