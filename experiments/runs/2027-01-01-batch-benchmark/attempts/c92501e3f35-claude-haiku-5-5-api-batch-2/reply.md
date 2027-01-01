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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.INDUSTRYSECTORCLASSIFIER" table="INDUSTRYSECTORCLASSIFIER" schema="{{schema}}">
    <id name="INDUSTRYSECTORCLASSIFIERID" column="INDUSTRYSECTORCLASSIFIERID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISDEFINEDBY" column="ISDEFINEDBY" type="Int64" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="String" />
    <property name="HASNUMERICCODE" column="HASNUMERICCODE" type="String" />
    <property name="HASFORMALNAME" column="HASFORMALNAME" type="String" />
  </class>
  <class name="Fiben.CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="Int64" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="Int64" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" />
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
            from CORPORATION oCorporation, INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier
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
from CORPORATION oCorporation, INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier
where oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
and oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Fiben103 is written as HQL with a theta-style join in the where clause (oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID) instead of an ad-hoc 'inner join ... on', since the theta form is certainly supported by NHibernate 5.7; for an inner join both forms return the same rows.",
    "ISCLASSIFIEDBY and ISDOMICILEDIN stay plain long? properties, as in the input; no many-to-one association is mapped, so the join is explicit in the HQL.",
    "The query class is named Fiben103Query because C# forbids a member having the same name as its enclosing type; the method is named Fiben103 as the query name requires.",
    "The HQL text is embedded in the C# method as a raw string literal and also written to Fiben103.hql; both carry identical text.",
    "The HQL uses the unqualified entity names CORPORATION and INDUSTRYSECTORCLASSIFIER, which rely on NHibernate's default auto-import of the unqualified class name.",
    "The class name attributes are Fiben.CORPORATION and Fiben.INDUSTRYSECTORCLASSIFIER, with no assembly attribute on the root element, as the instructions require; the caller's build adds the assembly name.",
    "The 'Mining' and 'Services' literals are kept as HQL literals; the BIN2 collation of HASFORMALNAME governs the comparison exactly as in the native SQL, so case and accent sensitivity are unchanged.",
    "Columns are mapped with type Int64 for bigint and String for nvarchar; nullability of long? and string? follows the column definitions, and no lengths are declared because the table already exists.",
    "Ids use the 'assigned' generator; the caller only reads, so no id generation is exercised.",
    "Both entities are mapped in one hbm.xml document, Fiben.hbm.xml, with schema attribute {{schema}} on each class element.",
    "Query results are returned as object[] rows through session.CreateQuery with the select clause in the order the caller reads the fields."
  ]
}
```