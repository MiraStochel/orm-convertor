FILE: CONTRACT.cs | CSharpEntity
```csharp
using System;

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
    <id name="CONTRACTID" column="CONTRACTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASCONTRACTPARTY" column="HASCONTRACTPARTY" type="Int64" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" />
    <property name="HASEFFECTIVEDATE" column="HASEFFECTIVEDATE" type="DateTime" />
    <property name="HASPOSITION" column="HASPOSITION" type="String" length="1024" />
    <property name="HASEXPIRATIONDATE" column="HASEXPIRATIONDATE" type="DateTime" />
    <property name="HASTITLE" column="HASTITLE" type="String" length="1024" />
  </class>

  <class name="CONTRACTPARTY" table="CONTRACTPARTY" schema="{{schema}}">
    <id name="CONTRACTPARTYID" column="CONTRACTPARTYID" type="Int64">
      <generator class="assigned" />
    </id>
  </class>

  <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="Int64" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="Int64" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
  </class>

  <class name="HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="Int64" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="String" length="1024" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" />
  </class>

  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="Int64" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="Int64" />
    <property name="HASGENDER" column="HASGENDER" type="String" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="String" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="String" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="String" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="String" length="1024" />
  </class>

  <class name="SECURITY" table="SECURITY" schema="{{schema}}">
    <id name="SECURITYID" column="SECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISTRADEDON" column="ISTRADEDON" type="Int64" />
    <property name="ISPROVIDEDBY" column="ISPROVIDEDBY" type="Int64" />
  </class>

</hibernate-mapping>
```

FILE: Fiben201.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben201Query
{
    public static IQuery Fiben201(ISession session)
    {
        const string hql = """
            select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oHolding.HASCOUNT as oHolding_hasCount, oHolding.HASDESCRIPTION as oHolding_hasDescription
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
select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oHolding.HASCOUNT as oHolding_hasCount, oHolding.HASDESCRIPTION as oHolding_hasDescription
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, handling rules for downloaded files); it was ignored.",
    "The interface supplied the name and ID of the model; it was used only to fill the \"model\" field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 only.",
    "The foreign-key columns stay scalar properties (long?) as in the input; no associations are mapped, so the property names of the input are kept unchanged.",
    "Because no associations are mapped, the INNER JOIN ... ON chain of the source is written in HQL as a theta join (comma-separated from list with the join conditions in the where clause). For inner joins this returns the same rows, including the NOT IN condition that the source places in the ON clause of the last join.",
    "The NOT IN subquery is translated one to one, so its NULL semantics (no row when the subquery yields a NULL legal name or the outer legal name is NULL) are those of the source SQL.",
    "The select clause lists the five fields in the required order with the source aliases; each row comes back as object[] with string, string, string, double? and string values.",
    "The query class is named Fiben201Query because C# does not allow a method to have the name of its enclosing type; the method itself is named Fiben201.",
    "All identifiers are mapped with generator 'assigned', since the tables have no identity columns and the translation only reads.",
    "Table and column names are written unquoted as in the source SQL; none of them is a T-SQL reserved word, and the schema is written as {{schema}} in the schema attribute of every class.",
    "DATETIME2(6) columns are mapped with the NHibernate type DateTime, FLOAT with Double, NVARCHAR(1024) with String of length 1024.",
    "The mapping document has no assembly attribute and uses namespace=\"Fiben\"; the caller's build supplies the assembly name.",
    "Entity files that use DateTime carry 'using System;' although the caller's implicit usings also provide it; the duplicate is harmless."
  ]
}
```