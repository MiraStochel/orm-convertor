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

FILE: ADDRESS.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE hibernate-mapping PUBLIC
    "-//Hibernate/Hibernate Mapping DTD 3.0//EN"
    "http://www.hibernate.org/dtd/hibernate-mapping-3.0.dtd">
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.ADDRESS" table="ADDRESS" schema="{{schema}}">
    <id name="ADDRESSID" column="ADDRESSID" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="ISINDEXTO" column="ISINDEXTO" type="Int64" />
    <property name="POSTALADDRESS" column="POSTALADDRESS" type="Int64" />
    <property name="VIRTUALADDRESS" column="VIRTUALADDRESS" type="Int64" />
  </class>
</hibernate-mapping>
```

FILE: AUTONOMOUSAGENT.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE hibernate-mapping PUBLIC
    "-//Hibernate/Hibernate Mapping DTD 3.0//EN"
    "http://www.hibernate.org/dtd/hibernate-mapping-3.0.dtd">
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Fiben.AUTONOMOUSAGENT" table="AUTONOMOUSAGENT" schema="{{schema}}">
    <id name="AUTONOMOUSAGENTID" column="AUTONOMOUSAGENTID" type="Int64">
      <generator class="assigned" />
    </id>
  </class>
</hibernate-mapping>
```

FILE: PERSON.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE hibernate-mapping PUBLIC
    "-//Hibernate/Hibernate Mapping DTD 3.0//EN"
    "http://www.hibernate.org/dtd/hibernate-mapping-3.0.dtd">
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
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
</hibernate-mapping>
```

FILE: POSTALADDRESS.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!DOCTYPE hibernate-mapping PUBLIC
    "-//Hibernate/Hibernate Mapping DTD 3.0//EN"
    "http://www.hibernate.org/dtd/hibernate-mapping-3.0.dtd">
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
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
        return session.CreateQuery(
            """
            select count(oPostalAddress.HASSTATE) as AggResult1
            from Fiben.POSTALADDRESS oPostalAddress, Fiben.ADDRESS Address1, Fiben.AUTONOMOUSAGENT AutonomousAgent1, Fiben.PERSON oPerson
            where oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS
              and Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID
              and AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID
              and oPerson.HASFIRSTNAME = 'Luis'
              and oPerson.HASLASTNAME = 'Statz'
            """);
    }
}
```

FILE: Fiben82.hql | HqlQuery
```hql
select count(oPostalAddress.HASSTATE) as AggResult1
from Fiben.POSTALADDRESS oPostalAddress, Fiben.ADDRESS Address1, Fiben.AUTONOMOUSAGENT AutonomousAgent1, Fiben.PERSON oPerson
where oPostalAddress.POSTALADDRESSID = Address1.POSTALADDRESS
  and Address1.ISINDEXTO = AutonomousAgent1.AUTONOMOUSAGENTID
  and AutonomousAgent1.AUTONOMOUSAGENTID = oPerson.PERSONID
  and oPerson.HASFIRSTNAME = 'Luis'
  and oPerson.HASLASTNAME = 'Statz'
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Foreign-key columns are mapped as ordinary scalar properties, without NHibernate associations; the source query's inner joins are expressed as equivalent HQL theta joins.",
    "Primary-key generators are assigned because the tables already exist and the translated code performs no inserts.",
    "The HQL aggregate is aliased as AggResult1 to match the source projection name.",
    "The placeholder {{schema}} is retained literally in every table mapping for replacement before compilation."
  ]
}
```