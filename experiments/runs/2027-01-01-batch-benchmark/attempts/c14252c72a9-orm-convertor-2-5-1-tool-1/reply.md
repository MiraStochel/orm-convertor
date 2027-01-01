FILE: Person_hasInterest_Tag.cs | CSharpEntity
```csharp
using System;

namespace LdbcSnb;

[Serializable]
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

        if (obj is not Person_hasInterest_Tag other)
        {
            return false;
        }

        return Equals(PersonId, other.PersonId)
            && Equals(TagId, other.TagId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PersonId, TagId);
    }

}
```

FILE: Person_hasInterest_Tag.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Person_hasInterest_Tag" table="Person_hasInterest_Tag" schema="{{schema}}">
        <composite-id>
            <key-property name="PersonId" column="PersonId" type="Int64" />
            <key-property name="TagId" column="TagId" type="Int64" />
        </composite-id>
    </class>
</hibernate-mapping>
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System;

namespace LdbcSnb;

[Serializable]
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

        if (obj is not Person_knows_Person other)
        {
            return false;
        }

        return Equals(Person1Id, other.Person1Id)
            && Equals(Person2Id, other.Person2Id);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Person1Id, Person2Id);
    }

}
```

FILE: Person_knows_Person.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Person_knows_Person" table="Person_knows_Person" schema="{{schema}}">
        <composite-id>
            <key-property name="Person1Id" column="Person1Id" type="Int64" />
            <key-property name="Person2Id" column="Person2Id" type="Int64" />
        </composite-id>
        <property name="CreationDate" not-null="true" type="DateTime" precision="3" />
    </class>
</hibernate-mapping>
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
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">
    <class name="Tag" table="Tag" schema="{{schema}}">
        <id name="Id" column="Id" type="Int64">
            <generator class="assigned" />
        </id>
        <property name="Name" not-null="true" type="String" length="256" />
        <property name="Url" not-null="true" type="String" length="256" />
        <property name="TypeTagClassId" not-null="true" type="Int64" />
    </class>
</hibernate-mapping>
```

FILE: LdbcBi18Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace LdbcSnb;

public static class LdbcBi18Query
{
public static IQuery LdbcBi18(ISession session, string tag)
{
    return session.CreateQuery(
        """
        select k1.Person1Id as Person1Id, k2.Person2Id as Person2Id, count(distinct k1.Person2Id) as MutualFriendCount
        from Tag t
            inner join Person_hasInterest_Tag i1 with i1.TagId = t.Id
            inner join Person_knows_Person k1 with k1.Person1Id = i1.PersonId
            inner join Person_knows_Person k2 with k2.Person1Id = k1.Person2Id
            inner join Person_hasInterest_Tag i2 with i2.PersonId = k2.Person2Id and i2.TagId = t.Id
        where t.Name = :tag and k2.Person2Id <> k1.Person1Id and not (exists (select k3.Person2Id from Person_knows_Person k3 where k3.Person1Id = k1.Person1Id and k3.Person2Id = k2.Person2Id))
        group by k1.Person1Id, k2.Person2Id
        order by MutualFriendCount desc, k1.Person1Id asc, k2.Person2Id asc
        """)
        .SetParameter("tag", tag)
        .SetMaxResults(20);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select k1.Person1Id as Person1Id, k2.Person2Id as Person2Id, count(distinct k1.Person2Id) as MutualFriendCount
from Tag t
    inner join Person_hasInterest_Tag i1 with i1.TagId = t.Id
    inner join Person_knows_Person k1 with k1.Person1Id = i1.PersonId
    inner join Person_knows_Person k2 with k2.Person1Id = k1.Person2Id
    inner join Person_hasInterest_Tag i2 with i2.PersonId = k2.Person2Id and i2.TagId = t.Id
where t.Name = :tag and k2.Person2Id <> k1.Person1Id and not (exists (select k3.Person2Id from Person_knows_Person k3 where k3.Person1Id = k1.Person1Id and k3.Person2Id = k2.Person2Id))
group by k1.Person1Id, k2.Person2Id
order by MutualFriendCount desc, k1.Person1Id asc, k2.Person2Id asc
```

FILE: LdbcBi18LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace LdbcSnb;

public static class LdbcBi18LinqQuery
{
public static IQueryable LdbcBi18(ISession session, string tag)
{
    return session.Query<Tag>()
        .Join(session.Query<Person_hasInterest_Tag>(), t => t.Id, i1 => i1.TagId, (t, i1) => new { t, i1 })
        .Join(session.Query<Person_knows_Person>(), row => row.i1.PersonId, k1 => k1.Person1Id, (row, k1) => new { row.t, row.i1, k1 })
        .Join(session.Query<Person_knows_Person>(), row => row.k1.Person2Id, k2 => k2.Person1Id, (row, k2) => new { row.t, row.i1, row.k1, k2 })
        .Join(session.Query<Person_hasInterest_Tag>(), row => new { PersonId = row.k2.Person2Id, TagId = row.t.Id }, i2 => new { PersonId = i2.PersonId, TagId = i2.TagId }, (row, i2) => new { row.t, row.i1, row.k1, row.k2, i2 })
        .Where(row => row.t.Name == tag && row.k2.Person2Id != row.k1.Person1Id && !(session.Query<Person_knows_Person>().Where(k3 => k3.Person1Id == row.k1.Person1Id && k3.Person2Id == row.k2.Person2Id).Any()))
        .GroupBy(row => new { row.k1.Person1Id, row.k2.Person2Id })
        .Select(g => new { Person1Id = g.Key.Person1Id, Person2Id = g.Key.Person2Id, MutualFriendCount = g.Select(row => row.k1.Person2Id).Distinct().Count() })
        .OrderByDescending(p => p.MutualFriendCount)
        .ThenBy(p => p.Person1Id)
        .ThenBy(p => p.Person2Id)
        .Take(20);
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Person_hasInterest_Tag): Table name 'Person_hasInterest_Tag' supplied by the database catalog.",
    "Supplied (Person_hasInterest_Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_hasInterest_Tag.PersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Person_hasInterest_Tag'.",
    "Supplied (Person_hasInterest_Tag.PersonId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_hasInterest_Tag'.",
    "Supplied (Person_hasInterest_Tag.TagId): Database type BigInt supplied by the database catalog from '{{schema}}.Person_hasInterest_Tag'.",
    "Supplied (Person_hasInterest_Tag.TagId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_hasInterest_Tag'.",
    "Supplied (Person_hasInterest_Tag): Primary key (PersonId, TagId) supplied by the database catalog from '{{schema}}.Person_hasInterest_Tag'.",
    "Supplied (Person_knows_Person): Table name 'Person_knows_Person' supplied by the database catalog.",
    "Supplied (Person_knows_Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_knows_Person.Person1Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person1Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person): Primary key (Person1Id, Person2Id) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Tag): Table name 'Tag' supplied by the database catalog.",
    "Supplied (Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Tag.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Length 256 supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Length 256 supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TypeTagClassId): Database type BigInt supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TypeTagClassId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag): Primary key (Id) supplied by the database catalog from '{{schema}}.Tag'.",
    "Incompleteness (Person_hasInterest_Tag): The catalog states the foreign key FK_Person_hasInterest_Tag_Tag towards 'Tag', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```
