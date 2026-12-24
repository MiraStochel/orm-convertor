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
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" not-null="false" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" not-null="false" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" not-null="false" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" not-null="false" />
  </class>

  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" not-null="false" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" not-null="false" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" not-null="false" />
  </class>

  <class name="PERSON" table="PERSON" schema="{{schema}}">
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

  <class name="SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="Int64" not-null="false" />
    <property name="HASPRICE" column="HASPRICE" type="Int64" not-null="false" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" not-null="false" />
    <property name="HASTYPE" column="HASTYPE" type="String" length="1024" not-null="false" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" not-null="false" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" not-null="false" />
  </class>

</hibernate-mapping>
```

FILE: Fiben182.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben182Query
{
    public static IQuery Fiben182(ISession session)
    {
        const string hql = @"select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate
from SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT oFinancialServiceAccount, PERSON oPerson
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
  and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.HASTYPE = '1'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
  and oListedSecurity.HASTICKERSYMBOL in (
    select oInnerListedSecurity.HASTICKERSYMBOL
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount, PERSON oInnerPerson
    where oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      and oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
      and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
      and oInnerSecuritiesTransaction.HASTYPE = '2'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
      and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
  )";

        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben182.hql | HqlQuery
```hql
select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate
from SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT oFinancialServiceAccount, PERSON oPerson
where oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  and oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
  and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
  and oSecuritiesTransaction.HASTYPE = '1'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
  and oListedSecurity.HASTICKERSYMBOL in (
    select oInnerListedSecurity.HASTICKERSYMBOL
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount, PERSON oInnerPerson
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, to fill in the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 and has not been tested.",
    "The foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISFACILITATEDBY, REFERSTO) stay plain nullable long properties as in the input; no many-to-one associations are mapped.",
    "The INNER JOINs of the source are written as HQL theta joins (comma-separated from clause with the join conditions in the where clause), in the outer query and in the subquery. For inner joins this returns the same rows with the same multiplicity.",
    "The string and date-time literals of the source are kept as HQL string literals, so they reach SQL Server unchanged and are converted to datetime2 by the server exactly as in the source SQL.",
    "The select aliases of the source are kept in the HQL select clause; the alias of the subquery's single select column was dropped as it has no effect.",
    "The static class holding the query method is named Fiben182Query, because a C# class cannot contain a method of its own name; the method itself is named Fiben182.",
    "The schema is written unquoted as schema=\"{{schema}}\" on each class element, the same way the source SQL writes it; it is assumed that the real schema name is a regular identifier that needs no quoting.",
    "All ids are mapped with generator 'assigned', since the translation only reads and the tables define no identity.",
    "DATETIME2(6) columns are mapped with the NHibernate type DateTime, which under the MsSql2012Dialect in NHibernate 5 uses DbType.DateTime2 and keeps fractional seconds.",
    "Each entity file carries 'using System;' in case implicit usings are not available for entity files.",
    "All four entities are mapped in a single mapping document, Fiben.hbm.xml, with namespace=\"Fiben\" and no assembly attribute."
  ]
}
```