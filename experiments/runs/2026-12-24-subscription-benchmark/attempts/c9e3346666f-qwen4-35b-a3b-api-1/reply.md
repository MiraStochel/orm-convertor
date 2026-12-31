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
    @Column(name = "Id")
    private int id;

    @Column(name = "PostHistoryTypeId")
    private Byte postHistoryTypeId;

    @Column(name = "PostId")
    private Integer postId;

    @Column(name = "RevisionGUID")
    private UUID revisionGUID;

    @Column(name = "CreationDate")
    private LocalDateTime creationDate;

    @Column(name = "UserId")
    private Integer userId;

    @Column(name = "UserDisplayName", length = 40)
    private String userDisplayName;

    @Column(name = "Comment", length = 400)
    private String comment;

    @Column(name = "Text")
    private String text;

    @Column(name = "ContentLicense", length = 30)
    private String contentLicense;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public Byte getPostHistoryTypeId() {
        return postHistoryTypeId;
    }

    public void setPostHistoryTypeId(Byte postHistoryTypeId) {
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
    @Column(name = "Id")
    private int id;

    @Column(name = "PostTypeId")
    private Byte postTypeId;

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

    @Column(name = "OwnerDisplayName", length = 40)
    private String ownerDisplayName;

    @Column(name = "LastEditorUserId")
    private Integer lastEditorUserId;

    @Column(name = "LastEditorDisplayName", length = 40)
    private String lastEditorDisplayName;

    @Column(name = "LastEditDate")
    private LocalDateTime lastEditDate;

    @Column(name = "LastActivityDate")
    private LocalDateTime lastActivityDate;

    @Column(name = "Title", length = 250)
    private String title;

    @Column(name = "Tags", length = 4000)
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

    @Column(name = "ContentLicense", length = 30)
    private String contentLicense;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public Byte getPostTypeId() {
        return postTypeId;
    }

    public void setPostTypeId(Byte postTypeId) {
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
  "model": "Claude Opus 4.5 (extended thinking, high reasoning effort)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the form section shows `package Shop;` but states it is the namespace of the input where it has one; the input declares `namespace Sede;`, so every file uses `package Sede;`.",
    "The query is written as native T-SQL (em.createNativeQuery) because JPQL cannot express the CTE, the derived table (grouping PostHistory by PostId) nor a scalar subquery over a CTE in the select list; the SQL text of the input is kept verbatim, with `{{schema}}` in front of every table name, so the same rows come back.",
    "The native query is unmapped, so each row comes back as an Object[] of {Integer Authors, Integer Count(*), Double Percent}; no result class or SqlResultSetMapping is supplied.",
    "Type mapping choices: TINYINT -> Byte, INT -> int/Integer, UNIQUEIDENTIFIER -> java.util.UUID, DATETIME -> java.time.LocalDateTime, NVARCHAR/VARCHAR -> String with the lengths of the DDL where given and no length for NVARCHAR(MAX) (Body, Text); no @Lob, since no schema is generated and only reads matter.",
    "Every column is mapped only by scalar fields (no associations are mapped although the DDL declares the two foreign keys) and every column name is given explicitly with @Column(name = ...) so that no naming strategy can change it; the schema `{{schema}}` is given in each @Table.",
    "The query file is named after the query of the input (Sede41506), the class is Sede41506 and the method sede41506(EntityManager em); the query has no parameters, so nothing is set on the returned Query and the query is not executed.",
    "The entities take part in the persistence unit only as mapped classes; the translation neither creates nor alters any table and configures nothing."
  ]
}
```