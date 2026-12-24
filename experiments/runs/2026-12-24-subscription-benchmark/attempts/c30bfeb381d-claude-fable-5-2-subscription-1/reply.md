FILE: Posts.cs | CSharpEntity
```csharp
namespace Sede;

public class Posts
{
    public virtual int Id { get; set; }

    public virtual byte? PostTypeId { get; set; }

    public virtual int? AcceptedAnswerId { get; set; }

    public virtual int? ParentId { get; set; }

    public virtual DateTime? CreationDate { get; set; }

    public virtual DateTime? DeletionDate { get; set; }

    public virtual int? Score { get; set; }

    public virtual int? ViewCount { get; set; }

    public virtual string? Body { get; set; }

    public virtual int? OwnerUserId { get; set; }

    public virtual string? OwnerDisplayName { get; set; }

    public virtual int? LastEditorUserId { get; set; }

    public virtual string? LastEditorDisplayName { get; set; }

    public virtual DateTime? LastEditDate { get; set; }

    public virtual DateTime? LastActivityDate { get; set; }

    public virtual string? Title { get; set; }

    public virtual string? Tags { get; set; }

    public virtual int? AnswerCount { get; set; }

    public virtual int? CommentCount { get; set; }

    public virtual int? FavoriteCount { get; set; }

    public virtual DateTime? ClosedDate { get; set; }

    public virtual DateTime? CommunityOwnedDate { get; set; }

    public virtual string? ContentLicense { get; set; }
}
```

FILE: Users.cs | CSharpEntity
```csharp
namespace Sede;

public class Users
{
    public virtual int Id { get; set; }

    public virtual int? Reputation { get; set; }

    public virtual DateTime? CreationDate { get; set; }

    public virtual string? DisplayName { get; set; }

    public virtual DateTime? LastAccessDate { get; set; }

    public virtual string? WebsiteUrl { get; set; }

    public virtual string? Location { get; set; }

    public virtual string? AboutMe { get; set; }

    public virtual int? Views { get; set; }

    public virtual int? UpVotes { get; set; }

    public virtual int? DownVotes { get; set; }

    public virtual string? ProfileImageUrl { get; set; }

    public virtual string? EmailHash { get; set; }

    public virtual int? AccountId { get; set; }
}
```

FILE: Sede.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede">

  <class name="Posts" table="Posts" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="PostTypeId" column="PostTypeId" type="Byte" />
    <property name="AcceptedAnswerId" column="AcceptedAnswerId" type="Int32" />
    <property name="ParentId" column="ParentId" type="Int32" />
    <property name="CreationDate" column="CreationDate" type="DateTime" />
    <property name="DeletionDate" column="DeletionDate" type="DateTime" />
    <property name="Score" column="Score" type="Int32" />
    <property name="ViewCount" column="ViewCount" type="Int32" />
    <property name="Body" column="Body" type="StringClob" />
    <property name="OwnerUserId" column="OwnerUserId" type="Int32" />
    <property name="OwnerDisplayName" column="OwnerDisplayName" type="String" length="40" />
    <property name="LastEditorUserId" column="LastEditorUserId" type="Int32" />
    <property name="LastEditorDisplayName" column="LastEditorDisplayName" type="String" length="40" />
    <property name="LastEditDate" column="LastEditDate" type="DateTime" />
    <property name="LastActivityDate" column="LastActivityDate" type="DateTime" />
    <property name="Title" column="Title" type="String" length="250" />
    <property name="Tags" column="Tags" type="String" length="4000" />
    <property name="AnswerCount" column="AnswerCount" type="Int32" />
    <property name="CommentCount" column="CommentCount" type="Int32" />
    <property name="FavoriteCount" column="FavoriteCount" type="Int32" />
    <property name="ClosedDate" column="ClosedDate" type="DateTime" />
    <property name="CommunityOwnedDate" column="CommunityOwnedDate" type="DateTime" />
    <property name="ContentLicense" column="ContentLicense" type="AnsiString" length="30" />
  </class>

  <class name="Users" table="Users" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Reputation" column="Reputation" type="Int32" />
    <property name="CreationDate" column="CreationDate" type="DateTime" />
    <property name="DisplayName" column="DisplayName" type="String" length="40" />
    <property name="LastAccessDate" column="LastAccessDate" type="DateTime" />
    <property name="WebsiteUrl" column="WebsiteUrl" type="String" length="200" />
    <property name="Location" column="Location" type="String" length="100" />
    <property name="AboutMe" column="AboutMe" type="StringClob" />
    <property name="Views" column="Views" type="Int32" />
    <property name="UpVotes" column="UpVotes" type="Int32" />
    <property name="DownVotes" column="DownVotes" type="Int32" />
    <property name="ProfileImageUrl" column="ProfileImageUrl" type="String" length="200" />
    <property name="EmailHash" column="EmailHash" type="AnsiString" length="32" />
    <property name="AccountId" column="AccountId" type="Int32" />
  </class>

</hibernate-mapping>
```

FILE: Sede401887.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede401887Query
{
    private const string Hql =
        "select p.Id, p.Title, p.PostTypeId, p.CreationDate, p.ClosedDate, " +
        "p.Score, p.ViewCount, p.AnswerCount, p.Tags, " +
        "p.OwnerUserId, p.OwnerDisplayName, owner.Location, owner.Reputation, " +
        "c.Id, c.Score, " +
        "responseOwner.Id, responseOwner.DisplayName, responseOwner.Location, " +
        "responseOwner.UpVotes, responseOwner.DownVotes " +
        "from Posts p, Posts c, Users owner, Users responseOwner " +
        "where c.Id = p.AcceptedAnswerId " +
        "and p.OwnerUserId = owner.Id " +
        "and c.OwnerUserId = responseOwner.Id";

    public static IQuery Sede401887(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Sede401887.hql | HqlQuery
```hql
select p.Id, p.Title, p.PostTypeId, p.CreationDate, p.ClosedDate, p.Score, p.ViewCount, p.AnswerCount, p.Tags, p.OwnerUserId, p.OwnerDisplayName, owner.Location, owner.Reputation, c.Id, c.Score, responseOwner.Id, responseOwner.DisplayName, responseOwner.Location, responseOwner.UpVotes, responseOwner.DownVotes from Posts p, Posts c, Users owner, Users responseOwner where c.Id = p.AcceptedAnswerId and p.OwnerUserId = owner.Id and c.OwnerUserId = responseOwner.Id
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context note with the user's account e-mail address; it was ignored and is not used or repeated in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The three inner joins are written as an HQL theta join (four entities in the from clause, the join conditions in the where clause), because the entities carry only scalar foreign-key properties and no mapped associations; it returns the same rows as the source INNER JOINs.",
    "The foreign keys (AcceptedAnswerId, OwnerUserId, LastEditorUserId) stay plain scalar properties as in the input; no many-to-one associations were added.",
    "The static class holding the query method is named Sede401887Query, because a C# class cannot contain a member with the same name as the class; the method itself is named Sede401887.",
    "The HQL select clause carries no column aliases; each row comes back as an object[] in the required field order (Id, Title, PostTypeId, CreationDate, ClosedDate, Score, ViewCount, AnswerCount, Tags, OwnerUserId, OwnerDisplayName, Location, Reputation, AnswerId, AnswerScore, ResponseOwnerId, ResponseOwnerDisplayName, ResponseOwnerLocation, UpVotes, DownVotes).",
    "Both classes are mapped in one mapping document, Sede.hbm.xml, with namespace=\"Sede\" and no assembly attribute; the schema is written as {{schema}} on every class.",
    "The identifiers use the generator 'assigned', since the Id columns are plain INT NOT NULL primary keys without IDENTITY; the translation writes no data.",
    "TINYINT is mapped as Byte, DATETIME as DateTime, NVARCHAR(MAX) as StringClob and VARCHAR as AnsiString; the other strings are mapped as String.",
    "Table and column names are left unquoted, because none of them is a T-SQL reserved word and the source SQL also writes them unquoted.",
    "The HQL aliases 'owner' and 'responseOwner' are kept from the source; neither is an HQL keyword, and NHibernate generates its own SQL aliases."
  ]
}
```