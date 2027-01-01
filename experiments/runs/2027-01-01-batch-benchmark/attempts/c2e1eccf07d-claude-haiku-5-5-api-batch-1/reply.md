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
    private Integer Id;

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

    public Posts() {
    }

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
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

FILE: Users.java | JavaEntity
```java
package Sede;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Users", schema = "{{schema}}")
public class Users {

    @Id
    @Column(name = "Id", nullable = false)
    private Integer Id;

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

    public Users() {
    }

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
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

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Votes", schema = "{{schema}}")
public class Votes {

    @Id
    @Column(name = "Id", nullable = false)
    private Integer Id;

    @Column(name = "PostId")
    private Integer PostId;

    @Column(name = "VoteTypeId")
    private Byte VoteTypeId;

    @Column(name = "UserId")
    private Integer UserId;

    @Column(name = "CreationDate")
    private LocalDateTime CreationDate;

    @Column(name = "BountyAmount")
    private Integer BountyAmount;

    public Votes() {
    }

    public Integer getId() {
        return Id;
    }

    public void setId(Integer Id) {
        this.Id = Id;
    }

    public Integer getPostId() {
        return PostId;
    }

    public void setPostId(Integer PostId) {
        this.PostId = PostId;
    }

    public Byte getVoteTypeId() {
        return VoteTypeId;
    }

    public void setVoteTypeId(Byte VoteTypeId) {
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
        SELECT TOP 100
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
  "model": "Claude (Anthropic), exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Sede, taken from the namespace of the input.",
    "Each entity is mapped to its table in {{schema}} with scalar columns only. The foreign keys in the database are not mapped as associations, because the input models them as plain int properties and the only query is native SQL.",
    "Nullable columns map to wrapper types (Integer, Byte, LocalDateTime). TINYINT maps to Byte, DATETIME maps to LocalDateTime, and NVARCHAR/VARCHAR columns map to String without explicit JDBC type codes. The entities are not queried with string parameters, so the default string binding does not affect the results.",
    "Sede1159016 is translated as native SQL (em.createNativeQuery), because JPQL has no TOP, no RANK() OVER window function and no equivalent for the projection. Therefore there is no JpqlQuery file for this query.",
    "The Dapper parameters @MinReputation and @MinBountyNo become the named parameters :MinReputation and :MinBountyNo, set by setParameter with the Java int arguments. The method returns a jakarta.persistence.Query, and each row comes back as Object[] with the columns Rank and BountyTotal in that order.",
    "The SQL text is embedded in the Java file as a text block, because the translated code cannot read the .sql file at run time. The .sql file is a copy of the same statement.",
    "{{schema}} is written without brackets or quotes in the SQL text and in the @Table schema attributes. It is replaced with the real schema before compilation.",
    "The SQL statement is kept as in the input, including the column alias Rank, the join and grouping order, the filter Votes.UserId > -1, and the TOP 100 with ORDER BY. The result order is not compared.",
    "The queries run without a transaction and only read data. No persistence.xml, configuration or connection string is provided, as the task requires."
  ]
}
```