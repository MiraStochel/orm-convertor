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

FILE: Fiben186.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben186Query
{
    private const string Hql = """
        select oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
               oFinancialServiceAccount.HASACCOUNTNUMBER as oFinancialServiceAccount_hasAccountNumber,
               oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
               oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
               oPerson.HASPERSONNAME as oPerson_hasPersonName
        from SECURITIESTRANSACTION oSecuritiesTransaction,
             FINANCIALSERVICEACCOUNT oFinancialServiceAccount,
             PERSON oPerson,
             LISTEDSECURITY oListedSecurity
        where oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
          and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
          and oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
          and oSecuritiesTransaction.HASTYPE = '1'
          and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
          and oFinancialServiceAccount.HASACCOUNTNUMBER not in (
            select oFinancialServiceAccount.HASACCOUNTNUMBER
            from SECURITIESTRANSACTION oInnerSecuritiesTransaction,
                 FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount,
                 PERSON oInnerPerson,
                 LISTEDSECURITY oInnerListedSecurity
            where oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
              and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
              and oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
              and oInnerSecuritiesTransaction.HASTYPE = '2'
              and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
              and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
          )
        """;

    public static IQuery Fiben186(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben186.hql | HqlQuery
```sql
select oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
       oFinancialServiceAccount.HASACCOUNTNUMBER as oFinancialServiceAccount_hasAccountNumber,
       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
       oPerson.HASPERSONNAME as oPerson_hasPersonName
from SECURITIESTRANSACTION oSecuritiesTransaction,
     FINANCIALSERVICEACCOUNT oFinancialServiceAccount,
     PERSON oPerson,
     LISTEDSECURITY oListedSecurity
where oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
  and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.HASTYPE = '1'
  and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  and oFinancialServiceAccount.HASACCOUNTNUMBER not in (
    select oFinancialServiceAccount.HASACCOUNTNUMBER
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction,
         FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount,
         PERSON oInnerPerson,
         LISTEDSECURITY oInnerListedSecurity
    where oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
      and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
      and oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerSecuritiesTransaction.HASTYPE = '2'
      and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
      and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
  )
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt with general agent instructions and environment details (working directory, operating system, shell, current date, model name); apart from the model name given in this report, none of it was used for the translation.",
    "The interface supplied the user's e-mail address as account context; it was ignored."
  ],
  "assumptions": [
    "The subquery of Fiben186 selects HASACCOUNTNUMBER of the outer alias oFinancialServiceAccount, not of oInnerFinancialServiceAccount. This looks like a slip in the source, but it is kept as it is so that the same rows are returned.",
    "The inner joins are written in HQL as a comma-separated from list with the join conditions in the where clause, in the outer query and in the subquery; for inner joins this is equivalent to the ON conditions of the source.",
    "The foreign key columns stay plain nullable long properties, as in the input classes; no many-to-one associations were added.",
    "The primary keys are mapped with the generator 'assigned', because the key columns are not identity columns.",
    "The column alias inside the subquery was dropped, because it has no effect on the result.",
    "The static class is named Fiben186Query, because a C# class cannot contain a method with its own name; the method keeps the name Fiben186.",
    "The mapping document sets the namespace attribute 'Fiben' and no assembly attribute; the caller's build supplies the assembly name.",
    "The code was neither compiled nor run."
  ]
}
```