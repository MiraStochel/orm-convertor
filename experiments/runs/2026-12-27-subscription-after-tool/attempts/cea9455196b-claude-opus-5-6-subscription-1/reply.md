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

FILE: Sede64855.cs | CSharpQuery
```csharp
using NHibernate;

namespace Sede;

public static class Sede64855Query
{
    public static IQuery Sede64855(ISession session)
    {
        const string hql = """
            select case when q.Body like '%<code>%' then 'yes' else 'no' end,
                   count(*)
            from Posts q
            where q.PostTypeId = 1
              and q.ViewCount > 10
              and (q.Score < 0 or q.ClosedDate is not null)
              and q.AnswerCount > 0
              and q.CreationDate > (select max(m.CreationDate) - 30 from Posts m)
              and not exists (select a.Id
                              from Posts a
                              where a.ParentId = q.Id
                                and a.PostTypeId = 2
                                and (a.Score > 0 or a.Id = q.AcceptedAnswerId))
            group by case when q.Body like '%<code>%' then 'yes' else 'no' end
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: Sede64855.hql | HqlQuery
```hql
select case when q.Body like '%<code>%' then 'yes' else 'no' end,
       count(*)
from Posts q
where q.PostTypeId = 1
  and q.ViewCount > 10
  and (q.Score < 0 or q.ClosedDate is not null)
  and q.AnswerCount > 0
  and q.CreationDate > (select max(m.CreationDate) - 30 from Posts m)
  and not exists (select a.Id
                  from Posts a
                  where a.ParentId = q.Id
                    and a.PostTypeId = 2
                    and (a.Score > 0 or a.Id = q.AcceptedAnswerId))
group by case when q.Body like '%<code>%' then 'yes' else 'no' end
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Claude Code / Claude Agent SDK system context: the user's e-mail address, the working directory, platform and shell, and the current date. It was supplied by the interface and not used for the translation."
  ],
  "assumptions": [
    "Posts.cs and Posts.hbm.xml are kept exactly as the rule-based program wrote them; the query needs no change in them.",
    "Sede64855: written as HQL. Nothing was compiled or run for this answer.",
    "Sede64855: the subtraction of 30 days is moved into the subquery, '(select max(m.CreationDate) - 30 from Posts m)' instead of '(select max(creationdate) ...) - 30'. The subquery returns exactly one row either way, so the value is the same, and SQL Server still evaluates datetime minus int as days.",
    "Sede64855: 'SELECT 1' inside NOT EXISTS is written as 'select a.Id'; EXISTS tests only whether a row exists, so the result is unchanged.",
    "Sede64855: the unqualified columns of the NOT EXISTS subquery (parentid, posttypeid, score, id) belong to the inner Posts, by the scoping rules of T-SQL, and are qualified with the alias 'a'.",
    "Sede64855: the select clause carries no aliases, because 'count' is a keyword of HQL; the fields are read by position: IncludesCode, Count.",
    "Sede64855: count(*) comes back from HQL as Int64, where the source query returns a SQL int; the numeric value is the same.",
    "Posts: the foreign key FK_Posts_AcceptedAnswerId is not mapped as an association, because the input class has no navigation property; AcceptedAnswerId stays a scalar property.",
    "Posts: the generator of Id is 'assigned', because the column is not an identity column."
  ]
}
```