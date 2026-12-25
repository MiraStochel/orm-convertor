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

FILE: CORPORATION.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" length="1024" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" length="1024" />
  </class>
</hibernate-mapping>
```

FILE: INDUSTRYSECTORCLASSIFIER.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
  <class name="INDUSTRYSECTORCLASSIFIER" table="INDUSTRYSECTORCLASSIFIER" schema="{{schema}}">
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
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben103Query
{
    private const string Hql = @"select oCorporation.HASLEGALNAME as oCorporation_hasLegalName,
       oIndustrySectorClassifier.HASNUMERICCODE as oIndustrySectorClassifier_hasNumericCode,
       oIndustrySectorClassifier.HASUNIQUEIDENTIFIER as oIndustrySectorClassifier_hasUniqueIdentifier,
       oIndustrySectorClassifier.HASFORMALNAME as oIndustrySectorClassifier_hasFormalName,
       oIndustrySectorClassifier.HASDESCRIPTION as oIndustrySectorClassifier_hasDescription
from CORPORATION oCorporation
inner join INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier with oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
where oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')";

    public static IQuery Fiben103(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben103.hql | HqlQuery
```sql
select oCorporation.HASLEGALNAME as oCorporation_hasLegalName,
       oIndustrySectorClassifier.HASNUMERICCODE as oIndustrySectorClassifier_hasNumericCode,
       oIndustrySectorClassifier.HASUNIQUEIDENTIFIER as oIndustrySectorClassifier_hasUniqueIdentifier,
       oIndustrySectorClassifier.HASFORMALNAME as oIndustrySectorClassifier_hasFormalName,
       oIndustrySectorClassifier.HASDESCRIPTION as oIndustrySectorClassifier_hasDescription
from CORPORATION oCorporation
inner join INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier with oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
where oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, platform, shell, OS version, model name, current date) and general agent instructions; none of it was used in the translation, except the model name for this report."
  ],
  "assumptions": [
    "The primary keys are plain BIGINT columns without IDENTITY, so the identifiers are mapped with the generator 'assigned'.",
    "ISCLASSIFIEDBY stays a scalar long? property as in the input, not a many-to-one association; the query therefore uses an HQL entity join with an explicit 'with' condition, which NHibernate renders as an INNER JOIN.",
    "ISDOMICILEDIN and ISDEFINEDBY have no referenced table in the input and are mapped as plain nullable columns.",
    "The literals 'Mining' and 'Services' stay in the HQL text as in the source; the comparison uses the BIN2 collation of the column, as in the source query.",
    "The mapping documents carry namespace=\"Fiben\" and no assembly attribute; the caller supplies the assembly name.",
    "The class holding the query method is named Fiben103Query, because a C# class cannot contain a method with its own name; the method keeps the query name Fiben103.",
    "The replaced schema name is a regular identifier that needs no quoting, as in the source SQL.",
    "The code was not compiled or run."
  ]
}
```