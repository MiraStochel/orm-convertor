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

FILE: SECURITIESTRANSACTION.cs | CSharpEntity
```csharp
using System;

namespace Fiben;

public class SECURITIESTRANSACTION
{
    public virtual long SECURITIESTRANSACTIONID { get; set; }

    public virtual long? ISFACILITATEDBY { get; set; }

    public virtual long? HASPRICE { get; set; }

    public virtual long? REFERSTO { get; set; }

    public virtual string? HASTYPE { get; set; }

    public virtual DateTime? HASSETTLEMENTDATE { get; set; }

    public virtual double? HASCOUNT { get; set; }
}
```

FILE: Fiben.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">

  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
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

  <class name="SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="Int64" />
    <property name="HASPRICE" column="HASPRICE" type="Int64" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" />
    <property name="HASTYPE" column="HASTYPE" type="String" length="1024" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" />
  </class>

</hibernate-mapping>
```

FILE: Fiben182.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben182Query
{
    private const string Hql = @"
select oPerson.HASPERSONNAME as oPerson_hasPersonName,
       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
       oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
       oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate
from SECURITIESTRANSACTION oSecuritiesTransaction,
     LISTEDSECURITY oListedSecurity,
     FINANCIALSERVICEACCOUNT oFinancialServiceAccount,
     PERSON oPerson
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
  and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.HASTYPE = '1'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
  and oListedSecurity.HASTICKERSYMBOL in (
    select oInnerListedSecurity.HASTICKERSYMBOL
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction,
         LISTEDSECURITY oInnerListedSecurity,
         FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount,
         PERSON oInnerPerson
    where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
      and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
      and oInnerSecuritiesTransaction.HASTYPE = '2'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
      and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
  )";

    public static IQuery Fiben182(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben182.hql | HqlQuery
```sql
select oPerson.HASPERSONNAME as oPerson_hasPersonName,
       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
       oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
       oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate
from SECURITIESTRANSACTION oSecuritiesTransaction,
     LISTEDSECURITY oListedSecurity,
     FINANCIALSERVICEACCOUNT oFinancialServiceAccount,
     PERSON oPerson
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
  and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.HASTYPE = '1'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
  and oListedSecurity.HASTICKERSYMBOL in (
    select oInnerListedSecurity.HASTICKERSYMBOL
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction,
         LISTEDSECURITY oInnerListedSecurity,
         FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount,
         PERSON oInnerPerson
    where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
      and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
      and oInnerSecuritiesTransaction.HASTYPE = '2'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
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
    "The interface supplied a system prompt with agent instructions, including a note on writing speed and time estimates; not used for the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system, model name, current date); not used for the translation, except that the model name is given in this report.",
    "The interface supplied the user's email address as account context; ignored and not repeated here."
  ],
  "assumptions": [
    "The foreign key columns stay scalar nullable long properties, as in the input classes; no many-to-one associations are mapped, so that the property names and types are kept.",
    "The inner joins of the source are written in HQL as a comma-separated from clause with the join conditions in the where clause, which is equivalent for inner joins and returns the same rows, duplicates included.",
    "The string and date literals of the source stay literals in the HQL, so SQL Server converts them as it does in the source query; the source query has no parameters, so the method takes only the session.",
    "The column alias inside the IN subquery is omitted because it has no effect on the result.",
    "The primary keys are mapped with the generator 'assigned', because the key columns are not identity columns and no sequence is given.",
    "The class holding the query method is named Fiben182Query, because a C# class cannot contain a method with its own name; the method keeps the name Fiben182.",
    "The fence of the HQL file is labelled sql only for highlighting; its content is HQL.",
    "The code was not compiled or run."
  ]
}
```