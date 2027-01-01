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
    <id name="CONTRACTID" column="CONTRACTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASCONTRACTPARTY" column="HASCONTRACTPARTY" type="long" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="long" />
    <property name="HASEFFECTIVEDATE" column="HASEFFECTIVEDATE" type="DateTime" />
    <property name="HASPOSITION" column="HASPOSITION" type="string" />
    <property name="HASEXPIRATIONDATE" column="HASEXPIRATIONDATE" type="DateTime" />
    <property name="HASTITLE" column="HASTITLE" type="string" />
  </class>

  <class name="CONTRACTPARTY" table="CONTRACTPARTY" schema="{{schema}}">
    <id name="CONTRACTPARTYID" column="CONTRACTPARTYID" type="long">
      <generator class="assigned" />
    </id>
  </class>

  <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="long" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="long" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" />
  </class>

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

  <class name="SECURITY" table="SECURITY" schema="{{schema}}">
    <id name="SECURITYID" column="SECURITYID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISTRADEDON" column="ISTRADEDON" type="long" />
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="long" />
  </class>

</hibernate-mapping>
```

FILE: Fiben201.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben201Queries
{
    private const string Hql = """
select oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oHolding.HASCOUNT, oHolding.HASDESCRIPTION
from HOLDING oHolding, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson, LISTEDSECURITY oListedSecurity, SECURITY Security1, CORPORATION oCorporation
where oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
  and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
  and oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oListedSecurity.LISTEDSECURITYID = Security1.SECURITYID
  and Security1.ISPROVIDEDBY = oCorporation.CORPORATIONID
  and oCorporation.HASLEGALNAME not in (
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
```text
select oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oHolding.HASCOUNT, oHolding.HASDESCRIPTION
from HOLDING oHolding, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson, LISTEDSECURITY oListedSecurity, SECURITY Security1, CORPORATION oCorporation
where oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
  and FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
  and oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oListedSecurity.LISTEDSECURITYID = Security1.SECURITYID
  and Security1.ISPROVIDEDBY = oCorporation.CORPORATIONID
  and oCorporation.HASLEGALNAME not in (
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
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben201 is translated as HQL (CSharpQuery plus HqlQuery), not as LINQ or native SQL. The projection is a select of five unaliased properties, so each row comes back as object[] in the given order.",
    "The source's INNER JOINs are written as theta-style joins in from and where clauses, because no associations are mapped and ad-hoc ON joins are avoided. All joins are inner, so the rows are the same.",
    "The NOT IN subquery is kept as written, including its correlation to oPerson.HASPERSONNAME, so NULL semantics of NOT IN are unchanged.",
    "The HQL text is embedded as a raw string constant in the C# file so that the method can return session.CreateQuery(Hql) as specified. The identical text is in Fiben201.hql.",
    "The static class is named Fiben201Queries because a C# member cannot share the name of its enclosing class; the method is named Fiben201 as the query is.",
    "No associations are mapped. Foreign key columns are mapped as plain scalar properties, as the entity classes of the input declare them.",
    "Entity names: the hibernate-mapping root has namespace=\"Fiben\" and no assembly attribute. Unqualified class names in HQL rely on the default auto-import.",
    "Mapping type names: long for BIGINT, int for INT, double for FLOAT, string for NVARCHAR, DateTime for DATETIME2. Nullability follows the nullable CLR types and columns. No length or precision is declared.",
    "Every id uses the assigned generator, because the source supplies the keys and the caller creates no rows.",
    "Schema: every table, in the mapping's schema attribute and in the HQL, is the table of the input, with the schema placeholder as the schema. The HQL itself names entities, not tables, so it carries no schema text.",
    "The input SQL file Fiben201.sql is not translated to a SqlQuery file, because the HQL form is used.",
    "No identifiers are quoted. None of the table or column names is a reserved word in SQL Server, and hbm2ddl.keywords is none.",
    "Entity properties are public virtual with no attributes, as the answer form requires. Nullable reference types are declared on the string properties."
  ]
}
```