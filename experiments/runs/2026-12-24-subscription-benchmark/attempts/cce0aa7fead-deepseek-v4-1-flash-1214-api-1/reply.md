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

FILE: Posts.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Sede.Posts" table="{{schema}}.Posts">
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
    <property name="Body" column="Body" type="String" length="2147483647" />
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
</hibernate-mapping>
```

FILE: PostTags.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Sede.PostTags" table="{{schema}}.PostTags">
    <composite-id>
      <key-property name="PostId" column="PostId" type="Int32" />
      <key-property name="TagId" column="TagId" type="Int32" />
    </composite-id>
  </class>
</hibernate-mapping>
```

FILE: Tags.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Sede.Tags" table="{{schema}}.Tags">
    <id name="Id" column="Id" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="TagName" column="TagName" type="String" length="35" />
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
        const string hql =
            "select p.Id, t.TagName " +
            "from Sede.Posts p, Sede.PostTags pt, Sede.Tags t " +
            "where p.Id in (" +
                "select p2.Id " +
                "from Sede.Posts p2, Sede.PostTags pt2, Sede.Tags t2 " +
                "where p2.Id = pt2.PostId and pt2.TagId = t2.Id " +
                "and (t2.TagName like '%devops%' or t2.TagName like '%cloud%')" +
            ") " +
            "and p.Id = pt.PostId and pt.TagId = t.Id " +
            "order by p.Id, t.TagName";

        return session.CreateQuery(hql);
    }
}
```

FILE: Sede1083024.hql | HqlQuery
```hql
select p.Id, t.TagName from Sede.Posts p, Sede.PostTags pt, Sede.Tags t where p.Id in (select p2.Id from Sede.Posts p2, Sede.PostTags pt2, Sede.Tags t2 where p2.Id = pt2.PostId and pt2.TagId = t2.Id and (t2.TagName like '%devops%' or t2.TagName like '%cloud%')) and p.Id = pt.PostId and pt.TagId = t.Id order by p.Id, t.TagName
```

REPORT:
```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is used literally in every mapped table name and is replaced by the caller before compilation.",
    "Foreign-key columns are mapped as scalar properties rather than NHibernate associations because the source query uses them only as join keys.",
    "Assigned identifier generators are used for Posts and Tags because the existing tables do not define identity columns; PostTags uses its composite primary key.",
    "The HQL query is used instead of native SQL and returns its two selected scalar properties in the required order."
  ]
}
```