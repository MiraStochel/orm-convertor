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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben">

  <class name="ADDRESS" table="ADDRESS" schema="{{schema}}">
    <id name="ADDRESSID" column="ADDRESSID">
      <generator class="assigned" />
    </id>
    <property name="ISINDEXTO" column="ISINDEXTO" />
    <property name="POSTALADDRESS" column="POSTALADDRESS" />
    <property name="VIRTUALADDRESS" column="VIRTUALADDRESS" />
  </class>

  <class name="AUTONOMOUSAGENT" table="AUTONOMOUSAGENT" schema="{{schema}}">
    <id name="AUTONOMOUSAGENTID" column="AUTONOMOUSAGENTID">
      <generator class="assigned" />
    </id>
  </class>

  <class name="PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" />
    <property name="HASGENDER" column="HASGENDER" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" length="1024" />
  </class>

  <class name="POSTALADDRESS" table="POSTALADDRESS" schema="{{schema}}">
    <id name="POSTALADDRESSID" column="POSTALADDRESSID">
      <generator class="assigned" />
    </id>
    <property name="HASCOUNTRY" column="HASCOUNTRY" />
    <property name="HASADDRESSLINE1" column="HASADDRESSLINE1" length="1024" />
    <property name="HASADDRESSLINE2" column="HASADDRESSLINE2" length="1024" />
    <property name="HASCITY" column="HASCITY" length="1024" />
    <property name="HASPOSTALCODE" column="HASPOSTALCODE" length="1024" />
    <property name="HASSTATE" column="HASSTATE" length="1024" />
  </class>

</hibernate-mapping>
```

FILE: Fiben82.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben82Query
{
    private const string Hql = @"select count(oPostalAddress.HASSTATE) as AggResult1
from POSTALADDRESS oPostalAddress
inner join ADDRESS Address1 with oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS
inner join AUTONOMOUSAGENT AutonomousAgent1 with Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID
inner join PERSON oPerson with AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID
where oPerson.HASFIRSTNAME = 'Luis'
  and oPerson.HASLASTNAME = 'Statz'";

    public static IQuery Fiben82(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Fiben82.hql | HqlQuery
```sql
select count(oPostalAddress.HASSTATE) as AggResult1
from POSTALADDRESS oPostalAddress
inner join ADDRESS Address1 with oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS
inner join AUTONOMOUSAGENT AutonomousAgent1 with Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID
inner join PERSON oPerson with AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID
where oPerson.HASFIRSTNAME = 'Luis'
  and oPerson.HASLASTNAME = 'Statz'
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt (Claude Agent SDK identity, a note on writing speed for time estimates, working directory, platform and shell details, handling rules for downloaded files, model name, current date); apart from the model name given in this report, it was not used for the translation.",
    "The interface supplied the user's email address as automatic context; it was ignored."
  ],
  "assumptions": [
    "The foreign key columns stay plain nullable long properties, as in the input classes, instead of many-to-one associations; the query therefore uses NHibernate entity joins (inner join Entity alias with condition).",
    "The primary keys are not identity columns, so every id uses the generator 'assigned'.",
    "The HQL count function returns a 64-bit integer (long) in NHibernate, while COUNT in T-SQL returns int; the value is the same and the caller is assumed to compare by value.",
    "The query selects a single field, so NHibernate returns each row as the scalar value itself, not as an object array of length one, when the caller lists it without a type argument.",
    "The string literals 'Luis' and 'Statz' stay literals in the HQL, because the source query has no parameters.",
    "The class holding the query is named Fiben82Query, because a C# class cannot contain a method with its own name; the method keeps the name Fiben82.",
    "The code was neither compiled nor run."
  ]
}
```