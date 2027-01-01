FILE: PostHistory.java | JavaEntity
```java
package Sede;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.UUID;

@Entity
@Table(name = "PostHistory", schema = "{{schema}}")
public class PostHistory {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "PostHistoryTypeId")
    private Byte PostHistoryTypeId;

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

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public Byte getPostHistoryTypeId() {
        return PostHistoryTypeId;
    }

    public void setPostHistoryTypeId(Byte PostHistoryTypeId) {
        this.PostHistoryTypeId = PostHistoryTypeId;
    }

    public Integer getPostId() {
        return PostId;
    }

    public void setPostId(Integer PostId) {
        this.PostId = PostId;
    }

    public UUID getRevisionGUID() {
        return RevisionGUID;
    }

    public void setRevisionGUID(UUID RevisionGUID) {
        this.RevisionGUID = RevisionGUID;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer UserId) {
        this.UserId = UserId;
    }

    public String getUserDisplayName() {
        return UserDisplayName;
    }

    public void setUserDisplayName(String UserDisplayName) {
        this.UserDisplayName = UserDisplayName;
    }

    public String getComment() {
        return Comment;
    }

    public void setComment(String Comment) {
        this.Comment = Comment;
    }

    public String getText() {
        return Text;
    }

    public void setText(String Text) {
        this.Text = Text;
    }

    public String getContentLicense() {
        return ContentLicense;
    }

    public void setContentLicense(String ContentLicense) {
        this.ContentLicense = ContentLicense;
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

@Entity
@Table(name = "Posts", schema = "{{schema}}")
public class Posts {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "PostTypeId")
    private Byte PostTypeId;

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

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public Byte getPostTypeId() {
        return PostTypeId;
    }

    public void setPostTypeId(Byte PostTypeId) {
        this.PostTypeId = PostTypeId;
    }

    public Integer getAcceptedAnswerId() {
        return AcceptedAnswerId;
    }

    public void setAcceptedAnswerId(Integer AcceptedAnswerId) {
        this.AcceptedAnswerId = AcceptedAnswerId;
    }

    public Integer getParentId() {
        return ParentId;
    }

    public void setParentId(Integer ParentId) {
        this.ParentId = ParentId;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }

    public LocalDateTime getDeletionDate() {
        return DeletionDate;
    }

    public void setDeletionDate(LocalDateTime DeletionDate) {
        this.DeletionDate = DeletionDate;
    }

    public Integer getScore() {
        return Score;
    }

    public void setScore(Integer Score) {
        this.Score = Score;
    }

    public Integer getViewCount() {
        return ViewCount;
    }

    public void setViewCount(Integer ViewCount) {
        this.ViewCount = ViewCount;
    }

    public String getBody() {
        return Body;
    }

    public void setBody(String Body) {
        this.Body = Body;
    }

    public Integer getOwnerUserId() {
        return OwnerUserId;
    }

    public void setOwnerUserId(Integer OwnerUserId) {
        this.OwnerUserId = OwnerUserId;
    }

    public String getOwnerDisplayName() {
        return OwnerDisplayName;
    }

    public void setOwnerDisplayName(String OwnerDisplayName) {
        this.OwnerDisplayName = OwnerDisplayName;
    }

    public Integer getLastEditorUserId() {
        return LastEditorUserId;
    }

    public void setLastEditorUserId(Integer LastEditorUserId) {
        this.LastEditorUserId = LastEditorUserId;
    }

    public String getLastEditorDisplayName() {
        return LastEditorDisplayName;
    }

    public void setLastEditorDisplayName(String LastEditorDisplayName) {
        this.LastEditorDisplayName = LastEditorDisplayName;
    }

    public LocalDateTime getLastEditDate() {
        return LastEditDate;
    }

    public void setLastEditDate(LocalDateTime LastEditDate) {
        this.LastEditDate = LastEditDate;
    }

    public LocalDateTime getLastActivityDate() {
        return LastActivityDate;
    }

    public void setLastActivityDate(LocalDateTime LastActivityDate) {
        this.LastActivityDate = LastActivityDate;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public String getTags() {
        return Tags;
    }

    public void setTags(String Tags) {
        this.Tags = Tags;
    }

    public Integer getAnswerCount() {
        return AnswerCount;
    }

    public void setAnswerCount(Integer AnswerCount) {
        this.AnswerCount = AnswerCount;
    }

    public Integer getCommentCount() {
        return CommentCount;
    }

    public void setCommentCount(Integer CommentCount) {
        this.CommentCount = CommentCount;
    }

    public Integer getFavoriteCount() {
        return FavoriteCount;
    }

    public void setFavoriteCount(Integer FavoriteCount) {
        this.FavoriteCount = FavoriteCount;
    }

    public LocalDateTime getClosedDate() {
        return ClosedDate;
    }

    public void setClosedDate(LocalDateTime ClosedDate) {
        this.ClosedDate = ClosedDate;
    }

    public LocalDateTime getCommunityOwnedDate() {
        return CommunityOwnedDate;
    }

    public void setCommunityOwnedDate(LocalDateTime CommunityOwnedDate) {
        this.CommunityOwnedDate = CommunityOwnedDate;
    }

    public String getContentLicense() {
        return ContentLicense;
    }

    public void setContentLicense(String ContentLicense) {
        this.ContentLicense = ContentLicense;
    }
}
```

FILE: Sede41506.java | JavaQuery
```java
package Sede;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Sede41506 {

    private static final String SQL = """
WITH  TotalAnswers AS (
    SELECT Cast(Count(*) AS FLOAT) AS Count
    FROM {{schema}}.Posts
    WHERE PostTypeId = 2
      AND CommunityOwnedDate IS NULL
)
SELECT
  a.Authors AS [Authors],
  Count(*) AS [Answers],
  Round(Count(*) / (SELECT Count FROM TotalAnswers) * 100, 1) As [Percent]
FROM (
    SELECT
      PostId, Count(DISTINCT UserId) As [Authors]
    FROM {{schema}}.PostHistory
    WHERE PostHistoryTypeId = 5
       OR PostHistoryTypeId = 2
    GROUP BY PostId
  ) AS a
INNER JOIN {{schema}}.Posts p ON p.Id = a.PostId
WHERE p.PostTypeId = 2
  AND p.CommunityOwnedDate IS NULL
GROUP BY a.Authors
ORDER BY Authors
""";

    public static Query sede41506(EntityManager em) {
        return em.createNativeQuery(SQL);
    }
}
```

FILE: Sede41506.sql | SqlQuery
```sql
WITH  TotalAnswers AS (
    SELECT Cast(Count(*) AS FLOAT) AS Count
    FROM {{schema}}.Posts
    WHERE PostTypeId = 2
      AND CommunityOwnedDate IS NULL
)
SELECT
  a.Authors AS [Authors],
  Count(*) AS [Answers],
  Round(Count(*) / (SELECT Count FROM TotalAnswers) * 100, 1) As [Percent]
FROM (
    SELECT
      PostId, Count(DISTINCT UserId) As [Authors]
    FROM {{schema}}.PostHistory
    WHERE PostHistoryTypeId = 5
       OR PostHistoryTypeId = 2
    GROUP BY PostId
  ) AS a
INNER JOIN {{schema}}.Posts p ON p.Id = a.PostId
WHERE p.PostTypeId = 2
  AND p.CommunityOwnedDate IS NULL
GROUP BY a.Authors
ORDER BY Authors
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Sede, taken from the namespace of the input files.",
    "Sede41506 is translated as native SQL (em.createNativeQuery), not JPQL. Its two-level aggregation (grouping by PostId, then by the per-post author count) needs a derived table, which I did not rely on HQL to support. Because the query is native, no JpqlQuery file is emitted for it; the SQL is in Sede41506.sql and embedded verbatim as a text block in Sede41506.java.",
    "The query method returns the raw jakarta.persistence.Query; each row is an Object[] of Authors (int), Answers (int) and Percent (float, read as Double).",
    "The SQL keeps the {{schema}} placeholder in every table reference, as required.",
    "tinyint columns are mapped to java.lang.Byte, following the C# byte?. Values above 127 would not fit a Java byte; no query here loads entities, so this does not affect the comparison.",
    "DATETIME columns are mapped to java.time.LocalDateTime; uniqueidentifier to java.util.UUID; NVARCHAR(MAX) to String without @Lob.",
    "Property names of the input are kept as field and accessor names (for example getPostHistoryTypeId) to satisfy rule 5, although they are not Java naming conventions.",
    "Foreign keys are mapped as plain scalar columns (PostId, AcceptedAnswerId, ParentId); no relationship associations are mapped, since the query does not use them.",
    "Id is mapped as a primitive int with no generated value, because the database column is a non-identity INT primary key supplied by the caller.",
    "Length attributes on @Column are informational only, since no schema generation or validation is run."
  ]
}
```