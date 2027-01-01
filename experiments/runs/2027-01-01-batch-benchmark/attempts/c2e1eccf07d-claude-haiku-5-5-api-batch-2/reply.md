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

    public Short getPostTypeId() {
        return PostTypeId;
    }

    public void setPostTypeId(Short PostTypeId) {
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

FILE: Users.java | JavaEntity
```java
package Sede;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Users", schema = "{{schema}}")
public class Users {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "Reputation")
    private Integer Reputation;

    @Column(name = "CreationDate")
    private LocalDateTime CreationDate;

    @Column(name = "DisplayName")
    private String DisplayName;

    @Column(name = "LastAccessDate")
    private LocalDateTime LastAccessDate;

    @Column(name = "WebsiteUrl")
    private String WebsiteUrl;

    @Column(name = "Location")
    private String Location;

    @Column(name = "AboutMe")
    private String AboutMe;

    @Column(name = "Views")
    private Integer Views;

    @Column(name = "UpVotes")
    private Integer UpVotes;

    @Column(name = "DownVotes")
    private Integer DownVotes;

    @Column(name = "ProfileImageUrl")
    private String ProfileImageUrl;

    @Column(name = "EmailHash")
    private String EmailHash;

    @Column(name = "AccountId")
    private Integer AccountId;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public Integer getReputation() {
        return Reputation;
    }

    public void setReputation(Integer Reputation) {
        this.Reputation = Reputation;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }

    public String getDisplayName() {
        return DisplayName;
    }

    public void setDisplayName(String DisplayName) {
        this.DisplayName = DisplayName;
    }

    public LocalDateTime getLastAccessDate() {
        return LastAccessDate;
    }

    public void setLastAccessDate(LocalDateTime LastAccessDate) {
        this.LastAccessDate = LastAccessDate;
    }

    public String getWebsiteUrl() {
        return WebsiteUrl;
    }

    public void setWebsiteUrl(String WebsiteUrl) {
        this.WebsiteUrl = WebsiteUrl;
    }

    public String getLocation() {
        return Location;
    }

    public void setLocation(String Location) {
        this.Location = Location;
    }

    public String getAboutMe() {
        return AboutMe;
    }

    public void setAboutMe(String AboutMe) {
        this.AboutMe = AboutMe;
    }

    public Integer getViews() {
        return Views;
    }

    public void setViews(Integer Views) {
        this.Views = Views;
    }

    public Integer getUpVotes() {
        return UpVotes;
    }

    public void setUpVotes(Integer UpVotes) {
        this.UpVotes = UpVotes;
    }

    public Integer getDownVotes() {
        return DownVotes;
    }

    public void setDownVotes(Integer DownVotes) {
        this.DownVotes = DownVotes;
    }

    public String getProfileImageUrl() {
        return ProfileImageUrl;
    }

    public void setProfileImageUrl(String ProfileImageUrl) {
        this.ProfileImageUrl = ProfileImageUrl;
    }

    public String getEmailHash() {
        return EmailHash;
    }

    public void setEmailHash(String EmailHash) {
        this.EmailHash = EmailHash;
    }

    public Integer getAccountId() {
        return AccountId;
    }

    public void setAccountId(Integer AccountId) {
        this.AccountId = AccountId;
    }
}
```

FILE: Votes.java | JavaEntity
```java
package Sede;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Votes", schema = "{{schema}}")
public class Votes {

    @Id
    @Column(name = "Id", nullable = false)
    private int Id;

    @Column(name = "PostId")
    private Integer PostId;

    @Column(name = "VoteTypeId")
    private Short VoteTypeId;

    @Column(name = "UserId")
    private Integer UserId;

    @Column(name = "CreationDate")
    private LocalDateTime CreationDate;

    @Column(name = "BountyAmount")
    private Integer BountyAmount;

    public int getId() {
        return Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public Integer getPostId() {
        return PostId;
    }

    public void setPostId(Integer PostId) {
        this.PostId = PostId;
    }

    public Short getVoteTypeId() {
        return VoteTypeId;
    }

    public void setVoteTypeId(Short VoteTypeId) {
        this.VoteTypeId = VoteTypeId;
    }

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer UserId) {
        this.UserId = UserId;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }

    public Integer getBountyAmount() {
        return BountyAmount;
    }

    public void setBountyAmount(Integer BountyAmount) {
        this.BountyAmount = BountyAmount;
    }
}
```

FILE: Sede1159016.java | JavaQuery
```java
package Sede;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Sede1159016 {

    private static final String SQL = """
        SELECT  TOP 100
        RANK() OVER (ORDER BY SUM(Votes.BountyAmount) DESC) AS Rank,
          SUM(Votes.BountyAmount) AS BountyTotal
        FROM
          {{schema}}.Votes
          INNER JOIN {{schema}}.Users ON Votes.UserId = Users.Id
          LEFT JOIN {{schema}}.Posts questions ON Votes.PostId = questions.Id
        WHERE
          Votes.VoteTypeId = 8
          AND Votes.UserId > -1
          AND Users.Reputation > :MinReputation
        GROUP BY
          Votes.UserId,
          Users.Id
        HAVING
          COUNT(Votes.BountyAmount) >= :MinBountyNo
        ORDER BY
          SUM(Votes.BountyAmount) DESC
        """;

    public static Query sede1159016(EntityManager em, int MinReputation, int MinBountyNo) {
        return em.createNativeQuery(SQL)
                .setParameter("MinReputation", MinReputation)
                .setParameter("MinBountyNo", MinBountyNo);
    }
}
```

FILE: Sede1159016.sql | SqlQuery
```sql
SELECT  TOP 100
RANK() OVER (ORDER BY SUM(Votes.BountyAmount) DESC) AS Rank,
  SUM(Votes.BountyAmount) AS BountyTotal
FROM
  {{schema}}.Votes
  INNER JOIN {{schema}}.Users ON Votes.UserId = Users.Id
  LEFT JOIN {{schema}}.Posts questions ON Votes.PostId = questions.Id
WHERE
  Votes.VoteTypeId = 8
  AND Votes.UserId > -1
  AND Users.Reputation > :MinReputation
GROUP BY
  Votes.UserId,
  Users.Id
HAVING
  COUNT(Votes.BountyAmount) >= :MinBountyNo
ORDER BY
  SUM(Votes.BountyAmount) DESC
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Sede, the namespace of the input classes, so the file-level package line is package Sede; and not Shop.",
    "The query sede1159016 is translated as native SQL (em.createNativeQuery), because its RANK() OVER window, TOP 100 and T-SQL named parameters are not expressible faithfully in JPQL. Therefore no JpqlQuery file is written for it; the SQL statement is given as the SqlQuery file Sede1159016.sql.",
    "The SQL statement uses :MinReputation and :MinBountyNo instead of @MinReputation and @MinBountyNo, because Hibernate binds named parameters in the :name form; the parameter names are unchanged.",
    "TOP 100 is kept inside the SQL text instead of being replaced by setMaxResults(100), so the row limit is applied by SQL Server exactly as in the source.",
    "The SQL text is held as a Java text block in Sede1159016.java, because the caller compiles the Java file on its own and no resource is loaded at run time.",
    "The Java class is Sede1159016 (named after the file) and the method is sede1159016 (named after the query as the caller calls it); the method returns a raw jakarta.persistence.Query, which yields Object[] rows.",
    "The JPQL-style file name for a method is not used, since the query is native; the method name is kept as given.",
    "The input column TINYINT (C# byte?) is mapped to Java Short rather than Byte, because a Java byte cannot hold the full unsigned range 0 to 255 of SQL Server TINYINT.",
    "DATETIME columns (C# DateTime?) are mapped to java.time.LocalDateTime.",
    "Nullable SQL columns are mapped to Java wrapper types (Integer, Short, LocalDateTime, String); the primary key Id is a primitive int.",
    "Fields keep the names of the input properties (for example Id, PostTypeId), with getters and setters named get/set followed by the property name.",
    "Every @Table annotation and the SQL text use the placeholder {{schema}} as the schema; the column names are given explicitly with @Column(name = ...) and equal the input property names.",
    "The entity classes have no relationships, because the foreign keys in the input tables are mapped as plain integer columns to keep the mapping identical to the tables; the query does not use entity associations.",
    "The entities are mapped only for completeness; the query does not depend on them and uses no entity-level fetch or lazy loading.",
    "No JPQL file, no persistence.xml and no configuration are written, as the rules require."
  ]
}
```