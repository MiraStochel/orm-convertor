FILE: CORPORATION.cs | CSharpEntity

```csharp
namespace Fiben;

public class CORPORATION
{
    public virtual long CORPORATIONID { get; set; }

    public virtual long? ISCLASSIFIEDBY { get; set; }

    public virtual long? ISDOMICILEDIN { get; set; }

    public virtual string? HASTICKERSYMBOL { get; set; }

    public virtual string? HASLEGALNAME { get; set; }
}
```

FILE: INDUSTRYSECTORCLASSIFIER.cs | CSharpEntity

```csharp
namespace Fiben;

public class INDUSTRYSECTORCLASSIFIER
{
    public virtual long INDUSTRYSECTORCLASSIFIERID { get; set; }

    public virtual long? ISDEFINEDBY { get; set; }

    public virtual string? HASUNIQUEIDENTIFIER { get; set; }

    public virtual string? HASDESCRIPTION { get; set; }

    public virtual string? HASNUMERICCODE { get; set; }

    public virtual string? HASFORMALNAME { get; set; }
}
```

FILE: Fiben.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   default-access="property"
                   default-cascade="none"
                   default-lazy="false">

  <class name="Fiben.CORPORATION" table="{{schema}}.CORPORATION">
    <id name="CORPORATIONID" column="CORPORATIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="Int64" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="Int64" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" />
  </class>

  <class name="Fiben.INDUSTRYSECTORCLASSIFIER" table="{{schema}}.INDUSTRYSECTORCLASSIFIER">
    <id name="INDUSTRYSECTORCLASSIFIERID" column="INDUSTRYSECTORCLASSIFIERID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISDEFINEDBY" column="ISDEFINEDBY" type="Int64" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" length="1024" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="String" length="1024" />
    <property name="HASNUMERICCODE" column="HASNUMERICCODE" type="String" length="1024" />
    <property name="HASFORMALNAME" column="HASFORMALNAME" type="String" length="1024" />
  </class>

</hibernate-mapping>
```

FILE: Fiben103.cs | CSharpQuery

```csharp
using NHibernate;

namespace Fiben;

public static class Fiben103
{
    private const string Sql = @"SELECT oCorporation.HASLEGALNAME AS oCorporation_hasLegalName, oIndustrySectorClassifier.HASNUMERICCODE AS oIndustrySectorClassifier_hasNumericCode, oIndustrySectorClassifier.HASUNIQUEIDENTIFIER AS oIndustrySectorClassifier_hasUniqueIdentifier, oIndustrySectorClassifier.HASFORMALNAME AS oIndustrySectorClassifier_hasFormalName, oIndustrySectorClassifier.HASDESCRIPTION AS oIndustrySectorClassifier_hasDescription
FROM {{schema}}.CORPORATION oCorporation
INNER JOIN {{schema}}.INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier ON oCorporation.ISCLASSIFIEDBY=oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
WHERE oIndustrySectorClassifier.HASFORMALNAME IN ('Mining', 'Services')";

    public static IQuery Fiben103(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: Fiben103.sql | SqlQuery

```sql
SELECT oCorporation.HASLEGALNAME AS oCorporation_hasLegalName, oIndustrySectorClassifier.HASNUMERICCODE AS oIndustrySectorClassifier_hasNumericCode, oIndustrySectorClassifier.HASUNIQUEIDENTIFIER AS oIndustrySectorClassifier_hasUniqueIdentifier, oIndustrySectorClassifier.HASFORMALNAME AS oIndustrySectorClassifier_hasFormalName, oIndustrySectorClassifier.HASDESCRIPTION AS oIndustrySectorClassifier_hasDescription
FROM {{schema}}.CORPORATION oCorporation
INNER JOIN {{schema}}.INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier ON oCorporation.ISCLASSIFIEDBY=oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
WHERE oIndustrySectorClassifier.HASFORMALNAME IN ('Mining', 'Services')
```

REPORT:

```json
{
  "model": "Qwen",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input (Fiben) is kept: the entity classes, the mapping document's class names and the query file all live in namespace Fiben.",
    "The <class> name attributes are the fully qualified type names (Fiben.CORPORATION, Fiben.INDUSTRYSECTORCLASSIFIER); no assembly attribute is written, as the rules require - the caller's build supplies the assembly name against which NHibernate resolves these type names.",
    "The primary keys are plain BIGINT columns with no identity, so both <id> elements use <generator class=\"assigned\"/>; no unsaved-value is given.",
    "Property types: long / long? mapped as Int64, string? mapped as String with length 1024 to match NVARCHAR(1024). The length only matters for schema generation or validation, which the caller does not run.",
    "The foreign keys (CORPORATION.ISCLASSIFIEDBY, INDUSTRYSECTORCLASSIFIER.ISDEFINEDBY) are mapped as plain scalar properties exactly as in the input entities; no association / many-to-one is mapped, since the input has no navigation property.",
    "The query is written as native SQL through session.CreateSQLQuery, with the source T-SQL statement kept unchanged, so that the rows returned are exactly the rows of the source query; the five projection aliases and their order are preserved, so each row comes back as an array of oCorporation_hasLegalName, oIndustrySectorClassifier_hasNumericCode, oIndustrySectorClassifier_hasUniqueIdentifier, oIndustrySectorClassifier_hasFormalName, oIndustrySectorClassifier_hasDescription. This avoids any dependency on HQL entity-name resolution while returning the same shape of row as the HQL form would.",
    "The schema is written unbracketed, as {{schema}}.CORPORATION and {{schema}}.INDUSTRYSECTORCLASSIFIER, both in the mapping table attributes and in the SQL text, mirroring the way the input writes it.",
    "The query file and the query class are named Fiben103 after the source query; it holds the single public static method Fiben103(ISession session) which returns the IQuery (ISQLQuery is an IQuery) with no parameters to set, since the source query has none.",
    "Table and column name spelling and case are kept as in the DDL; with the database collation SQL_Latin1_General_CP1_CI_AS the case is not significant for SQL Server identifier resolution.",
    "No session factory, configuration, connection string, schema generation or DDL is emitted, per the rules."
  ]
}
```