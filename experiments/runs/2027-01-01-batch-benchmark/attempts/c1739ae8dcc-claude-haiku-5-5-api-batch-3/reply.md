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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.CONTRACT" table="CONTRACT" schema="{{schema}}">
    <id name="CONTRACTID" column="CONTRACTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASCONTRACTPARTY" column="HASCONTRACTPARTY" type="long" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="long" />
    <property name="HASEFFECTIVEDATE" column="HASEFFECTIVEDATE" type="DateTime" />
    <property name="HASPOSITION" column="HASPOSITION" type="string" length="1024" />
    <property name="HASEXPIRATIONDATE" column="HASEXPIRATIONDATE" type="DateTime" />
    <property name="HASTITLE" column="HASTITLE" type="string" length="1024" />
  </class>

  <class name="Fiben.CONTRACTPARTY" table="CONTRACTPARTY" schema="{{schema}}">
    <id name="CONTRACTPARTYID" column="CONTRACTPARTYID" type="long">
      <generator class="assigned" />
    </id>
  </class>

  <class name="Fiben.CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="long" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="long" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" length="1024" />
  </class>

  <class name="Fiben.FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="long" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="long" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="int" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
  </class>

  <class name="Fiben.HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="long" />
    <property name="REFERSTO" column="REFERSTO" type="long" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="string" length="1024" />
    <property name="HASCOUNT" column="HASCOUNT" type="double" />
  </class>

  <class name="Fiben.LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="long" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" length="1024" />
  </class>

  <class name="Fiben.PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="long" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="long" />
    <property name="HASGENDER" column="HASGENDER" type="string" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="string" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="string" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="string" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="string" length="1024" />
  </class>

  <class name="Fiben.SECURITY" table="SECURITY" schema="{{schema}}">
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
    public static IQuery Fiben201(ISession session)
    {
        const string hql = """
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
        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben201.hql | HqlQuery
```hql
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
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is Fiben, the namespace of the input; entities are public classes with public virtual properties and no attributes.",
    "Mapping is one file, Fiben.hbm.xml, with one class element per entity, entity name Fiben.CONTRACT etc. (auto-import makes the short names usable in HQL). The root element has no assembly attribute.",
    "Every id uses the assigned generator, since the input has no generation strategy and the tables have no identity columns.",
    "Column types: BIGINT as long, INT as int, FLOAT as double, NVARCHAR(1024) as string with length 1024, DATETIME2(6) as DateTime. Nullable CLR properties are mapped without not-null, so null values are read as null.",
    "Foreign-key columns are mapped as plain scalar properties, not as associations, because the query needs only scalar values and the input's entities have no navigation properties.",
    "The query is written in HQL, not as native SQL, so no SqlQuery file is produced. The correlated NOT IN subquery is kept in HQL with the same semantics, including NULL handling, since HQL passes it to SQL Server as NOT IN.",
    "The explicit INNER JOIN ... ON chain is written as an implicit join in the FROM list with the join conditions in WHERE. For inner joins this gives the same rows. The NOT IN condition, which the input places in the ON clause of the CORPORATION join, is moved to WHERE, which is equivalent for an inner join.",
    "The SQL aliases of the select list (AS oPerson_hasPersonName and the rest) are omitted, because the projection is read by position and HQL select aliases are not needed for the object[] result.",
    "The query class is named Fiben201Queries, because a class and a method cannot share the name Fiben201 in C#. The method Fiben201 has the required signature.",
    "The HQL text is kept in a file Fiben201.hql and repeated as a raw string literal in the C# method, so the method does not depend on the file being read at run time.",
    "The {{schema}} placeholder is written as the schema of every table in the mapping attributes and in the HQL text, where the HQL uses the mapped entity names and no schema."
  ]
}
```