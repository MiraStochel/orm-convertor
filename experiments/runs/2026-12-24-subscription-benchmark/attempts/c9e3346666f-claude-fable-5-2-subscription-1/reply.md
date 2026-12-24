FILE: PostHistory.java | JavaEntity
```java
package Sede;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.UUID;

@Entity(name = "PostHistory")
@Table(name = "PostHistory", schema = "{{schema}}")
public class PostHistory {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "PostHistoryTypeId")
    private Short PostHistoryTypeId;

    @Column(name = "PostId")
    private Integer PostId;

    @Column(name = "RevisionGUID")
    private UUID RevisionGUID;

    @Column(name = "CreationDate")
    private LocalDateTime CreationDate;

    @Column(name = "UserId")
    private Integer UserId;

    @Column(name = "UserDisplayName", length = 40)
    private String UserDisplayName;

    @Column(name = "Comment", length = 400)
    private String Comment;

    @Column(name = "Text")
    private String Text;

    @Column(name = "ContentLicense", length = 30)
    private String ContentLicense;

    public PostHistory() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public Short getPostHistoryTypeId() {
        return PostHistoryTypeId;
    }

    public void setPostHistoryTypeId(Short value) {
        this.PostHistoryTypeId = value;
    }

    public Integer getPostId() {
        return PostId;
    }

    public void setPostId(Integer value) {
        this.PostId = value;
    }

    public UUID getRevisionGUID() {
        return RevisionGUID;
    }

    public void setRevisionGUID(UUID value) {
        this.RevisionGUID = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer value) {
        this.UserId = value;
    }

    public String getUserDisplayName() {
        return UserDisplayName;
    }

    public void setUserDisplayName(String value) {
        this.UserDisplayName = value;
    }

    public String getComment() {
        return Comment;
    }

    public void setComment(String value) {
        this.Comment = value;
    }

    public String getText() {
        return Text;
    }

    public void setText(String value) {
        this.Text = value;
    }

    public String getContentLicense() {
        return ContentLicense;
    }

    public void setContentLicense(String value) {
        this.ContentLicense = value;
    }
}
```

FILE: Posts.java | JavaEntity
```java
package Sede;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity(name = "Posts")
@Table(name = "Posts", schema = "{{schema}}")
public class Posts {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "PostTypeId")
    private Short PostTypeId;

    @Column(name = "AcceptedAnswerId")
    private Integer AcceptedAnswerId;

    @Column(name = "ParentId")
    private Integer ParentId;

    @Column(name = "CreationDate")
    private LocalDateTime CreationDate;

    @Column(name = "DeletionDate")
    private LocalDateTime DeletionDate;

    @Column(name = "Score")
    private Integer Score;

    @Column(name = "ViewCount")
    private Integer ViewCount;

    @Column(name = "Body")
    private String Body;

    @Column(name = "OwnerUserId")
    private Integer OwnerUserId;

    @Column(name = "OwnerDisplayName", length = 40)
    private String OwnerDisplayName;

    @Column(name = "LastEditorUserId")
    private Integer LastEditorUserId;

    @Column(name = "LastEditorDisplayName", length = 40)
    private String LastEditorDisplayName;

    @Column(name = "LastEditDate")
    private LocalDateTime LastEditDate;

    @Column(name = "LastActivityDate")
    private LocalDateTime LastActivityDate;

    @Column(name = "Title", length = 250)
    private String Title;

    @Column(name = "Tags", length = 4000)
    private String Tags;

    @Column(name = "AnswerCount")
    private Integer AnswerCount;

    @Column(name = "CommentCount")
    private Integer CommentCount;

    @Column(name = "FavoriteCount")
    private Integer FavoriteCount;

    @Column(name = "ClosedDate")
    private LocalDateTime ClosedDate;

    @Column(name = "CommunityOwnedDate")
    private LocalDateTime CommunityOwnedDate;

    @Column(name = "ContentLicense", length = 30)
    private String ContentLicense;

    public Posts() {
    }

    public int getId() {
        return Id;
    }

    public void setId(int value) {
        this.Id = value;
    }

    public Short getPostTypeId() {
        return PostTypeId;
    }

    public void setPostTypeId(Short value) {
        this.PostTypeId = value;
    }

    public Integer getAcceptedAnswerId() {
        return AcceptedAnswerId;
    }

    public void setAcceptedAnswerId(Integer value) {
        this.AcceptedAnswerId = value;
    }

    public Integer getParentId() {
        return ParentId;
    }

    public void setParentId(Integer value) {
        this.ParentId = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public LocalDateTime getDeletionDate() {
        return DeletionDate;
    }

    public void setDeletionDate(LocalDateTime value) {
        this.DeletionDate = value;
    }

    public Integer getScore() {
        return Score;
    }

    public void setScore(Integer value) {
        this.Score = value;
    }

    public Integer getViewCount() {
        return ViewCount;
    }

    public void setViewCount(Integer value) {
        this.ViewCount = value;
    }

    public String getBody() {
        return Body;
    }

    public void setBody(String value) {
        this.Body = value;
    }

    public Integer getOwnerUserId() {
        return OwnerUserId;
    }

    public void setOwnerUserId(Integer value) {
        this.OwnerUserId = value;
    }

    public String getOwnerDisplayName() {
        return OwnerDisplayName;
    }

    public void setOwnerDisplayName(String value) {
        this.OwnerDisplayName = value;
    }

    public Integer getLastEditorUserId() {
        return LastEditorUserId;
    }

    public void setLastEditorUserId(Integer value) {
        this.LastEditorUserId = value;
    }

    public String getLastEditorDisplayName() {
        return LastEditorDisplayName;
    }

    public void setLastEditorDisplayName(String value) {
        this.LastEditorDisplayName = value;
    }

    public LocalDateTime getLastEditDate() {
        return LastEditDate;
    }

    public void setLastEditDate(LocalDateTime value) {
        this.LastEditDate = value;
    }

    public LocalDateTime getLastActivityDate() {
        return LastActivityDate;
    }

    public void setLastActivityDate(LocalDateTime value) {
        this.LastActivityDate = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public String getTags() {
        return Tags;
    }

    public void setTags(String value) {
        this.Tags = value;
    }

    public Integer getAnswerCount() {
        return AnswerCount;
    }

    public void setAnswerCount(Integer value) {
        this.AnswerCount = value;
    }

    public Integer getCommentCount() {
        return CommentCount;
    }

    public void setCommentCount(Integer value) {
        this.CommentCount = value;
    }

    public Integer getFavoriteCount() {
        return FavoriteCount;
    }

    public void setFavoriteCount(Integer value) {
        this.FavoriteCount = value;
    }

    public LocalDateTime getClosedDate() {
        return ClosedDate;
    }

    public void setClosedDate(LocalDateTime value) {
        this.ClosedDate = value;
    }

    public LocalDateTime getCommunityOwnedDate() {
        return CommunityOwnedDate;
    }

    public void setCommunityOwnedDate(LocalDateTime value) {
        this.CommunityOwnedDate = value;
    }

    public String getContentLicense() {
        return ContentLicense;
    }

    public void setContentLicense(String value) {
        this.ContentLicense = value;
    }
}
```

FILE: Sede41506.java | JavaQuery
```java
package Sede;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Sede41506 {

    private static final String JPQL =
            "select a.Authors as Authors, "
            + "cast(count(*) as Integer) as Answers, "
            + "round(count(*) / (select cast(count(*) as Double) from Posts t "
            + "where t.PostTypeId = 2 and t.CommunityOwnedDate is null) * 100, 1) as Percent "
            + "from Posts p "
            + "join (select h.PostId as PostId, cast(count(distinct h.UserId) as Integer) as Authors "
            + "from PostHistory h "
            + "where h.PostHistoryTypeId = 5 or h.PostHistoryTypeId = 2 "
            + "group by h.PostId) a on a.PostId = p.Id "
            + "where p.PostTypeId = 2 and p.CommunityOwnedDate is null "
            + "group by a.Authors "
            + "order by a.Authors";

    public static Query sede41506(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: Sede41506.jpql | JpqlQuery
```
select a.Authors as Authors, cast(count(*) as Integer) as Answers, round(count(*) / (select cast(count(*) as Double) from Posts t where t.PostTypeId = 2 and t.CommunityOwnedDate is null) * 100, 1) as Percent from Posts p join (select h.PostId as PostId, cast(count(distinct h.UserId) as Integer) as Authors from PostHistory h where h.PostHistoryTypeId = 5 or h.PostHistoryTypeId = 2 group by h.PostId) a on a.PostId = p.Id where p.PostTypeId = 2 and p.CommunityOwnedDate is null group by a.Authors order by a.Authors
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was used only to name the model in this report."
  ],
  "assumptions": [
    "The package is `Sede`, the namespace of the input, not the placeholder `Shop`.",
    "The query class is `Sede41506` (file Sede41506.java) and its static method is `sede41506(EntityManager em)`, returning `jakarta.persistence.Query` because the result is a projection.",
    "Entities use field access (annotations on fields) with fields spelled exactly as the C# properties (`Id`, `PostTypeId`, ...), so the HQL attribute names equal the input property names.",
    "The foreign keys are mapped as plain basic columns, as in the input; no associations were added.",
    "C# `byte?` on a TINYINT column (unsigned, 0-255) is mapped to `java.lang.Short`, because Java's `Byte` is signed.",
    "`Guid?` is mapped to `java.util.UUID`, `DateTime?` to `java.time.LocalDateTime`, `int?` to `Integer`, non-nullable `int` to `int`, and strings to `String` without `@Nationalized` or `@Lob`, since no DDL is generated or validated.",
    "The query is written in Hibernate HQL, not portable JPQL: it joins a subquery in the from clause, which Hibernate 7 supports.",
    "The CTE `TotalAnswers` is inlined as an equivalent uncorrelated scalar subquery, `(select cast(count(*) as Double) from Posts t where ...)`.",
    "The operands of the inner join are swapped (`Posts p join (subquery) a`), which does not change the result of an inner join.",
    "`Authors` and `Answers` are cast to `Integer` to match the T-SQL `int` that Dapper returns; without the cast Hibernate would return `Long`.",
    "`Percent` is returned as `Double`, computed in the same operand order as the source (`count(*) / float * 100`, then `round(..., 1)`).",
    "`Percent` is used as a select alias on the assumption that HQL accepts it as a soft keyword after `as`; top-level aliases are not rendered into the generated SQL.",
    "The `order by` on `Authors` is kept, although the order of the rows is not compared.",
    "The `{{schema}}` placeholder appears only in the `@Table(schema = ...)` attributes; the HQL refers to entities by name and needs no schema.",
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7.x."
  ]
}
```