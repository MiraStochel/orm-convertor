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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" length="1024" />
  </class>

  <class name="Fiben.SECURITIESTRANSACTION" table="SECURITIESTRANSACTION" schema="{{schema}}">
    <id name="SECURITIESTRANSACTIONID" column="SECURITIESTRANSACTIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISFACILITATEDBY" column="ISFACILITATEDBY" type="Int64" />
    <property name="HASPRICE" column="HASPRICE" type="Int64" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" />
    <property name="HASTYPE" column="HASTYPE" type="string" length="1024" />
    <property name="HASSETTLEMENTDATE" column="HASSETTLEMENTDATE" type="DateTime" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" />
  </class>
</hibernate-mapping>
```

FILE: Fiben52.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben52Queries
{
    public static IQuery Fiben52(ISession session)
    {
        const string sql = """
            SELECT SUM(oSecuritiesTransaction.HASCOUNT) AS AggResult1, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
            FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
            INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
            WHERE oSecuritiesTransaction.HASTYPE = '1'
              AND oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
              AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
              AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
            GROUP BY oListedSecurity.HASTICKERSYMBOL,oListedSecurity.HASLEGALNAME
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("AggResult1", NHibernateUtil.Double)
            .AddScalar("oListedSecurity_hasTickerSymbol", NHibernateUtil.String)
            .AddScalar("oListedSecurity_hasLegalName", NHibernateUtil.String);
    }
}
```

FILE: Fiben52.sql | SqlQuery
```sql
SELECT SUM(oSecuritiesTransaction.HASCOUNT) AS AggResult1, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
GROUP BY oListedSecurity.HASTICKERSYMBOL,oListedSecurity.HASLEGALNAME
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not determinable from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input (Fiben) is kept for the entity classes, the query class and the mapping class names.",
    "Fiben52 is a native SQL query in the input, so it is translated as session.CreateSQLQuery with the same SQL text, not as HQL or LINQ. Its SQL text is kept identical in Fiben52.cs (as a raw string literal) and in Fiben52.sql; both carry the {{schema}} placeholder.",
    "The query class is named Fiben52Queries because a member cannot carry the same name as its enclosing type; the method is named Fiben52 as the query requires.",
    "AddScalar is used with Double for AggResult1 (SUM over FLOAT) and String for the two NVARCHAR columns, so the three fields arrive as an object array in the order of the select list with typed values.",
    "Both entity classes are mapped in one mapping document, Fiben.hbm.xml, with no assembly attribute on the root; the class names are fully qualified (Fiben.LISTEDSECURITY, Fiben.SECURITIESTRANSACTION).",
    "The primary keys are mapped with the assigned generator, because the tables have no identity column and the input supplies the ids.",
    "REFERSTO is kept as a scalar Int64 property, as in the input class, and no many-to-one association is mapped; the native query joins the tables itself.",
    "Nullable CLR properties are mapped without not-null, so NULL columns load as null; non-null id properties map to the NOT NULL primary key columns.",
    "Types are written by NHibernate type names: Int64 for BIGINT, DateTime for DATETIME2(6), string with length 1024 for NVARCHAR(1024), Double for FLOAT.",
    "The DATETIME2 columns are mapped to the DateTime type; no DateTime2-specific type is used, since the native query compares them with literals and does not rely on the entity mapping for these values."
  ]
}
```