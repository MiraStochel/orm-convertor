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

FILE: PostTags.cs | CSharpEntity
```csharp
namespace Sede;

public class PostTags
{
    public virtual int PostId { get; set; }

    public virtual int TagId { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Sede.Posts" table="Posts" schema="{{schema}}">
    <id name="Id" column="Id" unsaved-value="0">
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

  <class name="Sede.PostTags" table="PostTags" schema="{{schema}}">
    <composite-id>
      <key-property name="PostId" column="PostId" type="Int32" />
      <key-property name="TagId" column="TagId" type="Int32" />
    </composite-id>
  </class>

  <class name="Sede.Tags" table="Tags" schema="{{schema}}">
    <id name="Id" column="Id" unsaved-value="0">
      <generator class="assigned" />
    </id>
    <property name="TagName" column="TagName" type="String" />
    <property name="Count" column="Count" type="Int32" />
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
    public static IQuery Sede1083024(ISession session)
    {
        const string hql = @"select p.Id, t.TagName
from Posts p, PostTags pt, Tags t
where p.Id in (select p2.Id from Posts p2, PostTags pt2, Tags t2 where p2.Id = pt2.PostId and pt2.TagId = t2.Id and (t2.TagName like '%devops%' or t2.TagName like '%cloud%'))
and p.Id = pt.PostId and pt.TagId = t.Id
order by p.Id, t.TagName";

        return session.CreateQuery(hql);
    }
}
```

FILE: Sede1083024.hql | HqlQuery
```
select p.Id, t.TagName
from Posts p, PostTags pt, Tags t
where p.Id in (select p2.Id from Posts p2, PostTags pt2, Tags t2 where p2.Id = pt2.PostId and pt2.TagId = t2.Id and (t2.TagName like '%devops%' or t2.TagName like '%cloud%'))
and p.Id = pt.PostId and pt.TagId = t.Id
order by p.Id, t.TagName
```

REPORT:

```json
{
  "model": "claude-opus-4-1-5 (Claude Opus 4)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity namespace is the one of the input files, 'Sede', and the query class/method are named after the source query file 'Sede1083024' (method Sede1083024, container class Sede1083024Query).",
    "The three entities are mapped in a single hbm.xml document; the root element carries no assembly attribute, and the <class name> values are fully qualified with the 'Sede' namespace so the caller's build assembly is not needed to resolve them.",
    "The schema of every table is written as the literal '{{schema}}' in the 'schema' attribute of each <class>, so no default_schema is needed.",
    "Posts.Id and Tags.Id use the 'assigned' generator because the input never inserts rows and the tables carry no identity/default; this choice only affects writes, not the compared query.",
    "PostTags is mapped with a <composite-id> over its own PostId and TagId properties, matching the primary key of the table, so no additional key class is introduced.",
    "String columns (including the NVARCHAR(MAX) 'Body') are mapped as plain String without a length: no schema generation happens, so the mapped length cannot affect the rows returned; reading a MAX column into DbType.String works with the MicrosoftDataSqlClientDriver.",
    "No associations/foreign keys are mapped (the FKs are not used by the query), so the queries emit exactly the cross joins of the source SQL rather than joined entity graphs.",
    "The HQL keeps the source structure literally: a comma-joined FROM of Posts, PostTags and Tags with the IN sub-select over the tag-name LIKE patterns, and the same ORDER BY, although the caller does not compare row order. The LIKE patterns are inlined as literals, as in the source SQL, so the query has no parameters.",
    "The projection 'select p.Id, t.TagName' returns each row as an object array whose elements are read positionally as Id (Int32) and TagName (String), which is what the caller's field list expects."
  ]
}
```