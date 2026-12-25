FILE: Posts.cs | CSharpEntity
```csharp
using System;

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
using System;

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

FILE: Posts.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede">
  <class name="Posts" table="Posts" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="PostTypeId" column="PostTypeId" />
    <property name="AcceptedAnswerId" column="AcceptedAnswerId" />
    <property name="ParentId" column="ParentId" />
    <property name="CreationDate" column="CreationDate" />
    <property name="DeletionDate" column="DeletionDate" />
    <property name="Score" column="Score" />
    <property name="ViewCount" column="ViewCount" />
    <property name="Body" column="Body" type="StringClob" />
    <property name="OwnerUserId" column="OwnerUserId" />
    <property name="OwnerDisplayName" column="OwnerDisplayName" length="40" />
    <property name="LastEditorUserId" column="LastEditorUserId" />
    <property name="LastEditorDisplayName" column="LastEditorDisplayName" length="40" />
    <property name="LastEditDate" column="LastEditDate" />
    <property name="LastActivityDate" column="LastActivityDate" />
    <property name="Title" column="Title" length="250" />
    <property name="Tags" column="Tags" length="4000" />
    <property name="AnswerCount" column="AnswerCount" />
    <property name="CommentCount" column="CommentCount" />
    <property name="FavoriteCount" column="FavoriteCount" />
    <property name="ClosedDate" column="ClosedDate" />
    <property name="CommunityOwnedDate" column="CommunityOwnedDate" />
    <property name="ContentLicense" column="ContentLicense" type="AnsiString" length="30" />
  </class>
</hibernate-mapping>
```

FILE: Users.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede">
  <class name="Users" table="Users" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Reputation" column="Reputation" />
    <property name="CreationDate" column="CreationDate" />
    <property name="DisplayName" column="DisplayName" length="40" />
    <property name="LastAccessDate" column="LastAccessDate" />
    <property name="WebsiteUrl" column="WebsiteUrl" length="200" />
    <property name="Location" column="Location" length="100" />
    <property name="AboutMe" column="AboutMe" type="StringClob" />
    <property name="Views" column="Views" />
    <property name="UpVotes" column="UpVotes" />
    <property name="DownVotes" column="DownVotes" />
    <property name="ProfileImageUrl" column="ProfileImageUrl" length="200" />
    <property name="EmailHash" column="EmailHash" type="AnsiString" length="32" />
    <property name="AccountId" column="AccountId" />
  </class>
</hibernate-mapping>
```

FILE: Sede401887.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede401887Query
{
    private const string Hql = """
        select p.Id, p.Title, p.PostTypeId, p.CreationDate, p.ClosedDate,
            p.Score, p.ViewCount, p.AnswerCount, p.Tags,
            p.OwnerUserId, p.OwnerDisplayName, owner.Location, owner.Reputation,
            c.Id as AnswerId, c.Score as AnswerScore,
            responseOwner.Id as ResponseOwnerId,
            responseOwner.DisplayName as ResponseOwnerDisplayName,
            responseOwner.Location as ResponseOwnerLocation,
            responseOwner.UpVotes, responseOwner.DownVotes
        from Posts p, Posts c, Users owner, Users responseOwner
        where c.Id = p.AcceptedAnswerId
            and p.OwnerUserId = owner.Id
            and c.OwnerUserId = responseOwner.Id
        """;

    public static IQuery Sede401887(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Sede401887.hql | HqlQuery
```sql
select p.Id, p.Title, p.PostTypeId, p.CreationDate, p.ClosedDate,
    p.Score, p.ViewCount, p.AnswerCount, p.Tags,
    p.OwnerUserId, p.OwnerDisplayName, owner.Location, owner.Reputation,
    c.Id as AnswerId, c.Score as AnswerScore,
    responseOwner.Id as ResponseOwnerId,
    responseOwner.DisplayName as ResponseOwnerDisplayName,
    responseOwner.Location as ResponseOwnerLocation,
    responseOwner.UpVotes, responseOwner.DownVotes
from Posts p, Posts c, Users owner, Users responseOwner
where c.Id = p.AcceptedAnswerId
    and p.OwnerUserId = owner.Id
    and c.OwnerUserId = responseOwner.Id
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "The foreign key columns are mapped as plain scalar properties, as in the input classes; no associations were added.",
    "The inner joins of the source are written as theta-style joins in HQL (comma-separated entities with the join conditions in the where clause), which is equivalent for inner joins and returns the same rows.",
    "The Id columns are not identity columns in the given DDL, so the identifier generator is 'assigned'.",
    "NVARCHAR(MAX) columns are mapped as StringClob and VARCHAR columns as AnsiString; all other types are inferred by NHibernate from the property types.",
    "The class holding the query method is named Sede401887Query, because a C# class cannot contain a method with its own name; the method keeps the name Sede401887.",
    "The mapping documents carry a namespace attribute but no assembly attribute, which the caller's build supplies.",
    "Only the columns that have an alias in the source have one in the HQL; the caller reads the row array by position.",
    "The code was neither compiled nor run."
  ]
}
```