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

  <class name="Fiben.CONTRACT" table="{{schema}}.CONTRACT">
    <id name="CONTRACTID" column="CONTRACTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASCONTRACTPARTY" column="HASCONTRACTPARTY" type="Int64" not-null="false" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" not-null="false" />
    <property name="HASEFFECTIVEDATE" column="HASEFFECTIVEDATE" type="DateTime" not-null="false" />
    <property name="HASPOSITION" column="HASPOSITION" type="String" length="1024" not-null="false" />
    <property name="HASEXPIRATIONDATE" column="HASEXPIRATIONDATE" type="DateTime" not-null="false" />
    <property name="HASTITLE" column="HASTITLE" type="String" length="1024" not-null="false" />
  </class>

  <class name="Fiben.CONTRACTPARTY" table="{{schema}}.CONTRACTPARTY">
    <id name="CONTRACTPARTYID" column="CONTRACTPARTYID" type="Int64">
      <generator class="assigned" />
    </id>
  </class>

  <class name="Fiben.CORPORATION" table="{{schema}}.CORPORATION">
    <id name="CORPORATIONID" column="CORPORATIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="Int64" not-null="false" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="Int64" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" not-null="false" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" not-null="false" />
  </class>

  <class name="Fiben.FINANCIALSERVICEACCOUNT" table="{{schema}}.FINANCIALSERVICEACCOUNT">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" not-null="false" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" not-null="false" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" not-null="false" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" not-null="false" />
  </class>

  <class name="Fiben.HOLDING" table="{{schema}}.HOLDING">
    <id name="HOLDINGID" column="HOLDINGID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="Int64" not-null="false" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" not-null="false" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="String" length="1024" not-null="false" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" not-null="false" />
  </class>

  <class name="Fiben.LISTEDSECURITY" table="{{schema}}.LISTEDSECURITY">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" not-null="false" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" not-null="false" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" not-null="false" />
  </class>

  <class name="Fiben.PERSON" table="{{schema}}.PERSON">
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

  <class name="Fiben.SECURITY" table="{{schema}}.SECURITY">
    <id name="SECURITYID" column="SECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISTRADEDON" column="ISTRADEDON" type="Int64" not-null="false" />
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="Int64" not-null="false" />
  </class>

</hibernate-mapping>
```

FILE: Fiben201Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben201Query
{
    public static IQuery Fiben201(ISession session)
    {
        const string sql = @"SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oHolding.HASCOUNT AS oHolding_hasCount, oHolding.HASDESCRIPTION AS oHolding_hasDescription
FROM {{schema}}.HOLDING oHolding
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.SECURITY Security1 ON oListedSecurity.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN {{schema}}.CORPORATION oCorporation ON Security1.ISPROVIDEDBY=oCorporation.CORPORATIONID
  AND oCorporation.HASLEGALNAME NOT IN (
    SELECT oInnerCorporation.HASLEGALNAME AS oInnerCorporation_HASLEGALNAME
    FROM {{schema}}.CONTRACT oInnerContract
    INNER JOIN {{schema}}.CONTRACTPARTY oInnerContractParty ON oInnerContract.HASCONTRACTPARTY=oInnerContractParty.CONTRACTPARTYID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON oInnerContract.ISMANAGEDBY=oInnerCorporation.CORPORATIONID
    INNER JOIN {{schema}}.PERSON innerPerson1 ON oInnerContractParty.CONTRACTPARTYID=innerPerson1.PERSONID
    WHERE innerPerson1.HASPERSONNAME = oPerson.HASPERSONNAME
)";

        return session.CreateSQLQuery(sql)
            .AddScalar("oPerson_hasPersonName", NHibernateUtil.String)
            .AddScalar("oListedSecurity_hasTickerSymbol", NHibernateUtil.String)
            .AddScalar("oListedSecurity_hasLegalName", NHibernateUtil.String)
            .AddScalar("oHolding_hasCount", NHibernateUtil.Double)
            .AddScalar("oHolding_hasDescription", NHibernateUtil.String);
    }
}
```

FILE: Fiben201.sql | SqlQuery
```sql
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oHolding.HASCOUNT AS oHolding_hasCount, oHolding.HASDESCRIPTION AS oHolding_hasDescription
FROM {{schema}}.HOLDING oHolding
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.SECURITY Security1 ON oListedSecurity.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN {{schema}}.CORPORATION oCorporation ON Security1.ISPROVIDEDBY=oCorporation.CORPORATIONID
  AND oCorporation.HASLEGALNAME NOT IN (
    SELECT oInnerCorporation.HASLEGALNAME AS oInnerCorporation_HASLEGALNAME
    FROM {{schema}}.CONTRACT oInnerContract
    INNER JOIN {{schema}}.CONTRACTPARTY oInnerContractParty ON oInnerContract.HASCONTRACTPARTY=oInnerContractParty.CONTRACTPARTYID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON oInnerContract.ISMANAGEDBY=oInnerCorporation.CORPORATIONID
    INNER JOIN {{schema}}.PERSON innerPerson1 ON oInnerContractParty.CONTRACTPARTYID=innerPerson1.PERSONID
    WHERE innerPerson1.HASPERSONNAME = oPerson.HASPERSONNAME
)
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The exact model version was not supplied by the interface, so only the model family name is reported.",
    "The query is implemented with NHibernate native SQL so that SQL Server NOT IN null semantics, joins, duplicate rows, and collation behavior remain identical to the source T-SQL.",
    "The source entity classes expose scalar foreign-key columns rather than associations, so the mapping documents map those columns directly and define no many-to-one associations.",
    "Primary-key generators are mapped as assigned because the existing tables use non-identity BIGINT keys and schema generation is not used.",
    "The SQL projection is registered with AddScalar in the required field order and with String/Double NHibernate types matching the source columns.",
    "The {{schema}} placeholder is retained literally in every table reference as required."
  ]
}
```