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
    private int id;

    @Column(name = "PostHistoryTypeId")
    private Short postHistoryTypeId;

    @Column(name = "PostId")
    private Integer postId;

    @Column(name = "RevisionGUID")
    private UUID revisionGUID;

    @Column(name = "CreationDate")
    private LocalDateTime creationDate;

    @Column(name = "UserId")
    private Integer userId;

    @Column(name = "UserDisplayName")
    private String userDisplayName;

    @Column(name = "Comment")
    private String comment;

    @Column(name = "Text")
    private String text;

    @Column(name = "ContentLicense")
    private String contentLicense;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public Short getPostHistoryTypeId() {
        return postHistoryTypeId;
    }

    public void setPostHistoryTypeId(Short postHistoryTypeId) {
        this.postHistoryTypeId = postHistoryTypeId;
    }

    public Integer getPostId() {
        return postId;
    }

    public void setPostId(Integer postId) {
        this.postId = postId;
    }

    public UUID getRevisionGUID() {
        return revisionGUID;
    }

    public void setRevisionGUID(UUID revisionGUID) {
        this.revisionGUID = revisionGUID;
    }

    public LocalDateTime getCreationDate() {
        return creationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.creationDate = creationDate;
    }

    public Integer getUserId() {
        return userId;
    }

    public void setUserId(Integer userId) {
        this.userId = userId;
    }

    public String getUserDisplayName() {
        return userDisplayName;
    }

    public void setUserDisplayName(String userDisplayName) {
        this.userDisplayName = userDisplayName;
    }

    public String getComment() {
        return comment;
    }

    public void setComment(String comment) {
        this.comment = comment;
    }

    public String getText() {
        return text;
    }

    public void setText(String text) {
        this.text = text;
    }

    public String getContentLicense() {
        return contentLicense;
    }

    public void setContentLicense(String contentLicense) {
        this.contentLicense = contentLicense;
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
    private int id;

    @Column(name = "PostTypeId")
    private Short postTypeId;

    @Column(name = "AcceptedAnswerId")
    private Integer acceptedAnswerId;

    @Column(name = "ParentId")
    private Integer parentId;

    @Column(name = "CreationDate")
    private LocalDateTime creationDate;

    @Column(name = "DeletionDate")
    private LocalDateTime deletionDate;

    @Column(name = "Score")
    private Integer score;

    @Column(name = "ViewCount")
    private Integer viewCount;

    @Column(name = "Body")
    private String body;

    @Column(name = "OwnerUserId")
    private Integer ownerUserId;

    @Column(name = "OwnerDisplayName")
    private String ownerDisplayName;

    @Column(name = "LastEditorUserId")
    private Integer lastEditorUserId;

    @Column(name = "LastEditorDisplayName")
    private String lastEditorDisplayName;

    @Column(name = "LastEditDate")
    private LocalDateTime lastEditDate;

    @Column(name = "LastActivityDate")
    private LocalDateTime lastActivityDate;

    @Column(name = "Title")
    private String title;

    @Column(name = "Tags")
    private String tags;

    @Column(name = "AnswerCount")
    private Integer answerCount;

    @Column(name = "CommentCount")
    private Integer commentCount;

    @Column(name = "FavoriteCount")
    private Integer favoriteCount;

    @Column(name = "ClosedDate")
    private LocalDateTime closedDate;

    @Column(name = "CommunityOwnedDate")
    private LocalDateTime communityOwnedDate;

    @Column(name = "ContentLicense")
    private String contentLicense;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public Short getPostTypeId() {
        return postTypeId;
    }

    public void setPostTypeId(Short postTypeId) {
        this.postTypeId = postTypeId;
    }

    public Integer getAcceptedAnswerId() {
        return acceptedAnswerId;
    }

    public void setAcceptedAnswerId(Integer acceptedAnswerId) {
        this.acceptedAnswerId = acceptedAnswerId;
    }

    public Integer getParentId() {
        return parentId;
    }

    public void setParentId(Integer parentId) {
        this.parentId = parentId;
    }

    public LocalDateTime getCreationDate() {
        return creationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.creationDate = creationDate;
    }

    public LocalDateTime getDeletionDate() {
        return deletionDate;
    }

    public void setDeletionDate(LocalDateTime deletionDate) {
        this.deletionDate = deletionDate;
    }

    public Integer getScore() {
        return score;
    }

    public void setScore(Integer score) {
        this.score = score;
    }

    public Integer getViewCount() {
        return viewCount;
    }

    public void setViewCount(Integer viewCount) {
        this.viewCount = viewCount;
    }

    public String getBody() {
        return body;
    }

    public void setBody(String body) {
        this.body = body;
    }

    public Integer getOwnerUserId() {
        return ownerUserId;
    }

    public void setOwnerUserId(Integer ownerUserId) {
        this.ownerUserId = ownerUserId;
    }

    public String getOwnerDisplayName() {
        return ownerDisplayName;
    }

    public void setOwnerDisplayName(String ownerDisplayName) {
        this.ownerDisplayName = ownerDisplayName;
    }

    public Integer getLastEditorUserId() {
        return lastEditorUserId;
    }

    public void setLastEditorUserId(Integer lastEditorUserId) {
        this.lastEditorUserId = lastEditorUserId;
    }

    public String getLastEditorDisplayName() {
        return lastEditorDisplayName;
    }

    public void setLastEditorDisplayName(String lastEditorDisplayName) {
        this.lastEditorDisplayName = lastEditorDisplayName;
    }

    public LocalDateTime getLastEditDate() {
        return lastEditDate;
    }

    public void setLastEditDate(LocalDateTime lastEditDate) {
        this.lastEditDate = lastEditDate;
    }

    public LocalDateTime getLastActivityDate() {
        return lastActivityDate;
    }

    public void setLastActivityDate(LocalDateTime lastActivityDate) {
        this.lastActivityDate = lastActivityDate;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getTags() {
        return tags;
    }

    public void setTags(String tags) {
        this.tags = tags;
    }

    public Integer getAnswerCount() {
        return answerCount;
    }

    public void setAnswerCount(Integer answerCount) {
        this.answerCount = answerCount;
    }

    public Integer getCommentCount() {
        return commentCount;
    }

    public void setCommentCount(Integer commentCount) {
        this.commentCount = commentCount;
    }

    public Integer getFavoriteCount() {
        return favoriteCount;
    }

    public void setFavoriteCount(Integer favoriteCount) {
        this.favoriteCount = favoriteCount;
    }

    public LocalDateTime getClosedDate() {
        return closedDate;
    }

    public void setClosedDate(LocalDateTime closedDate) {
        this.closedDate = closedDate;
    }

    public LocalDateTime getCommunityOwnedDate() {
        return communityOwnedDate;
    }

    public void setCommunityOwnedDate(LocalDateTime communityOwnedDate) {
        this.communityOwnedDate = communityOwnedDate;
    }

    public String getContentLicense() {
        return contentLicense;
    }

    public void setContentLicense(String contentLicense) {
        this.contentLicense = contentLicense;
    }
}
```

FILE: sede41506.java | JavaQuery
```java
package Sede;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class sede41506 {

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

FILE: sede41506.sql | SqlQuery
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
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Sede, the namespace of the input files.",
    "The query sede41506 is written as native SQL, not JPQL. Hibernate's HQL does not support a derived table in the FROM clause, and the source uses a CTE and a two-level aggregation, so the T-SQL is kept verbatim. Its method therefore calls em.createNativeQuery and returns Query. No sede41506.jpql file is produced, because no JPQL equivalent exists; the SQL is given in sede41506.sql (SqlQuery role).",
    "The SQL text is embedded in the Java file as a text block, so the caller does not need to read the .sql file. The {{schema}} placeholder is written in the text block and in the @Table annotations.",
    "Result columns come back as Object[] in the order Authors, Answers, Percent. Authors and Answers are int, and Percent is a float returned as Double.",
    "TINYINT columns are mapped to Short rather than Byte, because SQL Server TINYINT ranges from 0 to 255 and Java byte cannot hold values above 127.",
    "UNIQUEIDENTIFIER is mapped to java.util.UUID, and DATETIME to java.time.LocalDateTime.",
    "Nullable columns are mapped to boxed types (Integer, Short, String, UUID, LocalDateTime). Id is a primitive int.",
    "Foreign keys are mapped as plain columns, not as associations, so the entities do not depend on each other's loading.",
    "Field names are camelCase, and the getters and setters keep the input property names (for example getPostTypeId). Every column is named explicitly with @Column.",
    "NVARCHAR(MAX) columns are mapped as plain String without @Lob, which reads them correctly through the SQL Server driver.",
    "The query class and its static method both have the name sede41506, as the file name requires.",
    "The model name is given as Claude (Anthropic) without a version number, because the exact version is not certain."
  ]
}
```