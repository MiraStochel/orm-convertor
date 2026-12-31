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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   auto-import="true"
                   default-cascade="none"
                   default-lazy="true">

  <class name="Fiben.CONTRACT" table="CONTRACT" schema="{{schema}}">
    <id name="CONTRACTID" column="CONTRACTID" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>
    <property name="HASCONTRACTPARTY" column="HASCONTRACTPARTY" type="Int64"/>
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64"/>
    <property name="HASEFFECTIVEDATE" column="HASEFFECTIVEDATE" type="DateTime"/>
    <property name="HASPOSITION" column="HASPOSITION" type="String" length="1024"/>
    <property name="HASEXPIRATIONDATE" column="HASEXPIRATIONDATE" type="DateTime"/>
    <property name="HASTITLE" column="HASTITLE" type="String" length="1024"/>
  </class>

  <class name="Fiben.CONTRACTPARTY" table="CONTRACTPARTY" schema="{{schema}}">
    <id name="CONTRACTPARTYID" column="CONTRACTPARTYID" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>
  </class>

  <class name="Fiben.CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="Int64"/>
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="Int64"/>
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024"/>
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024"/>
  </class>

  <class name="Fiben.FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64"/>
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64"/>
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32"/>
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime"/>
  </class>

  <class name="Fiben.HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="Int64"/>
    <property name="REFERSTO" column="REFERSTO" type="Int64"/>
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="String" length="1024"/>
    <property name="HASCOUNT" column="HASCOUNT" type="Double"/>
  </class>

  <class name="Fiben.LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64"/>
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime"/>
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024"/>
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024"/>
  </class>

  <class name="Fiben.PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="Int64"/>
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="Int64"/>
    <property name="HASGENDER" column="HASGENDER" type="String" length="1024"/>
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime"/>
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="String" length="1024"/>
    <property name="HASLASTNAME" column="HASLASTNAME" type="String" length="1024"/>
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="String" length="1024"/>
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="String" length="1024"/>
  </class>

  <class name="Fiben.SECURITY" table="SECURITY" schema="{{schema}}">
    <id name="SECURITYID" column="SECURITYID" type="Int64" unsaved-value="0">
      <generator class="assigned"/>
    </id>
    <property name="ISTRADEDON" column="ISTRADEDON" type="Int64"/>
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="Int64"/>
  </class>

</hibernate-mapping>
```

FILE: Fiben201Query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben201Query
{
    private const string Sql = @"SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oHolding.HASCOUNT AS oHolding_hasCount, oHolding.HASDESCRIPTION AS oHolding_hasDescription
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

    public static IQuery Fiben201(ISession session)
    {
        return session.CreateSQLQuery(Sql);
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
  "model": "Claude Opus 5 (claude-opus-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query was written as native SQL (session.CreateSQLQuery) instead of HQL or LINQ. The Dapper source joins six tables through plain BIGINT foreign-key columns; the mapping deliberately keeps those columns as plain scalars exactly as in the input, so no NHibernate associations exist to join through. HQL cannot join unassociated entity classes, and rewriting the joins as many-to-one associations would change property types and would collide with the shared-key tables (LISTEDSECURITY.LISTEDSECURITYID and CONTRACTPARTY.CONTRACTPARTYID are both primary key and foreign key). Emitting the source T-SQL unchanged guarantees the identical join, the identical NOT IN (three-valued-logic) semantics and the identical column order and types, and every table name is written with the {{schema}} schema as required.",
    "Assumed the caller reads the projection rows positionally (an array of the five selected values, as documented for the HQL form); the SQL keeps the original column aliases (oPerson_hasPersonName, ...) so a name-keyed reading of the aliases would also match.",
    "All eight tables are mapped in a single Fiben.hbm.xml, each with an explicit table name, schema attribute {{schema}} and explicit column names, so no naming strategy or keyword quoting can alter the generated names.",
    "Identifiers use the 'assigned' generator (unsaved-value 0) because the translation performs no inserts or updates and must create no tables.",
    "Property types follow the CLR types of the input: Int64 for the BIGINT columns, Int32 for HASACCOUNTNUMBER, DateTime for the DATETIME2(6) columns, Double for the FLOAT column HASCOUNT, String (length 1024) for the NVARCHAR(1024) columns.",
    "Entity classes need no using directives because System (DateTime, value types) is among the implicit usings the caller supplies; the query file carries 'using NHibernate;' itself.",
    "The query class is named Fiben201Query with the method Fiben201(ISession session); the specification fixed the method name but not the enclosing class name.",
    "No tools, no external sources and no context beyond this message were used; no search, no file access and no code execution took place."
  ]
}
```