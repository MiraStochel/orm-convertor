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

FILE: HOLDING.cs | CSharpEntity
```csharp
namespace Fiben;

public class HOLDING
{
    public virtual long HOLDINGID { get; set; }

    public virtual long? ISHELDBY { get; set; }

    public virtual long? REFERSTO { get; set; }

    public virtual string? HASDESCRIPTION { get; set; }

    public virtual double? HASCOUNT { get; set; }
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

  <class name="Fiben.HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="long" />
    <property name="REFERSTO" column="REFERSTO" type="long" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="string" length="1024" />
    <property name="HASCOUNT" column="HASCOUNT" type="double" />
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
</hibernate-mapping>
```

FILE: Fiben160.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben160Query
{
    public static IQuery Fiben160(ISession session)
    {
        const string sql = """
            SELECT COUNT(oOuterPerson.HASPERSONNAME) AS AggResult1
            FROM {{schema}}.PERSON oOuterPerson
            WHERE oOuterPerson.HASPERSONNAME IN(
                SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
                FROM {{schema}}.HOLDING oHolding
                INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
                INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
                GROUP BY oPerson.HASPERSONNAME,oListedSecurity.HASTICKERSYMBOL,oListedSecurity.HASLEGALNAME
                HAVING SUM(oHolding.HASCOUNT) > 1000.0)
            """;
        return session.CreateSQLQuery(sql).AddScalar("AggResult1", NHibernateUtil.Int32);
    }
}
```

FILE: Fiben160.sql | SqlQuery
```sql
SELECT COUNT(oOuterPerson.HASPERSONNAME) AS AggResult1
FROM {{schema}}.PERSON oOuterPerson
WHERE oOuterPerson.HASPERSONNAME IN(
    SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
    FROM {{schema}}.HOLDING oHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
    GROUP BY oPerson.HASPERSONNAME,oListedSecurity.HASTICKERSYMBOL,oListedSecurity.HASLEGALNAME
    HAVING SUM(oHolding.HASCOUNT) > 1000.0)
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input query Fiben160.sql is native SQL with an IN subquery, ad hoc joins, GROUP BY and HAVING, so it is translated as native SQL (session.CreateSQLQuery) rather than HQL or LINQ, and it keeps the SQL text as written.",
    "The query returns a single row with a single column; the column is read with AddScalar(\"AggResult1\", NHibernateUtil.Int32) because SQL Server COUNT returns int. With one scalar column NHibernate returns the bare value per row, not an array as the task text describes for multi-field projections; the caller must read it as a scalar.",
    "The SQL text is embedded in the C# method as a raw string literal, and the same text is also provided as Fiben160.sql, as the form requires.",
    "The entity namespace Fiben is taken from the input; the query class is named Fiben160Query so that it does not clash with the method Fiben160.",
    "Mapping documents: one file Fiben.hbm.xml for all four entities, with no assembly attribute; class names are fully qualified (Fiben.X), relying on the caller's build to resolve the assembly.",
    "Each table is mapped with schema=\"{{schema}}\" in the class element.",
    "Primary keys use the assigned generator, since the tables have no identity columns.",
    "Foreign key columns (ISOWNEDBY, ISMANAGEDBY, ISHELDBY, REFERSTO, HASPLACEOFBIRTH, HASCITIZENSHIP, HASLASTLTRADEDVALUE column names as given) are mapped as plain scalar properties, with no many-to-one associations, because the query is native SQL and needs none.",
    "DATETIME2(6) columns are mapped with type DateTime; NVARCHAR(1024) columns are mapped as string with length 1024; FLOAT is mapped as double; BIGINT as long; INT as int.",
    "Nullable columns map to nullable CLR properties (long?, int?, DateTime?, string?, double?); NOT NULL primary keys map to non-nullable types.",
    "The Latin1_General_100_BIN2 collation of the text columns is not restated in the mapping; the comparison in the IN predicate and the GROUP BY use the column collations from the database, which are the same on both sides of each comparison.",
    "The caller's hbm2ddl setting is none, so no DDL is generated and no reserved-word quoting is added; none of the table or column names used here is a reserved word in T-SQL."
  ]
}
```