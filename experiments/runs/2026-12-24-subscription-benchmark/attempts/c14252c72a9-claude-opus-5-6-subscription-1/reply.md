FILE: Person_hasInterest_Tag.cs | CSharpEntity
```csharp
namespace LdbcSnb;

public class Person_hasInterest_Tag
{
    public virtual long PersonId { get; set; }

    public virtual long TagId { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is Person_hasInterest_Tag other
            && PersonId == other.PersonId
            && TagId == other.TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PersonId, TagId);
    }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is Person_knows_Person other
            && Person1Id == other.Person1Id
            && Person2Id == other.Person2Id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Person1Id, Person2Id);
    }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">

  <class name="Person_hasInterest_Tag" table="Person_hasInterest_Tag" schema="{{schema}}">
    <composite-id>
      <key-property name="PersonId" column="PersonId" type="Int64" />
      <key-property name="TagId" column="TagId" type="Int64" />
    </composite-id>
  </class>

  <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
    <composite-id>
      <key-property name="Person1Id" column="Person1Id" type="Int64" />
      <key-property name="Person2Id" column="Person2Id" type="Int64" />
    </composite-id>
    <property name="CreationDate" column="CreationDate" type="DateTime" not-null="true" />
  </class>

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: LdbcBi18.cs | CSharpQuery
```csharp
using NHibernate;

namespace LdbcSnb;

public static class LdbcBi18Query
{
    private const string Hql = """
        select k1.Person1Id as Person1Id, k2.Person2Id as Person2Id, count(distinct k1.Person2Id) as MutualFriendCount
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

    public static IQuery LdbcBi18(ISession session, string tag)
    {
        return session.CreateQuery(Hql)
            .SetString("tag", tag)
            .SetMaxResults(20);
    }
}
```

FILE: LdbcBi18.hql | HqlQuery
```sql
select k1.Person1Id as Person1Id, k2.Person2Id as Person2Id, count(distinct k1.Person2Id) as MutualFriendCount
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder from Claude Code containing the user's e-mail address; ignored for the translation",
    "A system prompt with environment information (agent identity, working directory, platform, shell, operating system, model name, current date, output-speed figure and general handling notes); used only to name the model in this report"
  ],
  "assumptions": [
    "TOP (20) has no HQL keyword, so it is expressed as SetMaxResults(20) in the query method; the .hql file therefore does not show the row limit. The ORDER BY is a total order over the groups, so the same 20 rows are selected.",
    "The inner joins are written as a comma-separated from clause with the join conditions in the where clause, which is equivalent to the INNER JOINs of the source.",
    "count(distinct ...) is returned by NHibernate as Int64, whereas COUNT in the source SQL returns INT; the caller is assumed to compare the numeric values.",
    "The order by clause repeats the count(distinct ...) expression instead of referring to the alias MutualFriendCount; the ordering is the same.",
    "The two link tables are mapped with composite-id over their primary key columns, and their classes override Equals and GetHashCode as NHibernate requires for composite identifiers.",
    "No associations are mapped, because the source classes hold only scalar key values.",
    "Tag.Id is mapped with the generator 'assigned', because the column is not an identity column.",
    "The static class is named LdbcBi18Query, because a C# method cannot have the same name as its enclosing class; the method keeps the name LdbcBi18.",
    "The parameter tag is not null and is bound as an NVARCHAR string; the comparison uses the BIN2 collation of the column Tag.Name, as in the source.",
    "The translation was not compiled or run."
  ]
}
```