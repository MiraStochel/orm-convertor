FILE: Person_hasInterest_Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Person_hasInterest_Tag
{
    public virtual long PersonId { get; set; }

    public virtual long TagId { get; set; }

    public override bool Equals(object? obj) =>
        obj is Person_hasInterest_Tag other
        && PersonId == other.PersonId
        && TagId == other.TagId;

    public override int GetHashCode() => HashCode.Combine(PersonId, TagId);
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

    public override bool Equals(object? obj) =>
        obj is Person_knows_Person other
        && Person1Id == other.Person1Id
        && Person2Id == other.Person2Id;

    public override int GetHashCode() => HashCode.Combine(Person1Id, Person2Id);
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

FILE: LdbcSnb.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="LdbcSnb.Person_hasInterest_Tag" table="Person_hasInterest_Tag" schema="{{schema}}">
    <composite-id>
      <key-property name="PersonId" column="PersonId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
  </class>

  <class name="LdbcSnb.Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" />
      <key-property name="Person2Id" column="Person2Id" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" not-null="true" />
  </class>

  <class name="LdbcSnb.Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" length="256" not-null="true" />
    <property name="Url" column="Url" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LdbcBi18.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi18Query
{
    public static IQuery LdbcBi18(ISession session, string tag)
    {
        const string hql = """
            select k1.Person1Id, k2.Person2Id, count(distinct k1.Person2Id)
            from Tag t, Person_hasInterest_Tag i1, Person_knows_Person k1, Person_knows_Person k2, Person_hasInterest_Tag i2
            where i1.TagId = t.Id
              and k1.Person1Id = i1.PersonId
              and k2.Person1Id = k1.Person2Id
              and i2.PersonId = k2.Person2Id
              and i2.TagId = t.Id
              and t.Name = :tag
              and k2.Person2Id <> k1.Person1Id
              and not exists (
                  select k3.Person2Id from Person_knows_Person k3
                  where k3.Person1Id = k1.Person1Id and k3.Person2Id = k2.Person2Id)
            group by k1.Person1Id, k2.Person2Id
            order by count(distinct k1.Person2Id) desc, k1.Person1Id asc, k2.Person2Id asc
            """;

        return session.CreateQuery(hql)
            .SetParameter("tag", tag)
            .SetMaxResults(20);
    }
}
```

FILE: LdbcBi18.hql | HqlQuery
```
select k1.Person1Id, k2.Person2Id, count(distinct k1.Person2Id)
from Tag t, Person_hasInterest_Tag i1, Person_knows_Person k1, Person_knows_Person k2, Person_hasInterest_Tag i2
where i1.TagId = t.Id
  and k1.Person1Id = i1.PersonId
  and k2.Person1Id = k1.Person2Id
  and i2.PersonId = k2.Person2Id
  and i2.TagId = t.Id
  and t.Name = :tag
  and k2.Person2Id <> k1.Person1Id
  and not exists (
      select k3.Person2Id from Person_knows_Person k3
      where k3.Person1Id = k1.Person1Id and k3.Person2Id = k2.Person2Id)
group by k1.Person1Id, k2.Person2Id
order by count(distinct k1.Person2Id) desc, k1.Person1Id asc, k2.Person2Id asc
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity namespace is LdbcSnb, the namespace of the input, so the query files also use namespace LdbcSnb.",
    "The three tables are mapped to entities with the same names. Each table uses its own schema {{schema}} in the class element; no associations are mapped, so the query uses theta-style joins in HQL.",
    "Person_knows_Person and Person_hasInterest_Tag have composite primary keys. They are mapped with composite-id and key-property children and no class attribute, so the entity class itself acts as the identifier. Equals and GetHashCode are overridden on these two classes so identity works. The query only returns scalar projections, so entity identity does not affect the results.",
    "Tag.Id uses the assigned generator, because the input defines no identity or sequence for the key.",
    "Column lengths of 256 are taken from NVARCHAR(256) for Tag.Name and Tag.Url. The collation stays the column's own collation (Latin1_General_100_BIN2), which the database applies to the comparison with the parameter.",
    "CreationDate maps with NHibernate's default DateTime type. The query never selects it, so the datetime versus datetime2(3) mapping does not affect the results.",
    "The query is written in HQL, not as native SQL, so no SqlQuery file is included. The TOP (20) becomes SetMaxResults(20), which the MsSql2012 dialect renders as OFFSET 0 ROWS FETCH NEXT 20 ROWS ONLY after the ORDER BY.",
    "The ORDER BY uses the aggregate expression count(distinct k1.Person2Id) in place of the select alias MutualFriendCount, because HQL ordering on select aliases is not relied upon.",
    "The NOT EXISTS subquery and the self-joins are written as HQL theta joins with correlated references to outer aliases. Inner-join semantics are the same as the source JOIN ... ON clauses.",
    "The entity names in HQL use the short class names, relying on NHibernate's default auto-import.",
    "The C# query class is named LdbcBi18Query rather than LdbcBi18, because a member may not have the same name as its enclosing type (CS0542). The public static method is LdbcBi18, as required.",
    "The method embeds the HQL as a raw string constant and also ships it as LdbcBi18.hql; the two texts are identical.",
    "The string parameter tag is passed with SetParameter, so NHibernate infers its type as string (NVARCHAR).",
    "The mapping document has one file, LdbcSnb.hbm.xml, holding all three classes. Its root element has no assembly attribute, as required."
  ]
}
```