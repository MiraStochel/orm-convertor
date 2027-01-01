FILE: PostHistory.java | JavaEntity
```java
package Sede;

import java.time.LocalDateTime;
import java.util.UUID;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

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

    @Column(name = "UserDisplayName")
    private String UserDisplayName;

    @Column(name = "Comment")
    private String Comment;

    @Column(name = "Text")
    private String Text;

    @Column(name = "ContentLicense")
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

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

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

    @Column(name = "OwnerDisplayName")
    private String OwnerDisplayName;

    @Column(name = "LastEditorUserId")
    private Integer LastEditorUserId;

    @Column(name = "LastEditorDisplayName")
    private String LastEditorDisplayName;

    @Column(name = "LastEditDate")
    private LocalDateTime LastEditDate;

    @Column(name = "LastActivityDate")
    private LocalDateTime LastActivityDate;

    @Column(name = "Title")
    private String Title;

    @Column(name = "Tags")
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

    @Column(name = "ContentLicense")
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

    public static Query sede41506(EntityManager em) {
        String sql = """
            WITH TotalAnswers AS (
                SELECT Cast(Count(*) AS FLOAT) AS Count
                FROM [{{schema}}].[Posts]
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
                FROM [{{schema}}].[PostHistory]
                WHERE PostHistoryTypeId = 5
                   OR PostHistoryTypeId = 2
                GROUP BY PostId
              ) AS a
            INNER JOIN [{{schema}}].[Posts] p ON p.Id = a.PostId
            WHERE p.PostTypeId = 2
              AND p.CommunityOwnedDate IS NULL
            GROUP BY a.Authors
            ORDER BY Authors
            """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: Sede41506.sql | SqlQuery
```sql
WITH TotalAnswers AS (
    SELECT Cast(Count(*) AS FLOAT) AS Count
    FROM [{{schema}}].[Posts]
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
    FROM [{{schema}}].[PostHistory]
    WHERE PostHistoryTypeId = 5
       OR PostHistoryTypeId = 2
    GROUP BY PostId
  ) AS a
INNER JOIN [{{schema}}].[Posts] p ON p.Id = a.PostId
WHERE p.PostTypeId = 2
  AND p.CommunityOwnedDate IS NULL
GROUP BY a.Authors
ORDER BY Authors
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Sede, the namespace of the input, not the Shop example in the instructions.",
    "The query Sede41506 is written as native SQL (createNativeQuery) because its CTE and its derived table in FROM cannot be expressed in JPQL. It therefore has a JavaQuery file and a SqlQuery file, and no JpqlQuery file. The method returns Query and the rows come back as Object[] in the order Authors, Answers, Percent.",
    "The SQL text is embedded in the Java file as a text block and is identical to Sede41506.sql, with every table written as [{{schema}}].[Table]. Bracketing the schema is assumed to be safe for the real schema name.",
    "Foreign keys (PostHistory.PostId, Posts.AcceptedAnswerId) are mapped as plain columns, not as associations, so no extra joins or lazy loading occur and the rows are the same as in the source.",
    "int maps to primitive int for the non-null Id columns; nullable int columns map to Integer.",
    "TINYINT columns map to Byte. SQL Server tinyint holds 0 to 255 and Java byte holds -128 to 127, so values above 127 would not fit. The data is assumed to stay within 0 to 127, as in the Stack Overflow style values of this schema.",
    "UNIQUEIDENTIFIER maps to java.util.UUID and DATETIME maps to java.time.LocalDateTime. Both are read by the SQL Server JDBC driver without conversion.",
    "NVARCHAR(MAX) columns (PostHistory.Text, Posts.Body) map to String without @Lob, because the SQL Server driver reads them with getString.",
    "Fields, getters and setters keep the property names of the input (PascalCase), as the rules ask. Column names equal the property names, so the default physical naming strategy is not relied upon and each column is named explicitly.",
    "Id columns are assigned by the application: no @GeneratedValue is used, because the input sets the keys and the schema defines no identity.",
    "The class names Sede41506 (file and class) and sede41506 (method) differ only in case, as the input gives them.",
    "The projection types are assumed to be Integer for Authors and Answers (SQL int from COUNT) and Double for Percent (SQL float from ROUND), as the driver returns them."
  ]
}
```