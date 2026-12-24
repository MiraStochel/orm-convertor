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

FILE: PostTags.cs | CSharpEntity
```csharp
using System;

namespace Sede;

public class PostTags
{
    public virtual int PostId { get; set; }

    public virtual int TagId { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is PostTags other
            && other.PostId == PostId
            && other.TagId == TagId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PostId, TagId);
    }
}
```

FILE: Tags.cs | CSharpEntity
```csharp
namespace Sede;

public class Tags
{
    public virtual int Id { get; set; }

    public virtual string? TagName { get; set; }

    public virtual int? Count { get; set; }

    public virtual int? ExcerptPostId { get; set; }

    public virtual int? WikiPostId { get; set; }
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

  <class name="PostTags" table="PostTags" schema="{{schema}}">
    <composite-id>
      <key-property name="PostId" column="PostId" type="Int32" />
      <key-property name="TagId" column="TagId" type="Int32" />
    </composite-id>
  </class>

  <class name="Tags" table="Tags" schema="{{schema}}">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="TagName" column="TagName" type="String" length="35" />
    <property name="Count" column="`Count`" type="Int32" />
    <property name="ExcerptPostId" column="ExcerptPostId" type="Int32" />
    <property name="WikiPostId" column="WikiPostId" type="Int32" />
  </class>

</hibernate-mapping>
```

FILE: Sede1083024.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede1083024Query
{
    private const string Hql = @"select p.Id, t.TagName
from Posts p, PostTags pt, Tags t
where p.Id in (
    select p2.Id
    from Posts p2, PostTags pt2, Tags t2
    where p2.Id = pt2.PostId and pt2.TagId = t2.Id and (t2.TagName like '%devops%' or t2.TagName like '%cloud%')
) and p.Id = pt.PostId and pt.TagId = t.Id
order by p.Id, t.TagName";

    public static IQuery Sede1083024(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: Sede1083024.hql | HqlQuery
```hql
select p.Id, t.TagName
from Posts p, PostTags pt, Tags t
where p.Id in (
    select p2.Id
    from Posts p2, PostTags pt2, Tags t2
    where p2.Id = pt2.PostId and pt2.TagId = t2.Id and (t2.TagName like '%devops%' or t2.TagName like '%cloud%')
) and p.Id = pt.PostId and pt.TagId = t.Id
order by p.Id, t.TagName
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied an environment description (working directory, platform, shell, date) and an automatically attached account context note containing the user's e-mail address; both were ignored and not used in the translation."
  ],
  "assumptions": [
    "The static class holding the query method is named Sede1083024Query, because a C# member cannot have the same name as its enclosing type; the method itself keeps the name Sede1083024.",
    "The foreign-key columns (AcceptedAnswerId, ParentId, ExcerptPostId, WikiPostId, PostId, TagId) are mapped as plain scalar properties, as in the Dapper classes, not as many-to-one associations; the joins are written as theta joins in HQL, mirroring the source SQL.",
    "PostTags is mapped with an embedded composite-id (PostId, TagId) following PK_PostTags, and the class overrides Equals and GetHashCode as NHibernate expects for composite identifiers.",
    "Posts.Id and Tags.Id use the 'assigned' generator, since the tables declare no IDENTITY and the translation writes no rows.",
    "The schema placeholder {{schema}} is written unquoted in the schema attribute of every class, as in the source SQL; it is assumed to be replaced by a regular identifier.",
    "The column Count of Tags is quoted with backticks in the mapping (rendered as [Count]) as a precaution; the other column names are not reserved words in T-SQL and are left unquoted.",
    "Body is mapped as StringClob (NVARCHAR(MAX)) and ContentLicense as AnsiString (VARCHAR(30)); these columns are not used by the query.",
    "The ORDER BY of the source is kept in the HQL although the caller does not compare the row order.",
    "The entity names Posts, PostTags and Tags are resolved unqualified in HQL through NHibernate's default auto-import.",
    "The translation was not compiled or run, as the rules require; it is untested."
  ]
}
```