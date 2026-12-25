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

        return obj is PostTags other && PostId == other.PostId && TagId == other.TagId;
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

  <class name="PostTags" table="PostTags" schema="{{schema}}">
    <composite-id>
      <key-property name="PostId" column="PostId" />
      <key-property name="TagId" column="TagId" />
    </composite-id>
  </class>

  <class name="Tags" table="Tags" schema="{{schema}}">
    <id name="Id" column="Id">
      <generator class="assigned" />
    </id>
    <property name="TagName" column="TagName" length="35" />
    <property name="Count" column="`Count`" />
    <property name="ExcerptPostId" column="ExcerptPostId" />
    <property name="WikiPostId" column="WikiPostId" />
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
```sql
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Agent system prompt supplied by the interface (Claude Agent SDK role text, a note on writing speed and time estimates); not used for the translation",
    "Environment details supplied by the interface (working directory, platform, shell, OS version, handling rules for downloaded files, model name, current date); used only to name the model in this report",
    "The user's email address, attached automatically by the interface; ignored"
  ],
  "assumptions": [
    "The primary keys are assigned by the application, because no Id column is an IDENTITY column; the mapping uses the generator 'assigned'.",
    "PostTags is mapped with a composite-id over PostId and TagId, as in its primary key; Equals and GetHashCode were added to the class because NHibernate needs them for a composite identifier.",
    "Foreign keys are mapped as plain scalar properties, as in the input classes, and no associations were added; the query therefore keeps the comma joins with conditions in the where clause.",
    "The query class is named Sede1083024Query because a C# class cannot contain a method with its own name; the method keeps the query name Sede1083024.",
    "The LIKE patterns stay literals in the HQL text because the source query has no parameters.",
    "The table aliases inside the subquery were renamed (p2, pt2, t2) to keep them distinct from the outer ones; the meaning is unchanged.",
    "The code was not compiled or run."
  ]
}
```