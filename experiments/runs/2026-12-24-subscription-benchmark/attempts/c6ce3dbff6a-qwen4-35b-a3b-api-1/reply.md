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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   auto-import="true"
                   default-lazy="true">

  <class name="Fiben.FINANCIALSERVICEACCOUNT"
         table="FINANCIALSERVICEACCOUNT"
         schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" type="Int64">
      <column name="FINANCIALSERVICEACCOUNTID" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" type="Int64">
      <column name="ISOWNEDBY" />
    </property>
    <property name="ISMANAGEDBY" type="Int64">
      <column name="ISMANAGEDBY" />
    </property>
    <property name="HASACCOUNTNUMBER" type="Int32">
      <column name="HASACCOUNTNUMBER" />
    </property>
    <property name="HASSTARTDATE" type="DateTime">
      <column name="HASSTARTDATE" />
    </property>
  </class>

  <class name="Fiben.LISTEDSECURITY"
         table="LISTEDSECURITY"
         schema="{{schema}}">
    <id name="LISTEDSECURITYID" type="Int64">
      <column name="LISTEDSECURITYID" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" type="Int64">
      <column name="HASLASTTRADEDVALUE" />
    </property>
    <property name="HASLISTINGDATE" type="DateTime">
      <column name="HASLISTINGDATE" />
    </property>
    <property name="HASTICKERSYMBOL" type="String" length="1024">
      <column name="HASTICKERSYMBOL" />
    </property>
    <property name="HASLEGALNAME" type="String" length="1024">
      <column name="HASLEGALNAME" />
    </property>
  </class>

  <class name="Fiben.PERSON"
         table="PERSON"
         schema="{{schema}}">
    <id name="PERSONID" type="Int64">
      <column name="PERSONID" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" type="Int64">
      <column name="HASPLACEOFBIRTH" />
    </property>
    <property name="HASCITIZENSHIP" type="Int64">
      <column name="HASCITIZENSHIP" />
    </property>
    <property name="HASGENDER" type="String" length="1024">
      <column name="HASGENDER" />
    </property>
    <property name="HASDATEOFBIRTH" type="DateTime">
      <column name="HASDATEOFBIRTH" />
    </property>
    <property name="HASPERSONNAME" type="String" length="1024">
      <column name="HASPERSONNAME" />
    </property>
    <property name="HASLASTNAME" type="String" length="1024">
      <column name="HASLASTNAME" />
    </property>
    <property name="HASFIRSTNAME" type="String" length="1024">
      <column name="HASFIRSTNAME" />
    </property>
    <property name="HASMIDDLENAMEORINITIAL" type="String" length="1024">
      <column name="HASMIDDLENAMEORINITIAL" />
    </property>
  </class>

  <class name="Fiben.SECURITIESTRANSACTION"
         table="SECURITIESTRANSACTION"
         schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" type="Int64">
      <column name="SECURITIESTRANSACTIONID" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" type="Int64">
      <column name="ISFACILITATEDBY" />
    </property>
    <property name="HASPRICE" type="Int64">
      <column name="HASPRICE" />
    </property>
    <property name="REFERSTO" type="Int64">
      <column name="REFERSTO" />
    </property>
    <property name="HASTYPE" type="String" length="1024">
      <column name="HASTYPE" />
    </property>
    <property name="HASSETTLEMENTDATE" type="DateTime">
      <column name="HASSETTLEMENTDATE" />
    </property>
    <property name="HASCOUNT" type="Double">
      <column name="HASCOUNT" />
    </property>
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
  "model": "Anthropic Claude (Sonnet 4.5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISFACILITATEDBY, REFERSTO) are mapped as scalar Int64 properties because the input entity classes declare them as long?; no NHibernate associations are mapped, so the query cannot use association joins.",
    "Because no associations exist, HQL cannot express the INNER JOINs between the four tables, and the source query uses inline T-SQL literals for the date bounds; the query is therefore translated as a native SQL query (session.CreateSQLQuery) whose text is the source SQL verbatim, so that collation-sensitive string comparisons (Latin1_General_100_BIN2) and the DATETIME2 literal bounds behave exactly as in the source.",
    "The native SQL query registers each projected column with AddScalar in the same order as the source SELECT list, so each row comes back as an object[] whose elements are, in order, oPerson_hasPersonName, oListedSecurity_hasTickerSymbol, oListedSecurity_hasLegalName, oSecuritiesTransaction_hasType, oSecuritiesTransaction_hasSettlementDate.",
    "The static class holding the query method is named Fiben182Query rather than Fiben182, because C# forbids a member whose name equals its enclosing type (CS0542); the method keeps the source query name Fiben182 and its file keeps the source file base name Fiben182.cs.",
    "Id columns are mapped with generator class 'assigned' since the DDL declares no IDENTITY column.",
    "String properties are mapped with length 1024 to match the NVARCHAR(1024) columns; the column collations stay as they are in the database and are not expressed in the mapping.",
    "HASCOUNT (FLOAT) is mapped as type Double, matching the double? property.",
    "All four entity classes are mapped in a single Fiben.hbm.xml document; each <class> carries schema=\"{{schema}}\" and the class names are fully qualified as Fiben.<ClassName>, with no assembly attribute on the root element."
  ]
}
```