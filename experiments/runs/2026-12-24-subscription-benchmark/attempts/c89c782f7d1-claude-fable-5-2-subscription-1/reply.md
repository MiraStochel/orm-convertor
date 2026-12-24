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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Fiben" schema="{{schema}}">

  <class name="ADDRESS" table="ADDRESS">
    <id name="ADDRESSID" column="ADDRESSID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISINDEXTO" column="ISINDEXTO" type="Int64" not-null="false" />
    <property name="POSTALADDRESS" column="POSTALADDRESS" type="Int64" not-null="false" />
    <property name="VIRTUALADDRESS" column="VIRTUALADDRESS" type="Int64" not-null="false" />
  </class>

  <class name="AUTONOMOUSAGENT" table="AUTONOMOUSAGENT">
    <id name="AUTONOMOUSAGENTID" column="AUTONOMOUSAGENTID" type="Int64">
      <generator class="assigned" />
    </id>
  </class>

  <class name="PERSON" table="PERSON">
    <id name="PERSONID" column="PERSONID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="Int64" not-null="false" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="Int64" not-null="false" />
    <property name="HASGENDER" column="HASGENDER" type="String" length="1024" not-null="false" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" type="DateTime" not-null="false" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" type="String" length="1024" not-null="false" />
    <property name="HASLASTNAME" column="HASLASTNAME" type="String" length="1024" not-null="false" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" type="String" length="1024" not-null="false" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" type="String" length="1024" not-null="false" />
  </class>

  <class name="POSTALADDRESS" table="POSTALADDRESS">
    <id name="POSTALADDRESSID" column="POSTALADDRESSID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASCOUNTRY" column="HASCOUNTRY" type="Int64" not-null="false" />
    <property name="HASADDRESSLINE1" column="HASADDRESSLINE1" type="String" length="1024" not-null="false" />
    <property name="HASADDRESSLINE2" column="HASADDRESSLINE2" type="String" length="1024" not-null="false" />
    <property name="HASCITY" column="HASCITY" type="String" length="1024" not-null="false" />
    <property name="HASPOSTALCODE" column="HASPOSTALCODE" type="String" length="1024" not-null="false" />
    <property name="HASSTATE" column="HASSTATE" type="String" length="1024" not-null="false" />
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
        const string hql =
            "select cast(count(oPostalAddress.HASSTATE) as int) as AggResult1 " +
            "from POSTALADDRESS oPostalAddress, ADDRESS Address1, AUTONOMOUSAGENT AutonomousAgent1, PERSON oPerson " +
            "where oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS " +
            "and Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID " +
            "and AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID " +
            "and oPerson.HASFIRSTNAME = 'Luis' " +
            "and oPerson.HASLASTNAME = 'Statz'";

        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben82.hql | HqlQuery
```hql
select cast(count(oPostalAddress.HASSTATE) as int) as AggResult1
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a note containing the user's account e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model identity); it was ignored for the translation, apart from naming the model in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 only.",
    "The foreign-key columns (ADDRESS.ISINDEXTO, ADDRESS.POSTALADDRESS, PERSON.PERSONID) are mapped as plain scalar properties, as in the Dapper classes, and not as many-to-one associations, so the property names and types of the input are kept.",
    "Because the entities have no mapped associations, the four INNER JOINs are written as an HQL theta join (comma-separated from clause with the join conditions in the where clause); this is equivalent to the inner joins of the source and returns the same single aggregate row.",
    "T-SQL COUNT returns INT, while HQL count() returns Int64; the count is wrapped in cast(... as int) so that AggResult1 comes back as Int32 like in the source. The value is the same either way.",
    "The query has a single select item, so NHibernate returns each row as the scalar value itself (not wrapped in an object[]); the caller is assumed to handle a one-field projection.",
    "The literals 'Luis' and 'Statz' are kept inline as in the source, since the source query has no parameters.",
    "All primary keys are mapped with the generator 'assigned', since the tables have no identity columns; the translation only reads.",
    "The schema placeholder {{schema}} is written once on the hibernate-mapping root element (schema attribute) and thereby applies to every mapped table; table and column names are unquoted because none is a T-SQL reserved word.",
    "The query class is named Fiben82Query because a C# class cannot contain a method with its own name; the method keeps the name Fiben82.",
    "DATETIME2(6) is mapped with the NHibernate type DateTime (datetime2 under the MsSql2012 dialect)."
  ]
}
```