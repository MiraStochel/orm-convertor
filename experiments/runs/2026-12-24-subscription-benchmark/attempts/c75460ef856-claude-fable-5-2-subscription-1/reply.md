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

FILE: Posts.hbm.xml | XML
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
</hibernate-mapping>
```

FILE: Sede64855.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede64855Query
{
    public static IQuery Sede64855(ISession session)
    {
        const string hql = @"select case when q.Body like '%<code>%' then 'yes' else 'no' end, count(*)
from Posts q
where q.PostTypeId = 1
  and q.ViewCount > 10
  and (q.Score < 0 or q.ClosedDate is not null)
  and q.AnswerCount > 0
  and q.CreationDate > (select max(p.CreationDate) - 30 from Posts p)
  and not exists (
    select a.Id
    from Posts a
    where a.ParentId = q.Id
      and a.PostTypeId = 2
      and (a.Score > 0 or a.Id = q.AcceptedAnswerId))
group by case when q.Body like '%<code>%' then 'yes' else 'no' end";

        return session.CreateQuery(hql);
    }
}
```

FILE: Sede64855.hql | HqlQuery
```hql
select case when q.Body like '%<code>%' then 'yes' else 'no' end, count(*)
from Posts q
where q.PostTypeId = 1
  and q.ViewCount > 10
  and (q.Score < 0 or q.ClosedDate is not null)
  and q.AnswerCount > 0
  and q.CreationDate > (select max(p.CreationDate) - 30 from Posts p)
  and not exists (
    select a.Id
    from Posts a
    where a.ParentId = q.Id
      and a.PostTypeId = 2
      and (a.Score > 0 or a.Id = q.AcceptedAnswerId))
group by case when q.Body like '%<code>%' then 'yes' else 'no' end
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's e-mail address (userEmail). It was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name). It was ignored for the translation, except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 only.",
    "The query class is named Sede64855Query because a C# member cannot carry the name of its enclosing type; the method keeps the query name Sede64855.",
    "The projection carries no HQL aliases (Count is an HQL keyword); each row is an object[] with IncludesCode at index 0 and Count at index 1.",
    "count(*) is returned by NHibernate as Int64 (the SQL Server dialect renders count_big), where the source returns a 32-bit int; the caller is assumed to compare the numeric value, not the CLR type.",
    "The source expression '(SELECT max(creationdate) ...) - 30' is written as '(select max(p.CreationDate) - 30 from Posts p)', with the subtraction inside the scalar subquery. This is the same T-SQL datetime-minus-integer arithmetic (30 days) and gives the same value, including NULL for an empty table.",
    "HQL numeric and string literals are rendered inline in the SQL, so the CASE expression in the select list and in GROUP BY is textually identical for SQL Server.",
    "'SELECT 1' in the EXISTS subquery is written as 'select a.Id'; the selected value does not affect EXISTS.",
    "Id is mapped with generator 'assigned', because the table has no identity column; the translation only reads.",
    "Body (NVARCHAR(MAX)) is mapped as StringClob and ContentLicense (VARCHAR(30)) as AnsiString; the DATETIME columns use NHibernate's DateTime type, and no date parameter is sent.",
    "The schema is written as schema=\"{{schema}}\" on the class element, unquoted, on the assumption that the real schema name is a regular identifier, as the unquoted use in the source SQL implies.",
    "The mapping relies on the default auto-import, so the unqualified entity name Posts resolves in HQL.",
    "'using System;' is written explicitly in Posts.cs although it is also an implicit using."
  ]
}
```