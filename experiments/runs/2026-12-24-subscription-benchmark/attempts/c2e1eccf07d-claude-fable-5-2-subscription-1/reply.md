FILE: Posts.java | JavaEntity
```java
package Sede;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity(name = "Posts")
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

    public Posts() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public Short getPostTypeId() {
        return this.PostTypeId;
    }

    public void setPostTypeId(Short PostTypeId) {
        this.PostTypeId = PostTypeId;
    }

    public Integer getAcceptedAnswerId() {
        return this.AcceptedAnswerId;
    }

    public void setAcceptedAnswerId(Integer AcceptedAnswerId) {
        this.AcceptedAnswerId = AcceptedAnswerId;
    }

    public Integer getParentId() {
        return this.ParentId;
    }

    public void setParentId(Integer ParentId) {
        this.ParentId = ParentId;
    }

    public LocalDateTime getCreationDate() {
        return this.CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }

    public LocalDateTime getDeletionDate() {
        return this.DeletionDate;
    }

    public void setDeletionDate(LocalDateTime DeletionDate) {
        this.DeletionDate = DeletionDate;
    }

    public Integer getScore() {
        return this.Score;
    }

    public void setScore(Integer Score) {
        this.Score = Score;
    }

    public Integer getViewCount() {
        return this.ViewCount;
    }

    public void setViewCount(Integer ViewCount) {
        this.ViewCount = ViewCount;
    }

    public String getBody() {
        return this.Body;
    }

    public void setBody(String Body) {
        this.Body = Body;
    }

    public Integer getOwnerUserId() {
        return this.OwnerUserId;
    }

    public void setOwnerUserId(Integer OwnerUserId) {
        this.OwnerUserId = OwnerUserId;
    }

    public String getOwnerDisplayName() {
        return this.OwnerDisplayName;
    }

    public void setOwnerDisplayName(String OwnerDisplayName) {
        this.OwnerDisplayName = OwnerDisplayName;
    }

    public Integer getLastEditorUserId() {
        return this.LastEditorUserId;
    }

    public void setLastEditorUserId(Integer LastEditorUserId) {
        this.LastEditorUserId = LastEditorUserId;
    }

    public String getLastEditorDisplayName() {
        return this.LastEditorDisplayName;
    }

    public void setLastEditorDisplayName(String LastEditorDisplayName) {
        this.LastEditorDisplayName = LastEditorDisplayName;
    }

    public LocalDateTime getLastEditDate() {
        return this.LastEditDate;
    }

    public void setLastEditDate(LocalDateTime LastEditDate) {
        this.LastEditDate = LastEditDate;
    }

    public LocalDateTime getLastActivityDate() {
        return this.LastActivityDate;
    }

    public void setLastActivityDate(LocalDateTime LastActivityDate) {
        this.LastActivityDate = LastActivityDate;
    }

    public String getTitle() {
        return this.Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public String getTags() {
        return this.Tags;
    }

    public void setTags(String Tags) {
        this.Tags = Tags;
    }

    public Integer getAnswerCount() {
        return this.AnswerCount;
    }

    public void setAnswerCount(Integer AnswerCount) {
        this.AnswerCount = AnswerCount;
    }

    public Integer getCommentCount() {
        return this.CommentCount;
    }

    public void setCommentCount(Integer CommentCount) {
        this.CommentCount = CommentCount;
    }

    public Integer getFavoriteCount() {
        return this.FavoriteCount;
    }

    public void setFavoriteCount(Integer FavoriteCount) {
        this.FavoriteCount = FavoriteCount;
    }

    public LocalDateTime getClosedDate() {
        return this.ClosedDate;
    }

    public void setClosedDate(LocalDateTime ClosedDate) {
        this.ClosedDate = ClosedDate;
    }

    public LocalDateTime getCommunityOwnedDate() {
        return this.CommunityOwnedDate;
    }

    public void setCommunityOwnedDate(LocalDateTime CommunityOwnedDate) {
        this.CommunityOwnedDate = CommunityOwnedDate;
    }

    public String getContentLicense() {
        return this.ContentLicense;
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

@Entity(name = "Users")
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

    public Users() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public Integer getReputation() {
        return this.Reputation;
    }

    public void setReputation(Integer Reputation) {
        this.Reputation = Reputation;
    }

    public LocalDateTime getCreationDate() {
        return this.CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }

    public String getDisplayName() {
        return this.DisplayName;
    }

    public void setDisplayName(String DisplayName) {
        this.DisplayName = DisplayName;
    }

    public LocalDateTime getLastAccessDate() {
        return this.LastAccessDate;
    }

    public void setLastAccessDate(LocalDateTime LastAccessDate) {
        this.LastAccessDate = LastAccessDate;
    }

    public String getWebsiteUrl() {
        return this.WebsiteUrl;
    }

    public void setWebsiteUrl(String WebsiteUrl) {
        this.WebsiteUrl = WebsiteUrl;
    }

    public String getLocation() {
        return this.Location;
    }

    public void setLocation(String Location) {
        this.Location = Location;
    }

    public String getAboutMe() {
        return this.AboutMe;
    }

    public void setAboutMe(String AboutMe) {
        this.AboutMe = AboutMe;
    }

    public Integer getViews() {
        return this.Views;
    }

    public void setViews(Integer Views) {
        this.Views = Views;
    }

    public Integer getUpVotes() {
        return this.UpVotes;
    }

    public void setUpVotes(Integer UpVotes) {
        this.UpVotes = UpVotes;
    }

    public Integer getDownVotes() {
        return this.DownVotes;
    }

    public void setDownVotes(Integer DownVotes) {
        this.DownVotes = DownVotes;
    }

    public String getProfileImageUrl() {
        return this.ProfileImageUrl;
    }

    public void setProfileImageUrl(String ProfileImageUrl) {
        this.ProfileImageUrl = ProfileImageUrl;
    }

    public String getEmailHash() {
        return this.EmailHash;
    }

    public void setEmailHash(String EmailHash) {
        this.EmailHash = EmailHash;
    }

    public Integer getAccountId() {
        return this.AccountId;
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

@Entity(name = "Votes")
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

    public Votes() {
    }

    public int getId() {
        return this.Id;
    }

    public void setId(int Id) {
        this.Id = Id;
    }

    public Integer getPostId() {
        return this.PostId;
    }

    public void setPostId(Integer PostId) {
        this.PostId = PostId;
    }

    public Short getVoteTypeId() {
        return this.VoteTypeId;
    }

    public void setVoteTypeId(Short VoteTypeId) {
        this.VoteTypeId = VoteTypeId;
    }

    public Integer getUserId() {
        return this.UserId;
    }

    public void setUserId(Integer UserId) {
        this.UserId = UserId;
    }

    public LocalDateTime getCreationDate() {
        return this.CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }

    public Integer getBountyAmount() {
        return this.BountyAmount;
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

    private static final String JPQL =
            "select rank() over (order by sum(v.BountyAmount) desc) as Rank, "
            + "cast(sum(v.BountyAmount) as Integer) as BountyTotal "
            + "from Votes v "
            + "join Users u on v.UserId = u.Id "
            + "left join Posts questions on v.PostId = questions.Id "
            + "where v.VoteTypeId = 8 "
            + "and v.UserId > -1 "
            + "and u.Reputation > :MinReputation "
            + "group by v.UserId, u.Id "
            + "having count(v.BountyAmount) >= :MinBountyNo "
            + "order by sum(v.BountyAmount) desc "
            + "fetch first 100 rows only";

    public static Query sede1159016(EntityManager em, int MinReputation, int MinBountyNo) {
        Query query = em.createQuery(JPQL);
        query.setParameter("MinReputation", Integer.valueOf(MinReputation));
        query.setParameter("MinBountyNo", Long.valueOf((long) MinBountyNo));
        return query;
    }
}
```

FILE: Sede1159016.jpql | JpqlQuery
```
select rank() over (order by sum(v.BountyAmount) desc) as Rank,
       cast(sum(v.BountyAmount) as Integer) as BountyTotal
from Votes v
     join Users u on v.UserId = u.Id
     left join Posts questions on v.PostId = questions.Id
where v.VoteTypeId = 8
  and v.UserId > -1
  and u.Reputation > :MinReputation
group by v.UserId, u.Id
having count(v.BountyAmount) >= :MinBountyNo
order by sum(v.BountyAmount) desc
fetch first 100 rows only
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface describing the agent identity, the model name and ID, the local environment (working directory, platform, shell, OS version) and today's date; none of it was used for the translation, apart from the model name given in this report.",
    "An automatically attached system reminder holding the user's email address; ignored and not reproduced."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 7 and its SQL Server dialect.",
    "The package is `Sede`, the namespace of the input, in place of the `Shop` of the example.",
    "The query class is `Sede1159016` (named after the source file), its static method is `sede1159016` (the query name the caller uses), and the JPQL file is `Sede1159016.jpql`.",
    "Entity fields keep the PascalCase property names of the input (`Id`, `BountyAmount`, ...) and are mapped by field access, so the JPQL paths use those spellings; every column name is given explicitly in `@Column`.",
    "TINYINT columns (C# `byte?`) are mapped to `java.lang.Short`, because T-SQL TINYINT is unsigned 0-255 and does not fit a signed Java `byte`.",
    "DATETIME columns are mapped to `java.time.LocalDateTime`; NVARCHAR and VARCHAR columns to `String` without `@Nationalized`.",
    "The foreign keys are kept as plain scalar columns, as in the input, with no association mappings; the joins are entity joins with explicit ON conditions.",
    "`TOP 100` is written as the HQL clause `fetch first 100 rows only`, which the SQL Server dialect renders as `top(...)` when there is no offset.",
    "The source query is nondeterministic about which tied rows fall inside the TOP 100, but tied rows have identical (Rank, BountyTotal) values, so the compared set of rows is the same either way.",
    "`RANK() OVER (ORDER BY SUM(...) DESC)` is written as the HQL window function `rank() over (order by sum(...) desc)`; no null precedence is specified, so SQL Server's native NULL ordering applies as in the source.",
    "`Rank` comes back as `Long` (T-SQL BIGINT).",
    "`BountyTotal` is wrapped in `cast(... as Integer)` so that it comes back as `Integer`, the type of T-SQL SUM(INT), instead of the `Long` that HQL gives `sum` of an Integer attribute; the value is unchanged.",
    "The LEFT JOIN to Posts is kept for fidelity; it joins on the primary key of Posts and so neither multiplies nor removes rows.",
    "`MinBountyNo` is bound as a `Long`, because it is compared with `count(...)`, which HQL types as Long; `MinReputation` is bound as an `Integer`.",
    "The select aliases `Rank` and `BountyTotal` are kept in the JPQL; the rows are returned as `Object[]` in the order Rank, BountyTotal."
  ]
}
```