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
  <class name="Fiben.FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="long" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="long" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="int" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" />
  </class>

  <class name="Fiben.LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="long" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" length="1024" />
  </class>

  <class name="Fiben.PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="long" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="long" />
    <property name="HASGENDER" column="HASGENDER" type="string" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="string" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="string" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="string" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="string" length="1024" />
  </class>

  <class name="Fiben.SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="long" />
    <property name="HASPRICE" column="HASPRICE" type="long" />
    <property name="REFERSTO" column="REFERSTO" type="long" />
    <property name="HASTYPE" column="HASTYPE" type="string" length="1024" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" />
    <property name="HASCOUNT" column="HASCOUNT" type="double" />
  </class>
</hibernate-mapping>
```

FILE: Fiben182.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben182Query
{
    private const string Sql = @"SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate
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
)";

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
  "model": "Claude (Anthropic); exact version not certain from my side",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben182 is translated as native SQL (session.CreateSQLQuery) and not as HQL or LINQ, because it mixes explicit joins on plain foreign-key columns with an IN subquery that is correlated to the outer alias oPerson; keeping the SQL text unchanged preserves the source semantics exactly, including the Latin1_General_100_BIN2 column collation.",
    "The SQL text is repeated verbatim in the C# query file (as a constant) and in Fiben182.sql; both keep the {{schema}} placeholder, and the two copies must stay identical.",
    "The query class is named Fiben182Query so that it does not share a name with the method Fiben182; the method is public static IQuery Fiben182(ISession session).",
    "AddScalar is used for the five columns in the source order, with NHibernateUtil.String for the nvarchar columns and NHibernateUtil.DateTime for the datetime2(6) column, so each row comes back as object[] in that order.",
    "Entity properties keep the names and the nullability of the input; the foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISFACILITATEDBY, REFERSTO) are mapped as plain scalar properties, not as many-to-one associations, so the entity property types stay as in the input.",
    "All four tables are mapped in one document Fiben.hbm.xml with fully qualified class names (Fiben.<CLASS>) and no assembly attribute; every class carries schema=\"{{schema}}\".",
    "The primary keys are mapped with the assigned generator, because the DDL declares no IDENTITY column.",
    "Type mapping: BIGINT to long, INT to int, DATETIME2(6) to DateTime, FLOAT to double, NVARCHAR(1024) to string with length 1024. The string type uses nvarchar parameters; the read path is unaffected.",
    "The entity files carry an explicit using System; for DateTime, which is redundant with the implicit usings but harmless.",
    "The date literals and the HASTYPE literals are kept exactly as written in the source, so their implicit conversion and collation behaviour under the stated session defaults (DATEFORMAT mdy, us_english) is the same as in the source query.",
    "No flush, transaction, parameter or session configuration is added; the query takes no arguments beyond the session, as the caller requires."
  ]
}
```