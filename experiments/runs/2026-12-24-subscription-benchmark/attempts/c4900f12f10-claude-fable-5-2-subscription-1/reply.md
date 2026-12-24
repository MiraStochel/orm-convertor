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
    private const string Hql =
        "select oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType, " +
        "oFinancialServiceAccount.HASACCOUNTNUMBER as oFinancialServiceAccount_hasAccountNumber, " +
        "oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, " +
        "oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, " +
        "oPerson.HASPERSONNAME as oPerson_hasPersonName " +
        "from SECURITIESTRANSACTION oSecuritiesTransaction, " +
        "FINANCIALSERVICEACCOUNT oFinancialServiceAccount, " +
        "PERSON oPerson, " +
        "LISTEDSECURITY oListedSecurity " +
        "where oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID " +
        "and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID " +
        "and oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID " +
        "and oSecuritiesTransaction.HASTYPE = '1' " +
        "and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation' " +
        "and oFinancialServiceAccount.HASACCOUNTNUMBER not in (" +
        "select oFinancialServiceAccount.HASACCOUNTNUMBER " +
        "from SECURITIESTRANSACTION oInnerSecuritiesTransaction, " +
        "FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount, " +
        "PERSON oInnerPerson, " +
        "LISTEDSECURITY oInnerListedSecurity " +
        "where oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID " +
        "and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID " +
        "and oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID " +
        "and oInnerSecuritiesTransaction.HASTYPE = '2' " +
        "and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME " +
        "and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL)";

    public static IQuery Fiben186(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben186.hql | HqlQuery
```hql
select oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType, oFinancialServiceAccount.HASACCOUNTNUMBER as oFinancialServiceAccount_hasAccountNumber, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oPerson.HASPERSONNAME as oPerson_hasPersonName
from SECURITIESTRANSACTION oSecuritiesTransaction, FINANCIALSERVICEACCOUNT oFinancialServiceAccount, PERSON oPerson, LISTEDSECURITY oListedSecurity
where oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
and oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
and oSecuritiesTransaction.HASTYPE = '1'
and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
and oFinancialServiceAccount.HASACCOUNTNUMBER not in (
select oFinancialServiceAccount.HASACCOUNTNUMBER
from SECURITIESTRANSACTION oInnerSecuritiesTransaction, FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount, PERSON oInnerPerson, LISTEDSECURITY oInnerListedSecurity
where oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
and oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
and oInnerSecuritiesTransaction.HASTYPE = '2'
and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context note with the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The entity classes keep the scalar foreign-key properties of the input (ISFACILITATEDBY, REFERSTO, ISMANAGEDBY, ISOWNEDBY) instead of many-to-one associations, so that class and property names stay as in the input.",
    "Because no associations are mapped, the INNER JOINs of the source are written in HQL as a comma-separated from list with the join conditions in the where clause; for inner joins this returns the same rows.",
    "The subquery of the NOT IN selects the account number of the OUTER alias oFinancialServiceAccount, exactly as the source SQL does (the inner alias there is oInnerFinancialServiceAccount); the HQL keeps this, so the null and empty-set behaviour of NOT IN is the same as in the source.",
    "The string literals '1', '2' and 'International Business Machines Corporation' are kept inline as HQL literals, so they reach SQL Server as the same varchar literals as in the source; the query has no parameters.",
    "The static class holding the query method is named Fiben186Query, because a C# member cannot carry the name of its enclosing type; the method itself is named Fiben186.",
    "The schema is written unquoted as schema=\"{{schema}}\" on every class element, in the same unquoted form the source SQL uses.",
    "All ids are mapped with generator 'assigned', because the tables have no identity columns and the translation only reads.",
    "DATETIME2(6) columns are mapped with the NHibernate type DateTime (DbType.DateTime2 under the MsSql2008+ dialects), NVARCHAR(1024) columns as String with length 1024, FLOAT as Double.",
    "The mapping root carries the attribute namespace=\"Fiben\" and no assembly attribute; the caller's build supplies the assembly name.",
    "The HQL select clause keeps the column aliases of the source; the caller reads each row as an object array by position.",
    "No tool, search or code execution was used; the translation was not compiled or run."
  ]
}
```