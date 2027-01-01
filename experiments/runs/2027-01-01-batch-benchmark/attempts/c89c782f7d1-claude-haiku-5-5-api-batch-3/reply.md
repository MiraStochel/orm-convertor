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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="Fiben.ADDRESS" table="ADDRESS" schema="{{schema}}">
    <id name="ADDRESSID" column="ADDRESSID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISINDEXTO" column="ISINDEXTO" type="Int64" not-null="false" />
    <property name="POSTALADDRESS" column="POSTALADDRESS" type="Int64" not-null="false" />
    <property name="VIRTUALADDRESS" column="VIRTUALADDRESS" type="Int64" not-null="false" />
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
    <property name="HASPLACEOFBIRTH" column="HASPLACEOFBIRTH" type="Int64" not-null="false" />
    <property name="HASCITIZENSHIP" column="HASCITIZENSHIP" type="Int64" not-null="false" />
    <property name="HASGENDER" type="String">
      <column name="HASGENDER" length="1024" not-null="false" />
    </property>
    <property name="HASDATEOFBIRTH" type="DateTime">
      <column name="HASDATEOFBIRTH" sql-type="datetime2(6)" not-null="false" />
    </property>
    <property name="HASPERSONNAME" type="String">
      <column name="HASPERSONNAME" length="1024" not-null="false" />
    </property>
    <property name="HASLASTNAME" type="String">
      <column name="HASLASTNAME" length="1024" not-null="false" />
    </property>
    <property name="HASFIRSTNAME" type="String">
      <column name="HASFIRSTNAME" length="1024" not-null="false" />
    </property>
    <property name="HASMIDDLENAMEORINITIAL" type="String">
      <column name="HASMIDDLENAMEORINITIAL" length="1024" not-null="false" />
    </property>
  </class>

  <class name="Fiben.POSTALADDRESS" table="POSTALADDRESS" schema="{{schema}}">
    <id name="POSTALADDRESSID" column="POSTALADDRESSID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="HASCOUNTRY" column="HASCOUNTRY" type="Int64" not-null="false" />
    <property name="HASADDRESSLINE1" type="String">
      <column name="HASADDRESSLINE1" length="1024" not-null="false" />
    </property>
    <property name="HASADDRESSLINE2" type="String">
      <column name="HASADDRESSLINE2" length="1024" not-null="false" />
    </property>
    <property name="HASCITY" type="String">
      <column name="HASCITY" length="1024" not-null="false" />
    </property>
    <property name="HASPOSTALCODE" type="String">
      <column name="HASPOSTALCODE" length="1024" not-null="false" />
    </property>
    <property name="HASSTATE" type="String">
      <column name="HASSTATE" length="1024" not-null="false" />
    </property>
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
        const string hql = @"select count(oPostalAddress.HASSTATE) as AggResult1
from POSTALADDRESS oPostalAddress, ADDRESS Address1, AUTONOMOUSAGENT AutonomousAgent1, PERSON oPerson
where oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS
  and Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID
  and AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID
  and oPerson.HASFIRSTNAME = 'Luis'
  and oPerson.HASLASTNAME = 'Statz'";

        return session.CreateQuery(hql);
    }
}
```

FILE: Fiben82.hql | HqlQuery
```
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
  "model": "Claude, an Anthropic model (exact name and version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes map each table with scalar properties only; the foreign-key columns (ISINDEXTO, POSTALADDRESS, PERSONID) stay scalar properties because the input classes have no navigation properties. The foreign keys are not mapped as associations or inheritance.",
    "One mapping document, Fiben.hbm.xml, holds all four classes. Ids use the assigned generator, since the input gives no generation strategy. Class names are fully qualified (Fiben.X) and the root element has no assembly attribute.",
    "Nullable columns map to not-null=false. NVARCHAR(1024) columns map to String with length 1024. DATETIME2(6) maps to DateTime with sql-type datetime2(6), which is informational only.",
    "Fiben82.sql was translated to HQL. The source's ON joins become theta-style joins in the from clause with their conditions moved to the where clause. This is an inner join with the same rows. Entity names resolve through auto-import, and no schema prefix is written in HQL because the mapping carries the schema.",
    "The string literals 'Luis' and 'Statz' stay inline in the HQL, as in the source, so the method takes only the session. The comparison follows the column collation Latin1_General_100_BIN2 (binary, case-sensitive) exactly as in the source.",
    "The select clause keeps the alias 'as AggResult1' on the count. I assumed NHibernate's HQL grammar accepts the select alias and ignores it.",
    "The query yields one row with one value. NHibernate returns a single-expression select as a scalar, not as a one-element array. The caller must read the value as a scalar, or the translation must be changed to a multi-expression select to get arrays.",
    "The HQL text appears both as the HqlQuery file and as a const string inside the C# query file, because the C# file must be self-contained and may not read a file. The static class is named Fiben82Query, since a member cannot share the name of its enclosing type.",
    "The LINQ form was not used, because the query result is a count, not a list of entities, and IQueryable<TEntity> cannot carry it. No SqlQuery file was written, since the query is not native SQL.",
    "The DateTime property and the PERSON-to-AUTONOMOUSAGENT foreign key need no further mapping for the given query. The classes and mapping were kept as close to the input as the rules allow."
  ]
}
```