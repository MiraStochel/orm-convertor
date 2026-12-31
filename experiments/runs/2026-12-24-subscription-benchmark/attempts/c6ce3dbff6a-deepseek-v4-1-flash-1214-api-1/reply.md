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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.FINANCIALSERVICEACCOUNT" table="{{schema}}.FINANCIALSERVICEACCOUNT">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
  </class>

  <class name="Fiben.LISTEDSECURITY" table="{{schema}}.LISTEDSECURITY">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="Fiben.PERSON" table="{{schema}}.PERSON">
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

  <class name="Fiben.SECURITIESTRANSACTION" table="{{schema}}.SECURITIESTRANSACTION">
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
    private const string Sql = """
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oSecuritiesTransaction.ISFACILITATEDBY=oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISMANAGEDBY=oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
  AND oListedSecurity.HASTICKERSYMBOL IN (
    SELECT oInnerListedSecurity.HASTICKERSYMBOL AS oInnerListedSecurity_hasTickerSymbol
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount ON oInnerSecuritiesTransaction.ISFACILITATEDBY=oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerFinancialServiceAccount.ISMANAGEDBY=oInnerPerson.PERSONID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '2'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
""";

    public static IQuery Fiben182(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("oPerson_hasPersonName", NHibernateUtil.String)
            .AddScalar("oListedSecurity_hasTickerSymbol", NHibernateUtil.String)
            .AddScalar("oListedSecurity_hasLegalName", NHibernateUtil.String)
            .AddScalar("oSecuritiesTransaction_hasType", NHibernateUtil.String)
            .AddScalar("oSecuritiesTransaction_hasSettlementDate", NHibernateUtil.DateTime);
    }
}
```

FILE: Fiben182.sql | SqlQuery
```sql
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oSecuritiesTransaction.ISFACILITATEDBY=oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISMANAGEDBY=oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
  AND oListedSecurity.HASTICKERSYMBOL IN (
    SELECT oInnerListedSecurity.HASTICKERSYMBOL AS oInnerListedSecurity_hasTickerSymbol
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount ON oInnerSecuritiesTransaction.ISFACILITATEDBY=oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerFinancialServiceAccount.ISMANAGEDBY=oInnerPerson.PERSONID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '2'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is preserved.",
    "The static query-holder class is named Fiben182Query because the input specifies only the query name Fiben182.",
    "The query is translated as native T-SQL to preserve the source query's exact SQL Server comparison and collation semantics; its SQL is embedded in the C# method and duplicated in Fiben182.sql.",
    "Native SQL scalar projections are registered with NHibernateUtil.String and NHibernateUtil.DateTime so each result row is an ordered scalar array matching the five requested fields.",
    "Foreign-key columns are mapped as scalar properties rather than NHibernate associations because the entity classes expose those columns directly and the query does not require entity navigation.",
    "Primary keys use NHibernate's assigned generator because no key generation behavior is required or specified.",
    "The original date-string literals are retained unchanged in the SQL so their conversion to DATETIME2 remains identical to the source query."
  ]
}
```