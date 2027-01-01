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

FILE: AUTONOMOUSAGENT.cs | CSharpEntity
```csharp
namespace Fiben;

public class AUTONOMOUSAGENT
{
    public virtual long AUTONOMOUSAGENTID { get; set; }
}
```

FILE: PERSON.cs | CSharpEntity
```csharp
using System;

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

FILE: Fiben.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.ADDRESS" table="ADDRESS" schema="{{schema}}">
    <id name="ADDRESSID" column="ADDRESSID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISINDEXTO" column="ISINDEXTO" type="Int64" />
    <property name="POSTALADDRESS" column="POSTALADDRESS" type="Int64" />
    <property name="VIRTUALADDRESS" column="VIRTUALADDRESS" type="Int64" />
  </class>

  <class name="Fiben.AUTONOMOUSAGENT" table="AUTONOMOUSAGENT" schema="{{schema}}">
    <id name="AUTONOMOUSAGENTID" column="AUTONOMOUSAGENTID" type="Int64">
      <generator class="assigned" />
    </id>
  </class>

  <class name="Fiben.PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="Int64" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="Int64" />
    <property name="HASGENDER" column="HASGENDER" type="String" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="String" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="String" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="String" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="String" length="1024" />
  </class>

  <class name="Fiben.POSTALADDRESS" table="POSTALADDRESS" schema="{{schema}}">
    <id name="POSTALADDRESSID" column="POSTALADDRESSID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASCOUNTRY" column="HASCOUNTRY" type="Int64" />
    <property name="HASADDRESSLINE1" column="HASADDRESSLINE1" type="String" length="1024" />
    <property name="HASADDRESSLINE2" column="HASADDRESSLINE2" type="String" length="1024" />
    <property name="HASCITY" column="HASCITY" type="String" length="1024" />
    <property name="HASPOSTALCODE" column="HASPOSTALCODE" type="String" length="1024" />
    <property name="HASSTATE" column="HASSTATE" type="String" length="1024" />
  </class>
</hibernate-mapping>
```

FILE: Fiben82.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben82Query
{
    public static IQuery Fiben82(ISession session)
    {
        const string hql = """
            select count(oPostalAddress.HASSTATE) as AggResult1
            from POSTALADDRESS oPostalAddress, ADDRESS Address1, AUTONOMOUSAGENT AutonomousAgent1, PERSON oPerson
            where oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS
              and Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID
              and AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID
              and oPerson.HASFIRSTNAME = 'Luis'
              and oPerson.HASLASTNAME = 'Statz'
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben82.hql | HqlQuery
```hql
select count(oPostalAddress.HASSTATE) as AggResult1
from POSTALADDRESS oPostalAddress, ADDRESS Address1, AUTONOMOUSAGENT AutonomousAgent1, PERSON oPerson
where oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS
  and Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID
  and AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID
  and oPerson.HASFIRSTNAME = 'Luis'
  and oPerson.HASLASTNAME = 'Statz'
```

REPORT:
```json
{
  "model": "Claude (Anthropic model, version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The native SQL query Fiben82 is translated to HQL over the mapped entities; the four tables are mapped as plain entities with their foreign-key columns kept as scalar properties, because the input entity classes have no navigation properties.",
    "The INNER JOIN chain is written as a theta-style HQL join (comma-separated entities with where-clause equalities), which gives the same rows as the inner joins.",
    "Fiben82 returns a single projected field. NHibernate's HQL returns a single select item as a scalar per row, not as a one-element array; the caller must read each row as the scalar (COUNT as Int64). If the caller strictly requires an array per row, that conflicts with NHibernate's single-item behaviour and is not resolved here.",
    "The C# class is named Fiben82Query because a static class cannot share its name with the method Fiben82.",
    "The HQL text is written as a const inside the method so that the C# file compiles on its own; the same text is also given in Fiben82.hql.",
    "Entity names are the unqualified class names, relying on the default auto-import of NHibernate mappings.",
    "The two literal comparisons are kept as literals, since the source query has no parameters; case-sensitivity follows the column collation Latin1_General_100_BIN2 as in the source.",
    "The identifiers use the assigned generator because the input gives the key values explicitly and no generator is specified.",
    "DATETIME2(6) column HASDATEOFBIRTH is mapped with type DateTime; it is only read and not used in the query, so this has no effect on the result.",
    "String properties carry length 1024 to match NVARCHAR(1024); no schema is generated, so this only documents the column.",
    "The {{schema}} placeholder is written as the schema of every table in the mapping document; no default_schema is set, as the environment states."
  ]
}
```