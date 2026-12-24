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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">

  <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
    <id name="CORPORATIONID" column="CORPORATIONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISCLASSIFIEDBY" column="ISCLASSIFIEDBY" type="Int64" not-null="false" />
    <property name="ISDOMICILEDIN" column="ISDOMICILEDIN" type="Int64" not-null="false" />
    <property name="HASTICKERSYMBOL" column="HASTICKERSYMBOL" type="String" length="1024" not-null="false" />
    <property name="HASLEGALNAME" column="HASLEGALNAME" type="String" length="1024" not-null="false" />
  </class>

  <class name="INDUSTRYSECTORCLASSIFIER" table="INDUSTRYSECTORCLASSIFIER" schema="{{schema}}">
    <id name="INDUSTRYSECTORCLASSIFIERID" column="INDUSTRYSECTORCLASSIFIERID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISDEFINEDBY" column="ISDEFINEDBY" type="Int64" not-null="false" />
    <property name="HASUNIQUEIDENTIFIER" column="HASUNIQUEIDENTIFIER" type="String" length="1024" not-null="false" />
    <property name="HASDESCRIPTION" column="HASDESCRIPTION" type="String" length="1024" not-null="false" />
    <property name="HASNUMERICCODE" column="HASNUMERICCODE" type="String" length="1024" not-null="false" />
    <property name="HASFORMALNAME" column="HASFORMALNAME" type="String" length="1024" not-null="false" />
  </class>

</hibernate-mapping>
```

FILE: Fiben103.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben103Query
{
    private const string Hql = """
        select oCorporation.HASLEGALNAME as oCorporation_hasLegalName,
               oIndustrySectorClassifier.HASNUMERICCODE as oIndustrySectorClassifier_hasNumericCode,
               oIndustrySectorClassifier.HASUNIQUEIDENTIFIER as oIndustrySectorClassifier_hasUniqueIdentifier,
               oIndustrySectorClassifier.HASFORMALNAME as oIndustrySectorClassifier_hasFormalName,
               oIndustrySectorClassifier.HASDESCRIPTION as oIndustrySectorClassifier_hasDescription
        from CORPORATION oCorporation, INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier
        where oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
          and oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
        """;

    public static IQuery Fiben103(ISession session)
    {
        return session.CreateQuery(Hql);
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
from CORPORATION oCorporation, INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier
where oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
  and oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder injected by the interface carrying the user's email address as account context; ignored and not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored except for the model name reported here."
  ],
  "assumptions": [
    "The static class holding the query method is named Fiben103Query, because C# does not allow a method to have the same name as its enclosing type (CS0542); the method keeps the name Fiben103.",
    "The foreign-key columns ISCLASSIFIEDBY, ISDOMICILEDIN and ISDEFINEDBY stay plain long? properties as in the input, with no many-to-one association.",
    "The SQL INNER JOIN ... ON is written as an HQL theta join (two entities in the from clause with the join condition in the where clause); it returns the same rows as the inner join.",
    "The string literals 'Mining' and 'Services' stay inline in the HQL, as in the source SQL, so the comparison uses the Latin1_General_100_BIN2 collation of the column HASFORMALNAME, as in the source.",
    "The HQL select clause keeps the source column aliases; each row comes back as an object[] of the five fields in the requested order.",
    "Both identifiers use the generator 'assigned', since the tables have no identity columns and the translation only reads.",
    "Table and column names are written unquoted in upper case, as in the DDL, and the schema is written as the placeholder {{schema}} in the schema attribute of each class.",
    "One mapping document (Fiben.hbm.xml) covers both entities; it carries namespace=\"Fiben\" and no assembly attribute, and the caller's build supplies the assembly name."
  ]
}
```