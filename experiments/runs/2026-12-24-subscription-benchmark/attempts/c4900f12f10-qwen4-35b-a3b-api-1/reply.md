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

FILE: SECURITIESTRANSACTION.cs | CSharpEntity
```csharp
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

  <class name="SECURITIESTRANSACTION" table="{{schema}}.SECURITIESTRANSACTION">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="Int64" not-null="false" />
    <property name="HASPRICE" column="HASPRICE" type="Int64" not-null="false" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" not-null="false" />
    <property name="HASTYPE" column="HASTYPE" type="String" length="1024" not-null="false" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" not-null="false" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" not-null="false" />
  </class>

  <class name="FINANCIALSERVICEACCOUNT" table="{{schema}}.FINANCIALSERVICEACCOUNT">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" not-null="false" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" not-null="false" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" not-null="false" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" not-null="false" />
  </class>

  <class name="PERSON" table="{{schema}}.PERSON">
    <id name="PERSONID" column="PERSONID">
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

  <class name="LISTEDSECURITY" table="{{schema}}.LISTEDSECURITY">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" not-null="false" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" not-null="false" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" not-null="false" />
  </class>

</hibernate-mapping>
```

FILE: Fiben186.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Queries
{
    private const string Fiben186Hql = @"
select oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
       oFinancialServiceAccount.HASACCOUNTNUMBER as oFinancialServiceAccount_hasAccountNumber,
       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
       oPerson.HASPERSONNAME as oPerson_hasPersonName
  from Fiben.SECURITIESTRANSACTION oSecuritiesTransaction,
       Fiben.FINANCIALSERVICEACCOUNT oFinancialServiceAccount,
       Fiben.PERSON oPerson,
       Fiben.LISTEDSECURITY oListedSecurity
 where oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
   and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
   and oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
   and oSecuritiesTransaction.HASTYPE = '1'
   and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
   and oFinancialServiceAccount.HASACCOUNTNUMBER not in (
         select oInnerFinancialServiceAccount.HASACCOUNTNUMBER
           from Fiben.SECURITIESTRANSACTION oInnerSecuritiesTransaction,
                Fiben.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount,
                Fiben.PERSON oInnerPerson,
                Fiben.LISTEDSECURITY oInnerListedSecurity
          where oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            and oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
            and oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
            and oInnerSecuritiesTransaction.HASTYPE = '2'
            and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
            and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
       )
";

    public static IQuery Fiben186(ISession session) => session.CreateQuery(Fiben186Hql);
}
```

FILE: Fiben186.hql | HqlQuery
```
select oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
       oFinancialServiceAccount.HASACCOUNTNUMBER as oFinancialServiceAccount_hasAccountNumber,
       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
       oPerson.HASPERSONNAME as oPerson_hasPersonName
  from Fiben.SECURITIESTRANSACTION oSecuritiesTransaction,
       Fiben.FINANCIALSERVICEACCOUNT oFinancialServiceAccount,
       Fiben.PERSON oPerson,
       Fiben.LISTEDSECURITY oListedSecurity
 where oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
   and oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
   and oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
   and oSecuritiesTransaction.HASTYPE = '1'
   and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
   and oFinancialServiceAccount.HASACCOUNTNUMBER not in (
         select oInnerFinancialServiceAccount.HASACCOUNTNUMBER
           from Fiben.SECURITIESTRANSACTION oInnerSecuritiesTransaction,
                Fiben.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount,
                Fiben.PERSON oInnerPerson,
                Fiben.LISTEDSECURITY oInnerListedSecurity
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
  "model": "Claude Opus 4 (with Claude Code harness)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is kept for the entity classes and for the query file; the mapping document declares namespace=\"Fiben\" so that the registered entity names are Fiben.SECURITIESTRANSACTION, Fiben.FINANCIALSERVICEACCOUNT, Fiben.PERSON and Fiben.LISTEDSECURITY, and the HQL refers to those fully qualified names. No assembly attribute is written into the mapping document.",
    "The classes of the input carry only the scalar foreign-key columns, so no NHibernate associations are mapped and no navigation properties are added; the four source tables are therefore listed together in the HQL FROM clause with the join conditions moved into the WHERE clause. For inner joins with equality conditions this yields exactly the same rows as the source SQL.",
    "The literal constants of the source SQL ('1', '2' and 'International Business Machines Corporation') stay inline in the HQL, so the query method takes only the ISession, as the caller expects.",
    "The subquery is kept as a correlated NOT IN with a single projected column (the useless output column name of the source SQL is dropped) rather than rewritten as NOT EXISTS, so the three-valued NULL semantics of the source SQL are preserved.",
    "The identifiers are not used by any write path, so each id is mapped with the assigned generator; no schema is generated, altered or validated by the translated code.",
    "Column types are declared explicitly (Int64, Int32, String with length 1024, DateTime, Double) to match the given table definitions; the NVARCHAR columns' BIN2 collation is a database property and needs no mapping, since a column-to-literal comparison uses the column collation in both the source and the translated query.",
    "The query is returned as an HQL projection whose five selected columns come back, in order, as an object array of the row."
  ]
}
```