FILE: CORPORATION.cs | CSharpEntity
```cs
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
```cs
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
  <class name="Fiben.CORPORATION" table="[{{schema}}].[CORPORATION]">
    <id name="CORPORATIONID" column="CORPORATIONID">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" length="1024" />
  </class>

  <class name="Fiben.INDUSTRYSECTORCLASSIFIER" table="[{{schema}}].[INDUSTRYSECTORCLASSIFIER]">
    <id name="INDUSTRYSECTORCLASSIFIERID" column="INDUSTRYSECTORCLASSIFIERID">
      <generator class="assigned" />
    </id>
    <property name="ISDEFINEDBY" column="ISDEFINEDBY" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" length="1024" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" length="1024" />
    <property name="HASNUMERICCODE" column="HASNUMERICCODE" length="1024" />
    <property name="HASFORMALNAME" column="HASFORMALNAME" length="1024" />
  </class>
</hibernate-mapping>
```

FILE: Fiben103.cs | CSharpQuery
```cs
using NHibernate;

namespace Fiben;

public static class Fiben103Query
{
    public static IQuery Fiben103(ISession session)
    {
        const string hql =
            "select oCorporation.HASLEGALNAME, " +
            "oIndustrySectorClassifier.HASNUMERICCODE, " +
            "oIndustrySectorClassifier.HASUNIQUEIDENTIFIER, " +
            "oIndustrySectorClassifier.HASFORMALNAME, " +
            "oIndustrySectorClassifier.HASDESCRIPTION " +
            "from CORPORATION oCorporation, INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier " +
            "where oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID " +
            "and oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')";

        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben103.hql | HqlQuery
```hql
select oCorporation.HASLEGALNAME, oIndustrySectorClassifier.HASNUMERICCODE, oIndustrySectorClassifier.HASUNIQUEIDENTIFIER, oIndustrySectorClassifier.HASFORMALNAME, oIndustrySectorClassifier.HASDESCRIPTION
from CORPORATION oCorporation, INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier
where oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
and oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
```

REPORT:

```json
{
  "model": "OpenAI GPT-5 (exact API snapshot not exposed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is preserved for entities and query methods.",
    "The HQL comma join with an equality predicate is used as the equivalent of the source INNER JOIN.",
    "A single mapping document maps both entities, using bracketed schema and table identifiers.",
    "Nullable long and string properties are left to NHibernate type inference; string lengths are mapped as 1024.",
    "The assigned identifier generator is used because the tables already exist and no inserts are required.",
    "The query class is named Fiben103Query so the required method can be named Fiben103 without a C# member/type name conflict.",
    "No query parameters are declared because the source query has none."
  ]
}
```