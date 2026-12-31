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
@Table(name = "\"PostHistory\"", schema = "\"{{schema}}\"")
public class PostHistory {

    @Id
    @Column(name = "\"Id\"")
    private int Id;

    @Column(name = "\"PostHistoryTypeId\"")
    private Byte PostHistoryTypeId;

    @Column(name = "\"PostId\"")
    private Integer PostId;

    @Column(name = "\"RevisionGUID\"")
    private UUID RevisionGUID;

    @Column(name = "\"CreationDate\"")
    private LocalDateTime CreationDate;

    @Column(name = "\"UserId\"")
    private Integer UserId;

    @Column(name = "\"UserDisplayName\"")
    private String UserDisplayName;

    @Column(name = "\"Comment\"")
    private String Comment;

    @Column(name = "\"Text\"")
    private String Text;

    @Column(name = "\"ContentLicense\"")
    private String ContentLicense;

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public Byte getPostHistoryTypeId() {
        return PostHistoryTypeId;
    }

    public void setPostHistoryTypeId(Byte postHistoryTypeId) {
        PostHistoryTypeId = postHistoryTypeId;
    }

    public Integer getPostId() {
        return PostId;
    }

    public void setPostId(Integer postId) {
        PostId = postId;
    }

    public UUID getRevisionGUID() {
        return RevisionGUID;
    }

    public void setRevisionGUID(UUID revisionGUID) {
        RevisionGUID = revisionGUID;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        CreationDate = creationDate;
    }

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer userId) {
        UserId = userId;
    }

    public String getUserDisplayName() {
        return UserDisplayName;
    }

    public void setUserDisplayName(String userDisplayName) {
        UserDisplayName = userDisplayName;
    }

    public String getComment() {
        return Comment;
    }

    public void setComment(String comment) {
        Comment = comment;
    }

    public String getText() {
        return Text;
    }

    public void setText(String text) {
        Text = text;
    }

    public String getContentLicense() {
        return ContentLicense;
    }

    public void setContentLicense(String contentLicense) {
        ContentLicense = contentLicense;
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
@Table(name = "\"Posts\"", schema = "\"{{schema}}\"")
public class Posts {

    @Id
    @Column(name = "\"Id\"")
    private int Id;

    @Column(name = "\"PostTypeId\"")
    private Byte PostTypeId;

    @Column(name = "\"AcceptedAnswerId\"")
    private Integer AcceptedAnswerId;

    @Column(name = "\"ParentId\"")
    private Integer ParentId;

    @Column(name = "\"CreationDate\"")
    private LocalDateTime CreationDate;

    @Column(name = "\"DeletionDate\"")
    private LocalDateTime DeletionDate;

    @Column(name = "\"Score\"")
    private Integer Score;

    @Column(name = "\"ViewCount\"")
    private Integer ViewCount;

    @Column(name = "\"Body\"")
    private String Body;

    @Column(name = "\"OwnerUserId\"")
    private Integer OwnerUserId;

    @Column(name = "\"OwnerDisplayName\"")
    private String OwnerDisplayName;

    @Column(name = "\"LastEditorUserId\"")
    private Integer LastEditorUserId;

    @Column(name = "\"LastEditorDisplayName\"")
    private String LastEditorDisplayName;

    @Column(name = "\"LastEditDate\"")
    private LocalDateTime LastEditDate;

    @Column(name = "\"LastActivityDate\"")
    private LocalDateTime LastActivityDate;

    @Column(name = "\"Title\"")
    private String Title;

    @Column(name = "\"Tags\"")
    private String Tags;

    @Column(name = "\"AnswerCount\"")
    private Integer AnswerCount;

    @Column(name = "\"CommentCount\"")
    private Integer CommentCount;

    @Column(name = "\"FavoriteCount\"")
    private Integer FavoriteCount;

    @Column(name = "\"ClosedDate\"")
    private LocalDateTime ClosedDate;

    @Column(name = "\"CommunityOwnedDate\"")
    private LocalDateTime CommunityOwnedDate;

    @Column(name = "\"ContentLicense\"")
    private String ContentLicense;

    public int getId() {
        return Id;
    }

    public void setId(int id) {
        Id = id;
    }

    public Byte getPostTypeId() {
        return PostTypeId;
    }

    public void setPostTypeId(Byte postTypeId) {
        PostTypeId = postTypeId;
    }

    public Integer getAcceptedAnswerId() {
        return AcceptedAnswerId;
    }

    public void setAcceptedAnswerId(Integer acceptedAnswerId) {
        AcceptedAnswerId = acceptedAnswerId;
    }

    public Integer getParentId() {
        return ParentId;
    }

    public void setParentId(Integer parentId) {
        ParentId = parentId;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        CreationDate = creationDate;
    }

    public LocalDateTime getDeletionDate() {
        return DeletionDate;
    }

    public void setDeletionDate(LocalDateTime deletionDate) {
        DeletionDate = deletionDate;
    }

    public Integer getScore() {
        return Score;
    }

    public void setScore(Integer score) {
        Score = score;
    }

    public Integer getViewCount() {
        return ViewCount;
    }

    public void setViewCount(Integer viewCount) {
        ViewCount = viewCount;
    }

    public String getBody() {
        return Body;
    }

    public void setBody(String body) {
        Body = body;
    }

    public Integer getOwnerUserId() {
        return OwnerUserId;
    }

    public void setOwnerUserId(Integer ownerUserId) {
        OwnerUserId = ownerUserId;
    }

    public String getOwnerDisplayName() {
        return OwnerDisplayName;
    }

    public void setOwnerDisplayName(String ownerDisplayName) {
        OwnerDisplayName = ownerDisplayName;
    }

    public Integer getLastEditorUserId() {
        return LastEditorUserId;
    }

    public void setLastEditorUserId(Integer lastEditorUserId) {
        LastEditorUserId = lastEditorUserId;
    }

    public String getLastEditorDisplayName() {
        return LastEditorDisplayName;
    }

    public void setLastEditorDisplayName(String lastEditorDisplayName) {
        LastEditorDisplayName = lastEditorDisplayName;
    }

    public LocalDateTime getLastEditDate() {
        return LastEditDate;
    }

    public void setLastEditDate(LocalDateTime lastEditDate) {
        LastEditDate = lastEditDate;
    }

    public LocalDateTime getLastActivityDate() {
        return LastActivityDate;
    }

    public void setLastActivityDate(LocalDateTime lastActivityDate) {
        LastActivityDate = lastActivityDate;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String title) {
        Title = title;
    }

    public String getTags() {
        return Tags;
    }

    public void setTags(String tags) {
        Tags = tags;
    }

    public Integer getAnswerCount() {
        return AnswerCount;
    }

    public void setAnswerCount(Integer answerCount) {
        AnswerCount = answerCount;
    }

    public Integer getCommentCount() {
        return CommentCount;
    }

    public void setCommentCount(Integer commentCount) {
        CommentCount = commentCount;
    }

    public Integer getFavoriteCount() {
        return FavoriteCount;
    }

    public void setFavoriteCount(Integer favoriteCount) {
        FavoriteCount = favoriteCount;
    }

    public LocalDateTime getClosedDate() {
        return ClosedDate;
    }

    public void setClosedDate(LocalDateTime closedDate) {
        ClosedDate = closedDate;
    }

    public LocalDateTime getCommunityOwnedDate() {
        return CommunityOwnedDate;
    }

    public void setCommunityOwnedDate(LocalDateTime communityOwnedDate) {
        CommunityOwnedDate = communityOwnedDate;
    }

    public String getContentLicense() {
        return ContentLicense;
    }

    public void setContentLicense(String contentLicense) {
        ContentLicense = contentLicense;
    }
}
```

FILE: Sede41506.java | JavaQuery
```java
package Sede;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Sede41506 {

    public static Query sede41506(EntityManager em) {
        return em.createNativeQuery("""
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
                """);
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Sede determines the Java package Sede.",
    "The query class is Sede41506, matching the input query file stem, and its method is named sede41506, matching the query identifier in the caller description.",
    "Identifiers in entity annotations are explicitly quoted so Hibernate's default physical naming strategy does not insert underscores or otherwise change the existing SQL Server table and column names.",
    "The query is implemented as native T-SQL because it uses a CTE, SQL Server COUNT DISTINCT behavior, FLOAT division, and ROUND to one decimal place; the native query returns the three projection columns as an Object[].",
    "SQL Server TINYINT, UNIQUEIDENTIFIER, DATETIME, INT, and string columns are represented by Byte, UUID, LocalDateTime, Integer, and String respectively."
  ]
}
```