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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-access="property.room">
  <class name="Fiben.FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" type="Int64">
      <column name="FINANCIALSERVICEACCOUNTID" />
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

  <class name="Fiben.LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" type="Int64">
      <column name="LISTEDSECURITYID" />
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" type="Int64">
      <column name="HASLASTTRADEDVALUE" />
    </property>
    <property name="HASLISTINGDATE" type="DateTime">
      <column name="HASLISTINGDATE" />
    </property>
    <property name="HASTICKERSYMBOL" type="String">
      <column name="HASTICKERSYMBOL" length="1024" />
    </property>
    <property name="HASLEGALNAME" type="String">
      <column name="HASLEGALNAME" length="1024" />
    </property>
  </class>

  <class name="Fiben.PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" type="Int64">
      <column name="PERSONID" />
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" type="Int64">
      <column name="HASPLACEOFBIRTH" />
    </property>
    <property name="HASCITIZENSHIP" type="Int64">
      <column name="HASCITIZENSHIP" />
    </property>
    <property name="HASGENDER" type="String">
      <column name="HASGENDER" length="1024" />
    </property>
    <property name="HASDATEOFBIRTH" type="DateTime">
      <column name="HASDATEOFBIRTH" />
    </property>
    <property name="HASPERSONNAME" type="String">
      <column name="HASPERSONNAME" length="1024" />
    </property>
    <property name="HASLASTNAME" type="String">
      <column name="HASLASTNAME" length="1024" />
    </property>
    <property name="HASFIRSTNAME" type="String">
      <column name="HASFIRSTNAME" length="1024" />
    </property>
    <property name="HASMIDDLENAMEORINITIAL" type="String">
      <column name="HASMIDDLENAMEORINITIAL" length="1024" />
    </property>
  </class>

  <class name="Fiben.SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" type="Int64">
      <column name="SECURITIESTRANSACTIONID" />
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
    <property name="HASTYPE" type="String">
      <column name="HASTYPE" length="1024" />
    </property>
    <property name="HASSETTLEMENTDATE" type="DateTime">
      <column name="HASSETTLEMENTDATE" />
    </property>
    <property name="HASCOUNT" type="Double">
      <column name="HASCOUNT" precision="53" />
    </property>
  </class>
</hibernate-mapping>
```

FILE: Fiben117.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben117Query
{
    private const string Sql = @"SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName,
       oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName,
       oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType,
       oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate,
       oSecuritiesTransaction.HASCOUNT AS oSecuritiesTransaction_hasCount
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '2'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  AND oListedSecurity.HASLEGALNAME IN (
    SELECT oInnerListedSecurity.HASLEGALNAME AS oInnerListedSecurity_hasLegalName
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '2'
      AND oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  )";

    public static IQuery Fiben117(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: Fiben117.sql | SqlQuery
```sql
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName,
       oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName,
       oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType,
       oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate,
       oSecuritiesTransaction.HASCOUNT AS oSecuritiesTransaction_hasCount
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '2'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  AND oListedSecurity.HASLEGALNAME IN (
    SELECT oInnerListedSecurity.HASLEGALNAME AS oInnerListedSecurity_hasLegalName
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '2'
      AND oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  )
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains entity classes and a raw T-SQL statement (no Dapper call), so the query is translated as a native SQL query (session.CreateSQLQuery) with the statement text kept as close as possible to the input, which guarantees the same rows; each row comes back as an object[] with the six selected fields in the required order.",
    "No navigation properties / many-to-one associations are mapped, because the input entity classes have none and the native SQL query does not need them; the foreign key columns are mapped as plain scalar properties (Int64).",
    "The identifiers are not identity columns in the database, so the mapping uses the 'assigned' generator.",
    "Property types follow the input: long->Int64, int?->Int32, double?->Double, DateTime?->DateTime, string?->String with length 1024 (nvarchar(1024)); FLOAT is mapped as Double (precision 53).",
    "The date bounds are passed as string literals exactly as in the source SQL, relying on T-SQL implicit conversion of the literal to datetime2 under DATEFORMAT mdy, as the input does.",
    "The static class holding the query method is named Fiben117Query and the method Fiben117, since the input does not name the class; the query file is Fiben117.cs / Fiben117.sql.",
    "The mapping document is a single hbm.xml (Fiben.hbm.xml) covering all four entities, with schema=\"{{schema}}\" on every class and no assembly attribute."
  ]
}
```