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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="Fiben"
                   auto-import="true">

  <class name="ADDRESS" table="ADDRESS" schema="{{schema}}">
    <id name="ADDRESSID" column="ADDRESSID">
      <generator class="assigned" />
    </id>
    <property name="ISINDEXTO" column="ISINDEXTO" not-null="false" />
    <property name="POSTALADDRESS" column="POSTALADDRESS" not-null="false" />
    <property name="VIRTUALADDRESS" column="VIRTUALADDRESS" not-null="false" />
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
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" not-null="false" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" not-null="false" />
    <property name="HASGENDER" column="HASGENDER" not-null="false" length="1024" />
    <property name="HASDATEOFBIRTH" column="HASDATEOFBIRTH" not-null="false" />
    <property name="HASPERSONNAME" column="HASPERSONNAME" not-null="false" length="1024" />
    <property name="HASLASTNAME" column="HASLASTNAME" not-null="false" length="1024" />
    <property name="HASFIRSTNAME" column="HASFIRSTNAME" not-null="false" length="1024" />
    <property name="HASMIDDLENAMEORINITIAL" column="HASMIDDLENAMEORINITIAL" not-null="false" length="1024" />
  </class>

  <class name="POSTALADDRESS" table="POSTALADDRESS" schema="{{schema}}">
    <id name="POSTALADDRESSID" column="POSTALADDRESSID">
      <generator class="assigned" />
    </id>
    <property name="HASCOUNTRY" column="HASCOUNTRY" not-null="false" />
    <property name="HASADDRESSLINE1" column="HASADDRESSLINE1" not-null="false" length="1024" />
    <property name="HASADDRESSLINE2" column="HASADDRESSLINE2" not-null="false" length="1024" />
    <property name="HASCITY" column="HASCITY" not-null="false" length="1024" />
    <property name="HASPOSTALCODE" column="HASPOSTALCODE" not-null="false" length="1024" />
    <property name="HASSTATE" column="HASSTATE" not-null="false" length="1024" />
  </class>

</hibernate-mapping>
```

FILE: Fiben82.cs | CSharpQuery
```csharp
using NHibernate;

namespace Fiben;

public static class Fiben82
{
    public static IQuery Fiben82(ISession session)
    {
        const string hql =
            "select count(oPostalAddress.HASSTATE) " +
            "from Fiben.POSTALADDRESS oPostalAddress, " +
            "Fiben.ADDRESS Address1, " +
            "Fiben.AUTONOMOUSAGENT AutonomousAgent1, " +
            "Fiben.PERSON oPerson " +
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
```
select count(oPostalAddress.HASSTATE)
from Fiben.POSTALADDRESS oPostalAddress,
     Fiben.ADDRESS Address1,
     Fiben.AUTONOMOUSAGENT AutonomousAgent1,
     Fiben.PERSON oPerson
where oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS
  and Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID
  and AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID
  and oPerson.HASFIRSTNAME = 'Luis'
  and oPerson.HASLASTNAME = 'Statz'
```

REPORT:

```json
{
  "model": "Claude (Anthropic), Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The single source query Fiben82 was translated as HQL (not LINQ, not native SQL), because its projection is read back as a positional array row; no SqlQuery file is therefore supplied.",
    "The query container class is named Fiben82 (after the source query) and holds the single public static method Fiben82(ISession session), returning session.CreateQuery(hql); the source query has no parameters, so the literals 'Luis' and 'Statz' are kept inline and the method takes no argument beyond the session.",
    "The three INNER JOINs of the source SQL are reproduced as HQL implicit (comma) joins whose join conditions sit in the WHERE clause; no association (many-to-one) mappings were added, because the entity property names and types of the input had to be preserved, and the join conditions of the source are exactly the equality predicates given.",
    "count(oPostalAddress.HASSTATE) keeps SQL COUNT semantics: NULL HASSTATE values are not counted, duplicate join rows are counted (no DISTINCT).",
    "The mapping root carries namespace=\"Fiben\" and no assembly attribute; the HQL refers to the entities by their fully qualified names Fiben.POSTALADDRESS, Fiben.ADDRESS, Fiben.AUTONOMOUSAGENT, Fiben.PERSON.",
    "The schema {{schema}} is written in the schema attribute of every mapped class; nothing is created, altered or dropped by the translation.",
    "Every class uses the assigned identifier generator (read-only translation, no identifier generation is exercised) and NHibernate infers the property types from the CLR members (long -> Int64, long? -> nullable Int64, string? -> String, DateTime? -> DateTime, so DATETIME2(6) is read as DateTime).",
    "Collation: comparing the Latin1_General_100_BIN2 columns HASFIRSTNAME/HASLASTNAME with the inline literals resolves to the column collation in SQL Server, exactly as in the source T-SQL, so the comparison stays binary/case-sensitive.",
    "Entity properties are declared public virtual (both accessors) and no attributes are placed on the entity members; the query, entity and mapping files share the input namespace Fiben."
  ]
}
```