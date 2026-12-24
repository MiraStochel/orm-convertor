FILE: Posts.java | JavaEntity
```java
package Sede;

import java.time.LocalDateTime;

public class Posts {

    private int Id;
    private Short PostTypeId;
    private Integer AcceptedAnswerId;
    private Integer ParentId;
    private LocalDateTime CreationDate;
    private LocalDateTime DeletionDate;
    private Integer Score;
    private Integer ViewCount;
    private String Body;
    private Integer OwnerUserId;
    private String OwnerDisplayName;
    private Integer LastEditorUserId;
    private String LastEditorDisplayName;
    private LocalDateTime LastEditDate;
    private LocalDateTime LastActivityDate;
    private String Title;
    private String Tags;
    private Integer AnswerCount;
    private Integer CommentCount;
    private Integer FavoriteCount;
    private LocalDateTime ClosedDate;
    private LocalDateTime CommunityOwnedDate;
    private String ContentLicense;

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

import java.time.LocalDateTime;

public class Users {

    private int Id;
    private Integer Reputation;
    private LocalDateTime CreationDate;
    private String DisplayName;
    private LocalDateTime LastAccessDate;
    private String WebsiteUrl;
    private String Location;
    private String AboutMe;
    private Integer Views;
    private Integer UpVotes;
    private Integer DownVotes;
    private String ProfileImageUrl;
    private String EmailHash;
    private Integer AccountId;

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

FILE: Sede691445Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Sede.Sede691445Mapper">
  <select id="sede691445" resultType="map"><![CDATA[
WITH  
T as (select 
          CASE
            WHEN Users.Location LIKE '%,%' THEN LOWER(RTRIM(LTRIM(RIGHT(location, Charindex(',', Reverse(Location))-1))))
            ELSE LOWER(RTRIM(LTRIM(Location)))
          END as loc,
      count(*) as 'count',
      sum(score) as 'score'
      from {{schema}}.Posts
        INNER JOIN {{schema}}.Users ON OwnerUserId = Users.id
        where Tags like ('%' + #{TagNameInput,jdbcType=NVARCHAR} + '%')
      group by Location ) 
select loc,
      sum(count) as total,
      sum(score) as score,
      
      CASE
        when sum(count) = 0 and sum(score) = 0 then 0
        WHEN sum(count) = 0 and sum(score) > 0 THEN sum(score) 
        when sum(score) = 0 and sum(count) > 0 then 0
        else sum(score) * 1.0 / sum(count)
      END as 'degree'
from T group by loc order by score desc
  ]]></select>
</mapper>
```

FILE: Sede691445Mapper.java | JavaQuery
```java
package Sede;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface Sede691445Mapper {

    List<Map<String, Object>> sede691445(@Param("TagNameInput") String TagNameInput);
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's email address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The package of all Java files is `Sede`, the namespace of the input, not the `Shop` of the example.",
    "The mapper interface and its mapper document are named `Sede691445Mapper` (namespace `Sede.Sede691445Mapper`); the single method and the select id are `sede691445`, the query name the caller uses.",
    "The SQL text is kept verbatim, including the unbracketed `{{schema}}.Posts` and `{{schema}}.Users` as the source writes them; only `@TagNameInput` is replaced by `#{TagNameInput,jdbcType=NVARCHAR}`.",
    "The `jdbcType=NVARCHAR` is given so that the string is bound as a Unicode string like Dapper's nvarchar parameter, and so that a null argument is bound as a typed NULL instead of JDBC type OTHER; with a null argument the query returns no rows, as in the source.",
    "The SQL is wrapped in a CDATA section so that the `>` comparisons and quotes need no XML escaping.",
    "The projection is returned as `List<Map<String, Object>>` with the column labels `loc`, `total`, `score`, `degree` as keys. Because `callSettersOnNulls` is false, a NULL `loc` appears as an absent key (read as null); no row is entirely NULL because `total` is never NULL.",
    "Value types are those of the driver: `loc` String, `total` and `score` Integer, `degree` BigDecimal (the CASE expression is numeric because of the `* 1.0 /` branch).",
    "The `order by score desc` is kept although the order of the rows is not compared.",
    "Entity mapping: `int` stays `int` for the non-nullable `Id`; nullable `int?` becomes `Integer`; `byte?` (TINYINT, 0-255) becomes `Short` because Java's `Byte` is signed; `DateTime?` becomes `java.time.LocalDateTime`; `string?` becomes `String`.",
    "The private fields keep the PascalCase names of the input properties, with getters and setters `getX`/`setX`. The entity classes carry no annotations and are not referenced by the single projection query."
  ]
}
```