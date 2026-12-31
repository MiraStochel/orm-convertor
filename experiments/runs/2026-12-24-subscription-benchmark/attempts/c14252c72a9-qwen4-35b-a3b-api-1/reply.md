FILE: Person_hasInterest_Tag.cs | CSharpEntity

```csharp
namespace LdbcSnb;

public class Person_hasInterest_Tag
{
    public virtual long PersonId { get; set; }

    public virtual long TagId { get; set; }
}
```

FILE: Person_knows_Person.cs | CSharpEntity

```csharp
namespace LdbcSnb;

public class Person_knows_Person
{
    public virtual long Person1Id { get; set; }

    public virtual long Person2Id { get; set; }

    public virtual DateTime CreationDate { get; set; }
}
```

FILE: Tag.cs | CSharpEntity

```csharp
namespace LdbcSnb;

public class Tag
{
    public virtual long Id { get; set; }

    public virtual string Name { get; set; } = "";

    public virtual string Url { get; set; } = "";

    public virtual long TypeTagClassId { get; set; }
}
```

FILE: Tag.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>

<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="LdbcSnb.Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: Person_hasInterest_Tag.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>

<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="LdbcSnb.Person_hasInterest_Tag" table="Person_hasInterest_Tag" schema="{{schema}}">
    <id name="PersonId" column="PersonId" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="TagId" column="TagId" type="Int64" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: Person_knows_Person.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>

<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="LdbcSnb.Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <id name="Person1Id" column="Person1Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Person2Id" column="Person2Id" type="Int64" not-null="true" />
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: LdbcBi18.cs | CSharpQuery

```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi18Query
{
    private const string LdbcBi18Sql = @"SELECT TOP (20) k1.Person1Id AS Person1Id, k2.Person2Id AS Person2Id, COUNT(DISTINCT k1.Person2Id) AS MutualFriendCount
FROM {{schema}}.Tag AS t
JOIN {{schema}}.Person_hasInterest_Tag AS i1 ON i1.TagId = t.Id
JOIN {{schema}}.Person_knows_Person AS k1 ON k1.Person1Id = i1.PersonId
JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
JOIN {{schema}}.Person_hasInterest_Tag AS i2 ON i2.PersonId = k2.Person2Id AND i2.TagId = t.Id
WHERE t.Name = @tag
  AND k2.Person2Id <> k1.Person1Id
  AND NOT EXISTS (
      SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k3
      WHERE k3.Person1Id = k1.Person1Id AND k3.Person2Id = k2.Person2Id)
GROUP BY k1.Person1Id, k2.Person2Id
ORDER BY MutualFriendCount DESC, k1.Person1Id ASC, k2.Person2Id ASC";

    public static IQuery LdbcBi18(ISession session, string tag)
    {
        var query = session.CreateSQLQuery(LdbcBi18Sql);
        query.SetString("tag", tag);
        return query;
    }
}
```

FILE: LdbcBi18.sql | SqlQuery

```sql
SELECT TOP (20) k1.Person1Id AS Person1Id, k2.Person2Id AS Person2Id, COUNT(DISTINCT k1.Person2Id) AS MutualFriendCount
FROM {{schema}}.Tag AS t
JOIN {{schema}}.Person_hasInterest_Tag AS i1 ON i1.TagId = t.Id
JOIN {{schema}}.Person_knows_Person AS k1 ON k1.Person1Id = i1.PersonId
JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
JOIN {{schema}}.Person_hasInterest_Tag AS i2 ON i2.PersonId = k2.Person2Id AND i2.TagId = t.Id
WHERE t.Name = @tag
  AND k2.Person2Id <> k1.Person1Id
  AND NOT EXISTS (
      SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k3
      WHERE k3.Person1Id = k1.Person1Id AND k3.Person2Id = k2.Person2Id)
GROUP BY k1.Person1Id, k2.Person2Id
ORDER BY MutualFriendCount DESC, k1.Person1Id ASC, k2.Person2Id ASC
```

REPORT:

```json
{
  "model": "Claude Opus 4 (as served through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the translated code is the namespace of the input, LdbcSnb, not the illustrative 'Shop' of the instructions.",
    "LdbcBi18 is translated as a native SQL query (session.CreateSQLQuery) with the T-SQL statement copied verbatim from the input (only {{schema}} placeholders and the @tag parameter). HQL/LINQ cannot express TOP (20) together with ORDER BY on COUNT(DISTINCT ...), and a native statement guarantees the very same row set and the very same CLR column types (bigint, bigint, int) as the source query. The method returns the IQuery returned by CreateSQLQuery (ISQLQuery derives from IQuery) with the parameter set and without calling List(); each row comes back as an array of the three selected fields in the order Person1Id, Person2Id, MutualFriendCount.",
    "The parameter is bound with query.SetString(\"tag\", tag); the '@' in the SQL text is the driver's name prefix added by NHibernate (MicrosoftDataSqlClientDriver), so the placeholder '@tag' and the parameter name 'tag' match.",
    "The container class of the query method is not named by the input or by the instructions, so it is called LdbcBi18Query; the method keeps the input's query name LdbcBi18 and its parameter name tag.",
    "NHibernate requires an identifier mapping for every mapped class, but Person_hasInterest_Tag and Person_knows_Person have composite primary keys and the input entity classes carry no key property. Rather than invent an extra key class or an extra property (which the instructions forbid), the first column of each primary key is mapped as <id> with the 'assigned' generator and the remaining key column as an ordinary property. Every column of every table is still mapped, no schema is created or validated, and no entity is loaded by key (the only query is native SQL), so the returned rows are unaffected. Tag maps its real primary key Id as <id>.",
    "Class names in the mapping documents are written fully qualified (LdbcSnb.Tag, ...) on the assumption that the caller registers the assembly holding the entity classes; no assembly attribute is written, as required.",
    "Column and property types are given explicitly (Int64, String length 256, DateTime) to match the DDL: BIGINT, NVARCHAR(256), DATETIME2(3). The binary collation of Tag.Name/Tag.Url needs no mapping, because the comparison t.Name = @tag is sent to the database unchanged.",
    "The .sql file repeats the statement that is embedded in LdbcBi18.cs; the two texts are identical."
  ]
}
```