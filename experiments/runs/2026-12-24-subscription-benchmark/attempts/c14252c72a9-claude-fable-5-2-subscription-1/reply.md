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

FILE: Person_hasInterest_Tag.cs | CSharpEntity
```csharp
using System;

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

        if (obj is not Person_hasInterest_Tag other)
        {
            return false;
        }

        return PersonId == other.PersonId && TagId == other.TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PersonId, TagId);
    }
}
```

FILE: Person_knows_Person.cs | CSharpEntity
```csharp
using System;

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

        if (obj is not Person_knows_Person other)
        {
            return false;
        }

        return Person1Id == other.Person1Id && Person2Id == other.Person2Id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Person1Id, Person2Id);
    }
}
```

FILE: LdbcSnb.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="LdbcSnb">

  <class name="Tag" table="Tag" schema="{{schema}}">
    <id name="Id" column="Id" type="Int64">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="256" not-null="true" />
    <property name="Url" column="Url" type="String" length="256" not-null="true" />
    <property name="TypeTagClassId" column="TypeTagClassId" type="Int64" not-null="true" />
  </class>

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
        const string hql =
            "select k1.Person1Id, k2.Person2Id, count(distinct k1.Person2Id) " +
            "from Tag t, Person_hasInterest_Tag i1, Person_knows_Person k1, Person_knows_Person k2, Person_hasInterest_Tag i2 " +
            "where i1.TagId = t.Id " +
            "and k1.Person1Id = i1.PersonId " +
            "and k2.Person1Id = k1.Person2Id " +
            "and i2.PersonId = k2.Person2Id " +
            "and i2.TagId = t.Id " +
            "and t.Name = :tag " +
            "and k2.Person2Id <> k1.Person1Id " +
            "and not exists (" +
            "select k3.Person2Id from Person_knows_Person k3 " +
            "where k3.Person1Id = k1.Person1Id and k3.Person2Id = k2.Person2Id) " +
            "group by k1.Person1Id, k2.Person2Id " +
            "order by count(distinct k1.Person2Id) desc, k1.Person1Id asc, k2.Person2Id asc " +
            "take 20";

        return session.CreateQuery(hql).SetString("tag", tag);
    }
}
```

FILE: LdbcBi18.hql | HqlQuery
```hql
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
take 20
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt (agent identity, model name, working directory, platform, shell, OS version, current date). It was used only to name the model in this report and otherwise ignored.",
    "The interface attached an account context block containing the user's email address. It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "The two link tables have composite primary keys, so they are mapped with an embedded <composite-id> (key properties directly on the entity), and the entity classes override Equals and GetHashCode as NHibernate expects for such identifiers.",
    "No associations are mapped, so the five inner joins of the source are written as a theta-style HQL join (comma-separated from clause with the join conditions in the where clause). This is equivalent to the INNER JOINs of the source.",
    "TOP (20) is expressed with the HQL clause 'take 20', which MsSql2012Dialect renders as OFFSET 0 ROWS FETCH FIRST 20 ROWS ONLY. The order by is total over the group keys, so the same 20 rows are returned.",
    "The order by repeats the aggregate count(distinct k1.Person2Id) instead of referring to the select alias; the result is the same.",
    "The select clause carries no aliases; each row is an object[] in the order Person1Id, Person2Id, MutualFriendCount.",
    "MutualFriendCount comes back as Int64 (HQL count) while T-SQL COUNT returns int through Dapper. The comparison is assumed to be by numeric value.",
    "The parameter 'tag' is bound with SetString (nvarchar(4000)), as Dapper binds a .NET string, so the comparison with Tag.Name uses the column's Latin1_General_100_BIN2 collation as in the source.",
    "The schema placeholder {{schema}} is written unquoted in the schema attribute of every class mapping, as the source SQL writes it unquoted.",
    "The query class is named LdbcBi18Query because a C# class cannot contain a method with its own name; the method keeps the name LdbcBi18.",
    "The entity files with DateTime or HashCode carry 'using System;' explicitly in case the implicit usings do not apply to them.",
    "Nothing was compiled or run; the translation is untested."
  ]
}
```