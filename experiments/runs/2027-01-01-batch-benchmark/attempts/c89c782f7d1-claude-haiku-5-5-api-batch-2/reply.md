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
    <id name="ADDRESSID" column="ADDRESSID" type="long">
      <generator class="assigned" />
    </id>
    <property name="ISINDEXTO" column="ISINDEXTO" type="long" />
    <property name="POSTALADDRESS" column="POSTALADDRESS" type="long" />
    <property name="VIRTUALADDRESS" column="VIRTUALADDRESS" type="long" />
  </class>

  <class name="Fiben.AUTONOMOUSAGENT" table="AUTONOMOUSAGENT" schema="{{schema}}">
    <id name="AUTONOMOUSAGENTID" column="AUTONOMOUSAGENTID" type="long">
      <generator class="assigned" />
    </id>
  </class>

  <class name="Fiben.PERSON" table="PERSON" schema="{{schema}}">
    <id name="PERSONID" column="PERSONID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="long" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="long" />
    <property name="HASGENDER" column="HASGENDER" type="string" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="string" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="string" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="string" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="string" length="1024" />
  </class>

  <class name="Fiben.POSTALADDRESS" table="POSTALADDRESS" schema="{{schema}}">
    <id name="POSTALADDRESSID" column="POSTALADDRESSID" type="long">
      <generator class="assigned" />
    </id>
    <property name="HASCOUNTRY" column="HASCOUNTRY" type="long" />
    <property name="HASADDRESSLINE1" column="HASADDRESSLINE1" type="string" length="1024" />
    <property name="HASADDRESSLINE2" column="HASADDRESSLINE2" type="string" length="1024" />
    <property name="HASCITY" column="HASCITY" type="string" length="1024" />
    <property name="HASPOSTALCODE" column="HASPOSTALCODE" type="string" length="1024" />
    <property name="HASSTATE" column="HASSTATE" type="string" length="1024" />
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
  "model": "Claude, a large language model made by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the input names and namespace Fiben; all properties are public virtual. Foreign-key columns are mapped as plain scalar properties, not as many-to-one associations, so the query uses theta-style joins.",
    "Each table is mapped with schema=\"{{schema}}\" and the table name as given. Primary keys use the assigned generator, since the database defines no identity.",
    "Nullable CLR types (long?, string?, DateTime?) map to the same scalar NHibernate types as their non-nullable forms; NULL columns are read as null. String columns use length 1024; the BIN2 collation is not modelled because it is a column property of the database and is used by the comparisons as they are.",
    "The root element has no assembly attribute, as required; the class names in the mapping are therefore Fiben.X, relying on the caller's build to supply the assembly.",
    "Fiben82.sql is translated to HQL, not to native SQL, so no SqlQuery file is written. The HQL uses comma-separated FROM entities with the join conditions in WHERE, which is equivalent to the source's INNER JOINs.",
    "COUNT(oPostalAddress.HASSTATE) counts non-null HASSTATE values over the joined rows, as the source does; NHibernate's count returns a 64-bit integer, and the single column is returned as an object array per row.",
    "The projection alias 'as AggResult1' in the HQL select clause is accepted by NHibernate's HQL grammar; the row values are identified by position.",
    "The source query's literals 'Luis' and 'Statz' are kept as literals, so the method takes only the session parameter.",
    "The HQL text appears both as a const string inside the C# query method and as the separate .hql file, since the role rules do not say how the method obtains its text; the two copies are identical.",
    "The query class is named Fiben82Query so that the public static method can be named Fiben82 as the query name requires.",
    "The mapping file is a single document Fiben.hbm.xml containing all four classes, and it uses the urn:nhibernate-mapping-2.2 namespace as required."
  ]
}
```