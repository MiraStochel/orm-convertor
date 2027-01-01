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
  <class name="Fiben.CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="long" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="long" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="string" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="string" length="1024" />
  </class>

  <class name="Fiben.INDUSTRYSECTORCLASSIFIER" table="INDUSTRYSECTORCLASSIFIER" schema="{{schema}}">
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

public static class Fiben103Queries
{
    public static IQuery Fiben103(ISession session)
    {
        const string hql = """
            select oCorporation.HASLEGALNAME as oCorporation_hasLegalName,
                   oIndustrySectorClassifier.HASNUMERICCODE as oIndustrySectorClassifier_hasNumericCode,
                   oIndustrySectorClassifier.HASUNIQUEIDENTIFIER as oIndustrySectorClassifier_hasUniqueIdentifier,
                   oIndustrySectorClassifier.HASFORMALNAME as oIndustrySectorClassifier_hasFormalName,
                   oIndustrySectorClassifier.HASDESCRIPTION as oIndustrySectorClassifier_hasDescription
            from Fiben.CORPORATION oCorporation, Fiben.INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier
            where oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
              and oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben103.hql | HqlQuery
```hql
select oCorporation.HASLEGALNAME as oCorporation_hasLegalName,
       oIndustrySectorClassifier.HASNUMERICCODE as oIndustrySectorClassifier_hasNumericCode,
       oIndustrySectorClassifier.HASUNIQUEIDENTIFIER as oIndustrySectorClassifier_hasUniqueIdentifier,
       oIndustrySectorClassifier.HASFORMALNAME as oIndustrySectorClassifier_hasFormalName,
       oIndustrySectorClassifier.HASDESCRIPTION as oIndustrySectorClassifier_hasDescription
from Fiben.CORPORATION oCorporation, Fiben.INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier
where oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
  and oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The foreign key CORPORATION.ISCLASSIFIEDBY is mapped as a plain scalar property, as the input entity declares it, not as a many-to-one association, so the entity shape stays the same as the input.",
    "The source SQL INNER JOIN is translated as an HQL theta-style join in the from clause with the join condition in the where clause; for these two tables this is an inner join with the same rows.",
    "The entity names are the fully qualified class names Fiben.CORPORATION and Fiben.INDUSTRYSECTORCLASSIFIER, and the HQL uses those names.",
    "The select clause keeps the source column aliases with the 'as' keyword; the rows come back as object[] in the listed order, so the aliases do not affect the result.",
    "A single mapping file Fiben.hbm.xml covers both classes; the root element has no assembly attribute.",
    "The identifiers use the assigned generator, since the input gives no generation strategy.",
    "String properties are mapped as type string with length 1024, matching NVARCHAR(1024); nullable long? properties are mapped with type long and are nullable by default.",
    "The static class holding the query method is named Fiben103Queries, because C# does not allow a member to have the name of its enclosing type.",
    "The HQL text is also held as a local constant in the C# method, which is the text of the Fiben103.hql file.",
    "No native SQL query is written, so no SqlQuery file is included; the input Fiben103.sql is translated to HQL.",
    "The Latin1_General_100_BIN2 collation of the text columns is left to the database and affects the IN comparison identically in the source and the translation."
  ]
}
```