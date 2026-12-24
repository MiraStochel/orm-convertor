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

FILE: Posts.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede">
    <class name="Posts" table="Posts" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="PostTypeId" not-null="false" type="Byte" />
        <property name="AcceptedAnswerId" not-null="false" type="Int32" />
        <property name="ParentId" not-null="false" type="Int32" />
        <property name="CreationDate" type="DateTime">
            <column name="CreationDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="DeletionDate" type="DateTime">
            <column name="DeletionDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="Score" not-null="false" type="Int32" />
        <property name="ViewCount" not-null="false" type="Int32" />
        <property name="Body" not-null="false" type="String" />
        <property name="OwnerUserId" not-null="false" type="Int32" />
        <property name="OwnerDisplayName" not-null="false" type="String" length="40" />
        <property name="LastEditorUserId" not-null="false" type="Int32" />
        <property name="LastEditorDisplayName" not-null="false" type="String" length="40" />
        <property name="LastEditDate" type="DateTime">
            <column name="LastEditDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="LastActivityDate" type="DateTime">
            <column name="LastActivityDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="Title" not-null="false" type="String" length="250" />
        <property name="Tags" not-null="false" type="String" length="4000" />
        <property name="AnswerCount" not-null="false" type="Int32" />
        <property name="CommentCount" not-null="false" type="Int32" />
        <property name="FavoriteCount" not-null="false" type="Int32" />
        <property name="ClosedDate" type="DateTime">
            <column name="ClosedDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="CommunityOwnedDate" type="DateTime">
            <column name="CommunityOwnedDate" not-null="false" precision="3" sql-type="datetime" />
        </property>
        <property name="ContentLicense" not-null="false" type="AnsiString" length="30" />
    </class>
</hibernate-mapping>
```

FILE: PostTags.cs | CSharpEntity
```csharp
using System;

namespace Sede;

[Serializable]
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

        if (obj is not PostTags other)
        {
            return false;
        }

        return Equals(PostId, other.PostId)
            && Equals(TagId, other.TagId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PostId, TagId);
    }

}
```

FILE: PostTags.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede">
    <class name="PostTags" table="PostTags" schema="{{schema}}">
        <composite-id>
            <key-property name="PostId" column="PostId" type="Int32" />
            <key-property name="TagId" column="TagId" type="Int32" />
        </composite-id>
    </class>
</hibernate-mapping>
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

FILE: Tags.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Sede">
    <class name="Tags" table="Tags" schema="{{schema}}">
        <id name="Id" column="Id" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="TagName" not-null="false" type="String" length="35" />
        <property name="Count" not-null="false" type="Int32" />
        <property name="ExcerptPostId" not-null="false" type="Int32" />
        <property name="WikiPostId" not-null="false" type="Int32" />
    </class>
</hibernate-mapping>
```

FILE: Sede1083024Query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Sede;

public static class Sede1083024Query
{
public static IQuery Sede1083024(ISession session)
{
    return session.CreateQuery(
        """
        select Posts.Id, Tags.TagName
        from Posts Posts
            cross join PostTags PostTags
            cross join Tags Tags
        where Posts.Id in (select Posts.Id from Posts Posts cross join PostTags PostTags cross join Tags Tags where Posts.Id = PostTags.PostId and PostTags.TagId = Tags.Id and (Tags.TagName like '%devops%' or Tags.TagName like '%cloud%')) and Posts.Id = PostTags.PostId and PostTags.TagId = Tags.Id
        order by Posts.Id asc, Tags.TagName asc
        """);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select Posts.Id, Tags.TagName
from Posts Posts
    cross join PostTags PostTags
    cross join Tags Tags
where Posts.Id in (select Posts.Id from Posts Posts cross join PostTags PostTags cross join Tags Tags where Posts.Id = PostTags.PostId and PostTags.TagId = Tags.Id and (Tags.TagName like '%devops%' or Tags.TagName like '%cloud%')) and Posts.Id = PostTags.PostId and PostTags.TagId = Tags.Id
order by Posts.Id asc, Tags.TagName asc
```

FILE: Sede1083024LinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Sede;

public static class Sede1083024LinqQuery
{
public static IQueryable Sede1083024(ISession session)
{
    return session.Query<Posts>()
        .SelectMany(Posts => session.Query<PostTags>(), (Posts, PostTags) => new { Posts, PostTags })
        .SelectMany(t => session.Query<Tags>(), (t, Tags) => new { t.Posts, t.PostTags, Tags })
        .Where(t => session.Query<Posts>().SelectMany(Posts => session.Query<PostTags>(), (Posts, PostTags) => new { Posts, PostTags }).SelectMany(row => session.Query<Tags>(), (row, Tags) => new { row.Posts, row.PostTags, Tags }).Where(row => row.Posts.Id == row.PostTags.PostId && row.PostTags.TagId == row.Tags.Id && (row.Tags.TagName.Contains("devops") || row.Tags.TagName.Contains("cloud"))).Select(row => row.Posts.Id).Contains(t.Posts.Id) && t.Posts.Id == t.PostTags.PostId && t.PostTags.TagId == t.Tags.Id)
        .OrderBy(t => t.Posts.Id)
        .ThenBy(t => t.Tags.TagName)
        .Select(t => new { Id = t.Posts.Id, TagName = t.Tags.TagName });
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
    "Supplied (Posts): Table name 'Posts' supplied by the database catalog.",
    "Supplied (Posts): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Posts.Id): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.PostTypeId): Database type TinyInt supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.PostTypeId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.AcceptedAnswerId): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.AcceptedAnswerId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ParentId): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ParentId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CreationDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.DeletionDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.DeletionDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.DeletionDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Score): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Score): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ViewCount): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ViewCount): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Body): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Body): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.OwnerUserId): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.OwnerUserId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.OwnerDisplayName): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.OwnerDisplayName): Length 40 supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.OwnerDisplayName): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditorUserId): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditorUserId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditorDisplayName): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditorDisplayName): Length 40 supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditorDisplayName): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastActivityDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastActivityDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastActivityDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Title): Length 250 supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Title): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Tags): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Tags): Length 4000 supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Tags): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.AnswerCount): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.AnswerCount): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CommentCount): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CommentCount): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.FavoriteCount): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.FavoriteCount): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ClosedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ClosedDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ClosedDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CommunityOwnedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CommunityOwnedDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CommunityOwnedDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ContentLicense): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ContentLicense): Length 30 supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ContentLicense): Nullability (NULL) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts): Primary key (Id) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (PostTags): Table name 'PostTags' supplied by the database catalog.",
    "Supplied (PostTags): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PostTags.PostId): Database type Integer supplied by the database catalog from '{{schema}}.PostTags'.",
    "Supplied (PostTags.PostId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PostTags'.",
    "Supplied (PostTags.TagId): Database type Integer supplied by the database catalog from '{{schema}}.PostTags'.",
    "Supplied (PostTags.TagId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PostTags'.",
    "Supplied (PostTags): Primary key (PostId, TagId) supplied by the database catalog from '{{schema}}.PostTags'.",
    "Supplied (Tags): Table name 'Tags' supplied by the database catalog.",
    "Supplied (Tags): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Tags.Id): Database type Integer supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags.TagName): Database type VarChar supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags.TagName): Length 35 supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags.TagName): Nullability (NULL) supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags.Count): Database type Integer supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags.Count): Nullability (NULL) supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags.ExcerptPostId): Database type Integer supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags.ExcerptPostId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags.WikiPostId): Database type Integer supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags.WikiPostId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Tags'.",
    "Supplied (Tags): Primary key (Id) supplied by the database catalog from '{{schema}}.Tags'.",
    "Incompleteness (Posts): The catalog states the foreign key FK_Posts_AcceptedAnswerId towards 'Posts', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (PostTags): The catalog states the foreign key FK_PostTags_PostId towards 'Posts', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (PostTags): The catalog states the foreign key FK_PostTags_TagId towards 'Tags', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Tags): The catalog states the foreign key FK_Tags_ExcerptPostId towards 'Posts', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Tags): The catalog states the foreign key FK_Tags_WikiPostId towards 'Posts', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (PostTags): The whole primary key of '{{schema}}.PostTags' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015)."
  ]
}
```
