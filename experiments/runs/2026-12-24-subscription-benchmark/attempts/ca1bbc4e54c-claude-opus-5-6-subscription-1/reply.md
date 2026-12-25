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

@Entity(name = "Posts")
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

FILE: Sede954670.java | JavaQuery
```java
package Sede;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Sede954670 {

    public static Query sede954670(EntityManager em, Integer UserID) {
        String jpql = """
                SELECT p.OwnerUserId, p.OwnerDisplayName, p.Id
                FROM Posts p
                WHERE p.OwnerUserId = :UserID
                  AND p.PostTypeId = 1
                """;
        return em.createQuery(jpql)
                .setParameter("UserID", UserID);
    }
}
```

FILE: Sede954670.jpql | JpqlQuery
```jpql
SELECT p.OwnerUserId, p.OwnerDisplayName, p.Id
FROM Posts p
WHERE p.OwnerUserId = :UserID
  AND p.PostTypeId = 1
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt (agent identity, a note on time estimates, general handling instructions); it was not used for the translation.",
    "The interface supplied the user's email address; it was ignored.",
    "The interface supplied environment details (working directory, platform, shell, operating system version, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "The Java package is Sede, the namespace of the input, in place of the example package Shop.",
    "The query class and its files are named Sede954670 after the source file, and the method is named sede954670 as in the section on how the query is called.",
    "The entity's persistent fields keep the exact spelling of the C# properties (for example OwnerUserId), with field access, so the JPQL uses the same names.",
    "PostTypeId (TINYINT, byte? in C#) is mapped to Short, because the Java byte is signed and cannot hold 128 to 255.",
    "DATETIME columns are mapped to java.time.LocalDateTime, because they carry no time zone.",
    "The key Id is mapped to the wrapper type Integer; the other nullable integer columns are Integer as well.",
    "The foreign key on AcceptedAnswerId is mapped as a plain column without a relationship, because the input class has no navigation property.",
    "The parameter UserID is declared as Integer, which accepts both an int and an Integer argument.",
    "The code was not compiled or run."
  ]
}
```