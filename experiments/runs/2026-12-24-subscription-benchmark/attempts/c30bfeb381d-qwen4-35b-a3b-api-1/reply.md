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

FILE: Posts.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Sede.Posts" table="Posts" schema="{{schema}}">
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
    <property name="Body" column="Body" type="String" />
    <property name="OwnerUserId" column="OwnerUserId" type="Int32" />
    <property name="OwnerDisplayName" column="OwnerDisplayName" type="String" />
    <property name="LastEditorUserId" column="LastEditorUserId" type="Int32" />
    <property name="LastEditorDisplayName" column="LastEditorDisplayName" type="String" />
    <property name="LastEditDate" column="LastEditDate" type="DateTime" />
    <property name="LastActivityDate" column="LastActivityDate" type="DateTime" />
    <property name="Title" column="Title" type="String" />
    <property name="Tags" column="Tags" type="String" />
    <property name="AnswerCount" column="AnswerCount" type="Int32" />
    <property name="CommentCount" column="CommentCount" type="Int32" />
    <property name="FavoriteCount" column="FavoriteCount" type="Int32" />
    <property name="ClosedDate" column="ClosedDate" type="DateTime" />
    <property name="CommunityOwnedDate" column="CommunityOwnedDate" type="DateTime" />
    <property name="ContentLicense" column="ContentLicense" type="String" />
  </class>
</hibernate-mapping>
```

FILE: Users.hbm.xml | XML

```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Sede.Users" table="Users" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Reputation" column="Reputation" type="Int32" />
    <property name="CreationDate" column="CreationDate" type="DateTime" />
    <property name="DisplayName" column="DisplayName" type="String" />
    <property name="LastAccessDate" column="LastAccessDate" type="DateTime" />
    <property name="WebsiteUrl" column="WebsiteUrl" type="String" />
    <property name="Location" column="Location" type="String" />
    <property name="AboutMe" column="AboutMe" type="String" />
    <property name="Views" column="Views" type="Int32" />
    <property name="UpVotes" column="UpVotes" type="Int32" />
    <property name="DownVotes" column="DownVotes" type="Int32" />
    <property name="ProfileImageUrl" column="ProfileImageUrl" type="String" />
    <property name="EmailHash" column="EmailHash" type="String" />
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
    private const string Sql = @"SELECT  p.Id, p.Title, p.PostTypeId, p.CreationDate, p.ClosedDate,
p.Score, p.ViewCount, p.AnswerCount, p.Tags,
p.OwnerUserId, p.OwnerDisplayName, owner.Location, owner.Reputation,
c.Id as AnswerId, c.Score AnswerScore, 
responseOwner.Id as ResponseOwnerId, 
responseOwner.DisplayName as ResponseOwnerDisplayName,
responseOwner.Location as ResponseOwnerLocation,
responseOwner.UpVotes, responseOwner.DownVotes
from {{schema}}.Posts p
INNER JOIN {{schema}}.Posts c ON c.Id=p.AcceptedAnswerId
INNER JOIN {{schema}}.Users owner ON p.OwnerUserId=owner.Id
INNER JOIN {{schema}}.Users responseOwner ON c.OwnerUserId=responseOwner.Id";

    public static IQuery Sede401887(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: Sede401887.sql | SqlQuery

```sql
SELECT  p.Id, p.Title, p.PostTypeId, p.CreationDate, p.ClosedDate,
p.Score, p.ViewCount, p.AnswerCount, p.Tags,
p.OwnerUserId, p.OwnerDisplayName, owner.Location, owner.Reputation,
c.Id as AnswerId, c.Score AnswerScore, 
responseOwner.Id as ResponseOwnerId, 
responseOwner.DisplayName as ResponseOwnerDisplayName,
responseOwner.Location as ResponseOwnerLocation,
responseOwner.UpVotes, responseOwner.DownVotes
from {{schema}}.Posts p
INNER JOIN {{schema}}.Posts c ON c.Id=p.AcceptedAnswerId
INNER JOIN {{schema}}.Users owner ON p.OwnerUserId=owner.Id
INNER JOIN {{schema}}.Users responseOwner ON c.OwnerUserId=responseOwner.Id
```

REPORT:

```json
{
  "model": "Anthropic Claude (Claude Opus 4.5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query (Sede401887) is a pure relational projection over three joins with no entity materialisation, so it is translated as native SQL through ISession.CreateSQLQuery, keeping the source T-SQL verbatim; this guarantees the same rows and the same per-column CLR types (byte, int, DateTime, string, null) that the Dapper query yields. Its statement is also supplied as Sede401887.sql.",
    "The query method returns IQuery and returns session.CreateSQLQuery(sql); this assumes NHibernate's ISQLQuery derives from IQuery (it does in NHibernate 5.x), so the declared return type is compatible. No parameters exist in the source query, so the method takes only the ISession.",
    "The holder class is named Sede401887Query rather than Sede401887 because a member may not carry the same name as its enclosing type; the method keeps the query name Sede401887 exactly.",
    "The rows come back as object[] with the select list in exactly the source order (Id, Title, PostTypeId, CreationDate, ClosedDate, Score, ViewCount, AnswerCount, Tags, OwnerUserId, OwnerDisplayName, Location, Reputation, AnswerId, AnswerScore, ResponseOwnerId, ResponseOwnerDisplayName, ResponseOwnerLocation, UpVotes, DownVotes); row order is not altered because none is imposed.",
    "Both mapping documents keep the input namespace Sede and use fully qualified class names (Sede.Posts, Sede.Users); per the instruction the root element carries no assembly attribute, so the caller's build supplies it. No root namespace attribute is set, to avoid double-qualifying the class names.",
    "Each class carries schema=\"{{schema}}\" (and the SQL text keeps {{schema}} before every table), which the caller replaces before compiling. No default_schema is relied upon.",
    "No nullable/not-null attributes are written on the properties: nullability is inferred by NHibernate from the CLR member types (byte?, int?, DateTime?) exactly as the input declares them. No length/precision attributes are written either, since no schema export or validation runs and they do not affect reading; VARCHAR and NVARCHAR columns are both mapped as type=\"String\".",
    "The identifier uses <generator class=\"assigned\"/> because Id is not an IDENTITY column and the translated code never writes; nothing is created, altered or dropped.",
    "Property names and types are kept exactly as in the input; only the 'virtual' modifier is added, as NHibernate requires for lazy/proxy support.",
    "The harness is assumed to discover the query method by its name in the compiled assembly and to pass the open ISession; no session factory, configuration or connection string is supplied, as required."
  ]
}
```