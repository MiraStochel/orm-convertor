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

FILE: CORPORATION.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="CORPORATION" table="CORPORATION" schema="{{schema}}">
        <id name="CORPORATIONID" column="CORPORATIONID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="ISCLASSIFIEDBY" not-null="false" type="Int64" />
        <property name="ISDOMICILEDIN" not-null="false" type="Int64" />
        <property name="HASTICKERSYMBOL" not-null="false" type="String" length="1024" />
        <property name="HASLEGALNAME" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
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

FILE: INDUSTRYSECTORCLASSIFIER.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="INDUSTRYSECTORCLASSIFIER" table="INDUSTRYSECTORCLASSIFIER" schema="{{schema}}">
        <id name="INDUSTRYSECTORCLASSIFIERID" column="INDUSTRYSECTORCLASSIFIERID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="ISDEFINEDBY" not-null="false" type="Int64" />
        <property name="HASUNIQUEIDENTIFIER" not-null="false" type="String" length="1024" />
        <property name="HASDESCRIPTION" not-null="false" type="String" length="1024" />
        <property name="HASNUMERICCODE" not-null="false" type="String" length="1024" />
        <property name="HASFORMALNAME" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
```

FILE: Fiben103Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Fiben;

public static class Fiben103Query
{
public static IQuery Fiben103(ISession session)
{
    return session.CreateQuery(
        """
        select oCorporation.HASLEGALNAME as oCorporation_hasLegalName, oIndustrySectorClassifier.HASNUMERICCODE as oIndustrySectorClassifier_hasNumericCode, oIndustrySectorClassifier.HASUNIQUEIDENTIFIER as oIndustrySectorClassifier_hasUniqueIdentifier, oIndustrySectorClassifier.HASFORMALNAME as oIndustrySectorClassifier_hasFormalName, oIndustrySectorClassifier.HASDESCRIPTION as oIndustrySectorClassifier_hasDescription
        from CORPORATION oCorporation
            inner join INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier with oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
        where oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select oCorporation.HASLEGALNAME as oCorporation_hasLegalName, oIndustrySectorClassifier.HASNUMERICCODE as oIndustrySectorClassifier_hasNumericCode, oIndustrySectorClassifier.HASUNIQUEIDENTIFIER as oIndustrySectorClassifier_hasUniqueIdentifier, oIndustrySectorClassifier.HASFORMALNAME as oIndustrySectorClassifier_hasFormalName, oIndustrySectorClassifier.HASDESCRIPTION as oIndustrySectorClassifier_hasDescription
from CORPORATION oCorporation
    inner join INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier with oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
where oIndustrySectorClassifier.HASFORMALNAME in ('Mining', 'Services')
```

FILE: Fiben103LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Fiben;

public static class Fiben103LinqQuery
{
public static IQueryable Fiben103(ISession session)
{
    return session.Query<CORPORATION>()
        .Join(session.Query<INDUSTRYSECTORCLASSIFIER>(), oCorporation => oCorporation.ISCLASSIFIEDBY, oIndustrySectorClassifier => oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID, (oCorporation, oIndustrySectorClassifier) => new { oCorporation, oIndustrySectorClassifier })
        .Where(t => new[] { "Mining", "Services" }.Contains(t.oIndustrySectorClassifier.HASFORMALNAME))
        .Select(t => new { oCorporation_hasLegalName = t.oCorporation.HASLEGALNAME, oIndustrySectorClassifier_hasNumericCode = t.oIndustrySectorClassifier.HASNUMERICCODE, oIndustrySectorClassifier_hasUniqueIdentifier = t.oIndustrySectorClassifier.HASUNIQUEIDENTIFIER, oIndustrySectorClassifier_hasFormalName = t.oIndustrySectorClassifier.HASFORMALNAME, oIndustrySectorClassifier_hasDescription = t.oIndustrySectorClassifier.HASDESCRIPTION });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (CORPORATION): Table name 'CORPORATION' supplied by the database catalog.",
    "Supplied (CORPORATION): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CORPORATION.CORPORATIONID): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.CORPORATIONID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISCLASSIFIEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISCLASSIFIEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISDOMICILEDIN): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISDOMICILEDIN): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Length 1024 supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Length 1024 supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION): Primary key (CORPORATIONID) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER): Table name 'INDUSTRYSECTORCLASSIFIER' supplied by the database catalog.",
    "Supplied (INDUSTRYSECTORCLASSIFIER): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.INDUSTRYSECTORCLASSIFIERID): Database type BigInt supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.INDUSTRYSECTORCLASSIFIERID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.ISDEFINEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.ISDEFINEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASUNIQUEIDENTIFIER): Database type VarChar supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASUNIQUEIDENTIFIER): Length 1024 supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASUNIQUEIDENTIFIER): Nullability (NULL) supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASDESCRIPTION): Database type VarChar supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASDESCRIPTION): Length 1024 supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASDESCRIPTION): Nullability (NULL) supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASNUMERICCODE): Database type VarChar supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASNUMERICCODE): Length 1024 supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASNUMERICCODE): Nullability (NULL) supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASFORMALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASFORMALNAME): Length 1024 supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER.HASFORMALNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Supplied (INDUSTRYSECTORCLASSIFIER): Primary key (INDUSTRYSECTORCLASSIFIERID) supplied by the database catalog from '{{schema}}.INDUSTRYSECTORCLASSIFIER'.",
    "Incompleteness (CORPORATION): The catalog states the foreign key FK_CORPORATION_ISCLASSIFIEDBY_INDUSTRYSECTORCLASSIFIER towards 'INDUSTRYSECTORCLASSIFIER', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```
