FILE: ADDRESS.cs | CSharpEntity
```csharp
namespace Fiben;

public class ADDRESS
{
    public virtual long ADDRESSID { get; set; }

    public virtual long? ISINDEXTO { get; set; }

    public virtual long? POSTALADDRESS { get; set; }

    public virtual long? VIRTUALADDRESS { get; set; }

}
```

FILE: ADDRESS.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="ADDRESS" table="ADDRESS" schema="{{schema}}">
        <id name="ADDRESSID" column="ADDRESSID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="ISINDEXTO" not-null="false" type="Int64" />
        <property name="POSTALADDRESS" not-null="false" type="Int64" />
        <property name="VIRTUALADDRESS" not-null="false" type="Int64" />
    </class>
</hibernate-mapping>
```

FILE: AUTONOMOUSAGENT.cs | CSharpEntity
```csharp
namespace Fiben;

public class AUTONOMOUSAGENT
{
    public virtual long AUTONOMOUSAGENTID { get; set; }

}
```

FILE: AUTONOMOUSAGENT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="AUTONOMOUSAGENT" table="AUTONOMOUSAGENT" schema="{{schema}}">
        <id name="AUTONOMOUSAGENTID" column="AUTONOMOUSAGENTID" type="Int64">
            <generator class="assigned" />
        </id>
    </class>
</hibernate-mapping>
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

FILE: PERSON.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="PERSON" table="PERSON" schema="{{schema}}">
        <id name="PERSONID" column="PERSONID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="HASPLACEOFBIRTH" not-null="false" type="Int64" />
        <property name="HASCITIZENSHIP" not-null="false" type="Int64" />
        <property name="HASGENDER" not-null="false" type="String" length="1024" />
        <property name="HASDATEOFBIRTH" not-null="false" type="DateTime" precision="6" />
        <property name="HASPERSONNAME" not-null="false" type="String" length="1024" />
        <property name="HASLASTNAME" not-null="false" type="String" length="1024" />
        <property name="HASFIRSTNAME" not-null="false" type="String" length="1024" />
        <property name="HASMIDDLENAMEORINITIAL" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
```

FILE: POSTALADDRESS.cs | CSharpEntity
```csharp
namespace Fiben;

public class POSTALADDRESS
{
    public virtual long POSTALADDRESSID { get; set; }

    public virtual long? HASCOUNTRY { get; set; }

    public virtual string? HASADDRESSLINE1 { get; set; }

    public virtual string? HASADDRESSLINE2 { get; set; }

    public virtual string? HASCITY { get; set; }

    public virtual string? HASPOSTALCODE { get; set; }

    public virtual string? HASSTATE { get; set; }

}
```

FILE: POSTALADDRESS.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">
    <class name="POSTALADDRESS" table="POSTALADDRESS" schema="{{schema}}">
        <id name="POSTALADDRESSID" column="POSTALADDRESSID" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="HASCOUNTRY" not-null="false" type="Int64" />
        <property name="HASADDRESSLINE1" not-null="false" type="String" length="1024" />
        <property name="HASADDRESSLINE2" not-null="false" type="String" length="1024" />
        <property name="HASCITY" not-null="false" type="String" length="1024" />
        <property name="HASPOSTALCODE" not-null="false" type="String" length="1024" />
        <property name="HASSTATE" not-null="false" type="String" length="1024" />
    </class>
</hibernate-mapping>
```

FILE: Fiben82Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Fiben;

public static class Fiben82Query
{
public static IQuery Fiben82(ISession session)
{
    return session.CreateQuery(
        """
        select count(oPostalAddress.HASSTATE) as AggResult1
        from POSTALADDRESS oPostalAddress
            inner join ADDRESS Address1 with oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS
            inner join AUTONOMOUSAGENT AutonomousAgent1 with Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID
            inner join PERSON oPerson with AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID
        where oPerson.HASFIRSTNAME = 'Luis' and oPerson.HASLASTNAME = 'Statz'
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select count(oPostalAddress.HASSTATE) as AggResult1
from POSTALADDRESS oPostalAddress
    inner join ADDRESS Address1 with oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS
    inner join AUTONOMOUSAGENT AutonomousAgent1 with Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID
    inner join PERSON oPerson with AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID
where oPerson.HASFIRSTNAME = 'Luis' and oPerson.HASLASTNAME = 'Statz'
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
    "Supplied (ADDRESS): Table name 'ADDRESS' supplied by the database catalog.",
    "Supplied (ADDRESS): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ADDRESS.ADDRESSID): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.ADDRESSID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.ISINDEXTO): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.ISINDEXTO): Nullability (NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.POSTALADDRESS): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.POSTALADDRESS): Nullability (NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.VIRTUALADDRESS): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.VIRTUALADDRESS): Nullability (NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS): Primary key (ADDRESSID) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (AUTONOMOUSAGENT): Table name 'AUTONOMOUSAGENT' supplied by the database catalog.",
    "Supplied (AUTONOMOUSAGENT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AUTONOMOUSAGENT.AUTONOMOUSAGENTID): Database type BigInt supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (AUTONOMOUSAGENT.AUTONOMOUSAGENTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (AUTONOMOUSAGENT): Primary key (AUTONOMOUSAGENTID) supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (PERSON): Table name 'PERSON' supplied by the database catalog.",
    "Supplied (PERSON): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PERSON.PERSONID): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.PERSONID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPLACEOFBIRTH): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPLACEOFBIRTH): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASCITIZENSHIP): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASCITIZENSHIP): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Database type Timestamp supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON): Primary key (PERSONID) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (POSTALADDRESS): Table name 'POSTALADDRESS' supplied by the database catalog.",
    "Supplied (POSTALADDRESS): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (POSTALADDRESS.POSTALADDRESSID): Database type BigInt supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.POSTALADDRESSID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCOUNTRY): Database type BigInt supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCOUNTRY): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE1): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE1): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE1): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE2): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE2): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE2): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCITY): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCITY): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCITY): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASPOSTALCODE): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASPOSTALCODE): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASPOSTALCODE): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASSTATE): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASSTATE): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASSTATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS): Primary key (POSTALADDRESSID) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Incompleteness (ADDRESS): The catalog states the foreign key FK_ADDRESS_ISINDEXTO_AUTONOMOUSAGENT towards 'AUTONOMOUSAGENT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ADDRESS): The catalog states the foreign key FK_ADDRESS_POSTALADDRESS towards 'POSTALADDRESS', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (PERSON): The catalog states the foreign key FK_AUTONOMOUSAGENT_PERSON towards 'AUTONOMOUSAGENT', but the entity has no navigation property of that type; the relation is not generated.",
    "Omitted (query Fiben82, unit Fiben82.sql, artifact CSharpLinqQuery): COUNT is projected without a grouping, and NHibernate 5.7.0 has no chain measured to answer with the one row of such a query over no rows, so the query has no LINQ form and the HQL form stands alone."
  ]
}
```
