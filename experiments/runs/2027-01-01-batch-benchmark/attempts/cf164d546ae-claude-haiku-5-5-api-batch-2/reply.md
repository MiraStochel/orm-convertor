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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben" auto-import="true">
  <class name="FINANCIALSERVICEACCOUNT" table="FINANCIALSERVICEACCOUNT" schema="{{schema}}">
    <id name="FINANCIALSERVICEACCOUNTID" column="FINANCIALSERVICEACCOUNTID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISOWNEDBY" column="ISOWNEDBY" type="Int64" not-null="false" />
    <property name="ISMANAGEDBY" column="ISMANAGEDBY" type="Int64" not-null="false" />
    <property name="HASACCOUNTNUMBER" column="HASACCOUNTNUMBER" type="Int32" not-null="false" />
    <property name="HASSTARTDATE" column="HASSTARTDATE" type="DateTime" not-null="false" />
  </class>

  <class name="HOLDING" table="HOLDING" schema="{{schema}}">
    <id name="HOLDINGID" column="HOLDINGID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISHELDBY" column="ISHELDBY" type="Int64" not-null="false" />
    <property name="REFERSTO" column="REFERSTO" type="Int64" not-null="false" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="String" not-null="false" />
    <property name="HASCOUNT" column="HASCOUNT" type="Double" not-null="false" />
  </class>

  <class name="LISTEDSECURITY" table="LISTEDSECURITY" schema="{{schema}}">
    <id name="LISTEDSECURITYID" column="LISTEDSECURITYID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASLASTTRADEDVALUE" column="HASLASTTRADEDVALUE" type="Int64" not-null="false" />
    <property name="HASLISTINGDATE" column="HASLISTINGDATE" type="DateTime" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" not-null="false" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" not-null="false" />
  </class>

  <class name="PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="Int64" not-null="false" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="Int64" not-null="false" />
    <property name="HASGENDER" column="HASGENDER" type="String" not-null="false" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" not-null="false" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="String" not-null="false" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="String" not-null="false" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="String" not-null="false" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="String" not-null="false" />
  </class>
</hibernate-mapping>
```

FILE: Fiben160.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben160Query
{
    private const string Sql = @"SELECT COUNT(oOuterPerson.HASPERSONNAME) AS AggResult1
FROM {{schema}}.PERSON oOuterPerson
WHERE oOuterPerson.HASPERSONNAME IN(
    SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
    FROM {{schema}}.HOLDING oHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
    GROUP BY oPerson.HASPERSONNAME,oListedSecurity.HASTICKERSYMBOL,oListedSecurity.HASLEGALNAME
    HAVING SUM(oHolding.HASCOUNT) > 1000.0)";

    public static IQuery Fiben160(ISession session)
    {
        return session.CreateSQLQuery(Sql).AddScalar("AggResult1", NHibernateUtil.Int32);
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
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben160 is kept as native SQL (session.CreateSQLQuery) with the input SQL unchanged, so the rows are the same as the source query's. Because it is not an HQL select clause, each row comes back as a scalar int (AddScalar 'AggResult1' as Int32), not as a one-element array; the caller must accept that form.",
    "The C# class holding the query method is named Fiben160Query, because C# does not allow a member with the same name as its enclosing type; the method is named Fiben160 as the source query is.",
    "The SQL text is embedded as a constant in Fiben160.cs and also written to Fiben160.sql; the two are identical apart from the C# literal. The {{schema}} placeholder is written unbracketed, as in the input.",
    "One mapping document (Fiben.hbm.xml) maps all four classes, with namespace=\"Fiben\" so the class names are unqualified; it has no assembly attribute.",
    "The entity classes have no navigation properties in the input, so the foreign keys are not mapped as many-to-one or one-to-many associations; the entities map scalar columns only.",
    "The identifiers are not generated by the database (no identity columns), so they use the 'assigned' generator.",
    "Nullable value types map to the same NHibernate types with not-null=\"false\"; long maps to Int64, int to Int32, double to Double, DateTime to DateTime, string to String.",
    "The entity classes are public and non-sealed with public virtual mapped properties and no attributes, so NHibernate can create lazy proxies; no constructor is written, so the implicit parameterless constructor is used.",
    "The entity files use file-scoped namespace Fiben, as in the input; DateTime comes from the implicit System using supplied by the caller, so no using directive is written in them.",
    "The query file has only 'using NHibernate;', which is needed for ISession, IQuery and NHibernateUtil."
  ]
}
```