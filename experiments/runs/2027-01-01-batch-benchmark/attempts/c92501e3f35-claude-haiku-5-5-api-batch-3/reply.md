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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben" default-lazy="true">

  <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="long" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="long" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" length="1024" />
  </class>

  <class name="INDUSTRYSECTORCLASSIFIER" table="INDUSTRYSECTORCLASSIFIER" schema="{{schema}}">
    <id name="INDUSTRYSECTORCLASSIFIERID" column="INDUSTRYSECTORCLASSIFIERID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISDEFINEDBY" column="ISDEFINEDBY" type="long" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="string" length="1024" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="string" length="1024" />
    <property name="HASNUMERICCODE" column="HASNUMERICCODE" type="string" length="1024" />
    <property name="HASFORMALNAME" column="HASFORMALNAME" type="string" length="1024" />
  </class>

</hibernate-mapping>
```

FILE: Fiben103.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben103Query
{
    public static IQuery Fiben103(ISession session)
    {
        const string hql = """
            select oCorporation.HASLEGALNAME, oIndustrySectorClassifier.HASNUMERICCODE, oIndustrySectorClassifier.HASUNIQUEIDENTIFIER, oIndustrySectorClassifier.HASFORMALNAME, oIndustrySectorClassifier.HASDESCRIPTION
            from Fiben.CORPORATION oCorporation, Fiben.INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier
            where oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
              and oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben103.hql | HqlQuery
```text
select oCorporation.HASLEGALNAME, oIndustrySectorClassifier.HASNUMERICCODE, oIndustrySectorClassifier.HASUNIQUEIDENTIFIER, oIndustrySectorClassifier.HASFORMALNAME, oIndustrySectorClassifier.HASDESCRIPTION
from Fiben.CORPORATION oCorporation, Fiben.INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier
where oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
  and oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source's SQL join is an inner join written as a theta join; the HQL uses the same theta form with full entity names (Fiben.CORPORATION, Fiben.INDUSTRYSECTORCLASSIFIER) so that the entity names resolve without relying on auto-import.",
    "ISCLASSIFIEDBY is kept as a plain long? property, as the input entity has it, and not as a many-to-one association, so the entity shape is unchanged and the join is expressed in the query.",
    "The select clause of the HQL lists the five fields in the order the caller reads them; HQL select aliases were omitted because the caller reads rows by position and the aliases have no effect on the result.",
    "The query returns object[] rows, one per result row, with no DISTINCT, matching the SQL which has no DISTINCT.",
    "The HQL text is embedded as a raw string literal in the C# query file and also given as the separate Fiben103.hql file; both carry identical text.",
    "The static query class is named Fiben103Query because a member cannot carry the same name as its enclosing type in C#; the public static method is Fiben103(ISession session) as required.",
    "Nullable columns are mapped with type long and string (length 1024) without not-null; NHibernate maps them to long? and string? properties. Non-nullable primary keys are mapped with the assigned generator, since the tables have no identity.",
    "The mapping file has no assembly attribute; the namespace attribute on hibernate-mapping is set to Fiben so class names resolve to Fiben.CORPORATION and Fiben.INDUSTRYSECTORCLASSIFIER.",
    "The schema placeholder {{schema}} is written as the schema attribute value of both class elements, as the rules require.",
    "Comparison of HASFORMALNAME with the literals uses the column's Latin1_General_100_BIN2 collation, which makes it binary and case- and accent-sensitive, as in the source SQL; no collation is added to the query.",
    "The foreign key FK_CORPORATION_ISCLASSIFIEDBY_INDUSTRYSECTORCLASSIFIER is not mapped as an association and is not enforced by the translation; the database already has it.",
    "No native SQL query file (SqlQuery) was produced, because the query is translated to HQL."
  ]
}
```