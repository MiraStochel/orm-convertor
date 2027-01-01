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

FILE: Sede.hbm.xml | XML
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
    <property name="Body" column="Body" />
    <property name="OwnerUserId" column="OwnerUserId" />
    <property name="OwnerDisplayName" column="OwnerDisplayName" />
    <property name="LastEditorUserId" column="LastEditorUserId" />
    <property name="LastEditorDisplayName" column="LastEditorDisplayName" />
    <property name="LastEditDate" column="LastEditDate" />
    <property name="LastActivityDate" column="LastActivityDate" />
    <property name="Title" column="Title" />
    <property name="Tags" column="Tags" />
    <property name="AnswerCount" column="AnswerCount" />
    <property name="CommentCount" column="CommentCount" />
    <property name="FavoriteCount" column="FavoriteCount" />
    <property name="ClosedDate" column="ClosedDate" />
    <property name="CommunityOwnedDate" column="CommunityOwnedDate" />
    <property name="ContentLicense" column="ContentLicense" />
  </class>

  <class name="Users" table="Users" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="Reputation" column="Reputation" />
    <property name="CreationDate" column="CreationDate" />
    <property name="DisplayName" column="DisplayName" />
    <property name="LastAccessDate" column="LastAccessDate" />
    <property name="WebsiteUrl" column="WebsiteUrl" />
    <property name="Location" column="Location" />
    <property name="AboutMe" column="AboutMe" />
    <property name="Views" column="Views" />
    <property name="UpVotes" column="UpVotes" />
    <property name="DownVotes" column="DownVotes" />
    <property name="ProfileImageUrl" column="ProfileImageUrl" />
    <property name="EmailHash" column="EmailHash" />
    <property name="AccountId" column="AccountId" />
  </class>
</hibernate-mapping>
```

FILE: Sede401887.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede401887Queries
{
    public static IQuery Sede401887(ISession session)
    {
        const string hql = """
            select p.Id, p.Title, p.PostTypeId, p.CreationDate, p.ClosedDate,
                   p.Score, p.ViewCount, p.AnswerCount, p.Tags,
                   p.OwnerUserId, p.OwnerDisplayName, ou.Location, ou.Reputation,
                   a.Id, a.Score, ru.Id, ru.DisplayName, ru.Location, ru.UpVotes, ru.DownVotes
            from Sede.Posts p, Sede.Posts a, Sede.Users ou, Sede.Users ru
            where a.Id = p.AcceptedAnswerId
              and ou.Id = p.OwnerUserId
              and ru.Id = a.OwnerUserId
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: Sede401887.hql | HqlQuery
```hql
select p.Id, p.Title, p.PostTypeId, p.CreationDate, p.ClosedDate,
       p.Score, p.ViewCount, p.AnswerCount, p.Tags,
       p.OwnerUserId, p.OwnerDisplayName, ou.Location, ou.Reputation,
       a.Id, a.Score, ru.Id, ru.DisplayName, ru.Location, ru.UpVotes, ru.DownVotes
from Sede.Posts p, Sede.Posts a, Sede.Users ou, Sede.Users ru
where a.Id = p.AcceptedAnswerId
  and ou.Id = p.OwnerUserId
  and ru.Id = a.OwnerUserId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Sede of the input is kept for the entity classes, the query class and the mapping (namespace attribute), as the input has it.",
    "Entity classes carry only scalar properties, as in the input; the foreign keys of Posts are not mapped as associations, so the entities are plain mapped values with no relationships.",
    "Primary keys use the 'assigned' generator, since the tables declare no identity column and the source code never inserts rows.",
    "Property types are inferred by NHibernate from the CLR property types (byte? for TINYINT, int? for INT, DateTime? for DATETIME, string? for the character columns); no explicit type attributes are written.",
    "The mapping root carries no assembly attribute, as required; the caller's build supplies it.",
    "The source SQL is translated to HQL with theta-style joins in the from and where clauses (inner-join semantics: a.Id = p.AcceptedAnswerId, ou.Id = p.OwnerUserId, ru.Id = a.OwnerUserId), because ad hoc ON joins were not relied upon. The projection is positional, so the 'AS' aliases of the SQL are omitted in HQL; the 20 columns keep the required order.",
    "Entity names in HQL are the full names Sede.Posts and Sede.Users; table names are written only in the mapping, with schema {{schema}}.",
    "The query class is named Sede401887Queries, because a member cannot carry the name of its enclosing type; the method is named Sede401887 as the query is.",
    "The HQL text is embedded in the method as a raw string literal so the C# file compiles without reading the .hql file; the .hql file holds the same text.",
    "Entity files carry 'using System;' for DateTime, since the entity shape names no implicit usings.",
    "No native SQL query is written, so no SqlQuery file is produced; the input .sql file is represented by the HQL translation.",
    "Entity classes are non-sealed with virtual properties and a default public constructor, as NHibernate proxying requires."
  ]
}
```