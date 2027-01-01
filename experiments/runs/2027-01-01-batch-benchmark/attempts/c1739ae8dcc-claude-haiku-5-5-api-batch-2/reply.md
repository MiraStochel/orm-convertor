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

public static class Fiben201Query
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
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity namespace is Fiben, the namespace of the input; the query files use namespace Fiben as well.",
    "The query class is named Fiben201Query because a C# class cannot have a member with the same name as itself; the public static method is Fiben201(ISession session).",
    "The query is written in HQL, not as LINQ or native SQL, so there is no SqlQuery file. The HQL uses theta-style joins in the where clause, which are equivalent to the source's inner joins; the NOT IN subquery is correlated to oPerson as in the source.",
    "The source's ON-clause condition on oCorporation.HASLEGALNAME NOT IN (...) is moved into the where clause; for inner joins this is equivalent.",
    "The HQL select lists the five fields without aliases; the caller reads each row as object[] in the given order, as the specification allows.",
    "Foreign-key columns (ISHELDBY, REFERSTO, HASCONTRACTPARTY and the others) are mapped as plain scalar properties, not as many-to-one associations, because the source query joins on explicit ON conditions and the entity properties in the input are scalars.",
    "All identifiers use the generator 'assigned', since the caller creates and writes no rows.",
    "DATETIME2(6) columns are mapped with type DateTime; the queries only read them and no query returns them. The SQL-side precision is not changed.",
    "BIGINT maps to long, INT to int, FLOAT to double, NVARCHAR(1024) to string; nullable columns map to nullable CLR properties and no not-null attribute is written for them.",
    "The entity classes carry 'using System;' because the input relies on implicit usings and this shape names none; the query files carry only 'using NHibernate;' since they use no other namespace.",
    "The HQL text is written twice: once as a raw string literal inside the C# method and once in Fiben201.hql, identical in content.",
    "Entity names in HQL are the short class names, resolved through the default auto-import of the mapping; the mapping has no assembly attribute, as the caller supplies it.",
    "The {{schema}} placeholder is written as the schema attribute of every class element; the HQL itself contains no schema prefix because the tables are reached through the mapping.",
    "Column and table names are not quoted, since hbm2ddl.keywords is none and none of the names is a reserved word in SQL Server 2022."
  ]
}
```