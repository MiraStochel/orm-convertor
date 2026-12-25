FILE: PostHistory.java | JavaEntity
```java
package Sede;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.UUID;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "PostHistory", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class PostHistory {

    @Id
    @Column(name = "Id", nullable = false)
    private Integer Id;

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

    @Nationalized
    @Column(name = "UserDisplayName", length = 40)
    private String UserDisplayName;

    @Nationalized
    @Column(name = "Comment", length = 400)
    private String Comment;

    @Nationalized
    @Column(name = "Text")
    private String Text;

    @Column(name = "ContentLicense", length = 30)
    private String ContentLicense;

    public PostHistory() {
    }

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Posts", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Posts {

    @Id
    @Column(name = "Id", nullable = false)
    private Integer Id;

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

    @Nationalized
    @Column(name = "Body")
    private String Body;

    @Column(name = "OwnerUserId")
    private Integer OwnerUserId;

    @Nationalized
    @Column(name = "OwnerDisplayName", length = 40)
    private String OwnerDisplayName;

    @Column(name = "LastEditorUserId")
    private Integer LastEditorUserId;

    @Nationalized
    @Column(name = "LastEditorDisplayName", length = 40)
    private String LastEditorDisplayName;

    @Column(name = "LastEditDate")
    private LocalDateTime LastEditDate;

    @Column(name = "LastActivityDate")
    private LocalDateTime LastActivityDate;

    @Nationalized
    @Column(name = "Title", length = 250)
    private String Title;

    @Nationalized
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

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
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

    private static final String JPQL = """
            select
              a.Authors as Authors,
              count(*) as Answers,
              round(count(*) / (
                select cast(count(*) as Double)
                from Posts t
                where t.PostTypeId = 2
                  and t.CommunityOwnedDate is null
              ) * 100, 1) as Percent
            from (
                select h.PostId as PostId, count(distinct h.UserId) as Authors
                from PostHistory h
                where h.PostHistoryTypeId = 5
                   or h.PostHistoryTypeId = 2
                group by h.PostId
              ) a
            join Posts p on p.Id = a.PostId
            where p.PostTypeId = 2
              and p.CommunityOwnedDate is null
            group by a.Authors
            order by a.Authors
            """;

    private Sede41506() {
    }

    public static Query sede41506(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: Sede41506.jpql | JpqlQuery
```jpql
select
  a.Authors as Authors,
  count(*) as Answers,
  round(count(*) / (
    select cast(count(*) as Double)
    from Posts t
    where t.PostTypeId = 2
      and t.CommunityOwnedDate is null
  ) * 100, 1) as Percent
from (
    select h.PostId as PostId, count(distinct h.UserId) as Authors
    from PostHistory h
    where h.PostHistoryTypeId = 5
       or h.PostHistoryTypeId = 2
    group by h.PostId
  ) a
join Posts p on p.Id = a.PostId
where p.PostTypeId = 2
  and p.CommunityOwnedDate is null
group by a.Authors
order by a.Authors
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a context note with the user's e-mail address; it was not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, platform, shell, operating system version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM alone.",
    "The input namespace Sede is kept as the Java package Sede.",
    "The persistent attributes keep the exact PascalCase names of the C# properties. The entities use field access, so the attribute names in the query are those names, and the accessors are getX/setX.",
    "TINYINT columns are mapped to Short, because SQL Server TINYINT is unsigned (0 to 255) and a Java Byte is signed.",
    "UNIQUEIDENTIFIER is mapped to java.util.UUID and DATETIME to java.time.LocalDateTime.",
    "NVARCHAR columns carry the Hibernate annotation @Nationalized; VARCHAR columns do not.",
    "The foreign keys are mapped as plain Integer columns, as in the input classes, without associations.",
    "The query uses Hibernate's HQL extensions to JPQL: a subquery in the from clause, an entity join with an on condition, and round and cast.",
    "The common table expression TotalAnswers returns exactly one row, so it is written inline as a scalar subquery with the same filter and the same cast to a floating-point number.",
    "Authors and Answers come back as java.lang.Long, the HQL type of count, where the source SQL returns INT; the numeric values are the same. Percent comes back as java.lang.Double.",
    "The query file and class are named Sede41506 after the source file, and the method is named sede41506 as in the call description."
  ]
}
```