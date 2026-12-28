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
    "Incompleteness (Posts): The catalog states the foreign key FK_Posts_AcceptedAnswerId towards 'Posts', but the entity has no navigation property of that type; the relation is not generated.",
    "Loss (query Sede64855, unit Sede64855.sql, artifact SqlQuery): The projected expression 'IntegerLiteral' is a constant without an alias, which names no column, and was dropped.",
    "Failure (query Sede64855, unit Sede64855.sql, artifact CSharpQuery): The arithmetic '((subquery) Subtract 30)' mixes the scalars DateTime and Int, which no target types as one value; no artifact was generated."
  ]
}
```
