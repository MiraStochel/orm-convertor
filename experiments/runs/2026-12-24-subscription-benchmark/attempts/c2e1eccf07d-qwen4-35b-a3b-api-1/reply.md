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
    @Column(name = "Id")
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
    @Column(name = "Id")
    private int Id;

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

    public static Query sede1159016(EntityManager em, int MinReputation, int MinBountyNo) {
        String sql = """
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
        Query query = em.createNativeQuery(sql);
        query.setParameter("MinReputation", MinReputation);
        query.setParameter("MinBountyNo", MinBountyNo);
        return query;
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
  "model": "Claude Opus 4.5 (claude-opus-4-5-20251101)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The instruction text shows 'package Shop;' only as a placeholder; the input namespace is 'Sede', so every file uses 'package Sede;'.",
    "The query file is named after the input file ('Sede1159016.sql' -> 'Sede1159016.java', class Sede1159016) and its single static method is named 'sede1159016' as the calling section gives it.",
    "The query is issued as native SQL (em.createNativeQuery) because the source uses TOP 100, the window function RANK() OVER and GROUP BY/HAVING, which JPQL cannot express; therefore there is no .jpql file, only the .sql file of the statement as executed.",
    "The T-SQL variables @MinReputation and @MinBountyNo were turned into JPA named parameters :MinReputation and :MinBountyNo and are bound by name, keeping the parameter names of the input; the method parameter names are MinReputation and MinBountyNo (int) in that order.",
    "The projection is returned as a jakarta.persistence.Query; a Hibernate native query with two selection items yields one Object[] per row with Rank first (bigint from RANK(), i.e. Long) and BountyTotal second (int from SUM(BountyAmount), i.e. Integer).",
    "Column and table names are written explicitly with the original casing and the schema '{{schema}}' in every @Table/@Column, and it is assumed that the default implicit and physical naming strategies leave explicitly specified identifiers unchanged.",
    "Type mapping: INT -> int (non-null key) / Integer, TINYINT (byte?) -> Byte, DATETIME -> java.time.LocalDateTime, NVARCHAR/VARCHAR -> String. The NVARCHAR(MAX) columns carry no length and no @Lob, since no schema generation or validation takes place and reading them into String works regardless.",
    "No relationships or navigational properties are mapped: the input classes hold only scalar properties, so the foreign keys of the database are not represented.",
    "The statement is kept byte-for-byte in meaning (same TOP 100, same predicates, same grouping, ordering and joins); the non-deterministic choice of rows made by TOP 100 without TIES is inherited from the source query."
  ]
}
```