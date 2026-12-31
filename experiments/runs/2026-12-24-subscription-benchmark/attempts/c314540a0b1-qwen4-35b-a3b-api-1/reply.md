FILE: Posts.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Posts {

    private int id;

    private Byte postTypeId;

    private Integer acceptedAnswerId;

    private Integer parentId;

    private LocalDateTime creationDate;

    private LocalDateTime deletionDate;

    private Integer score;

    private Integer viewCount;

    private String body;

    private Integer ownerUserId;

    private String ownerDisplayName;

    private Integer lastEditorUserId;

    private String lastEditorDisplayName;

    private LocalDateTime lastEditDate;

    private LocalDateTime lastActivityDate;

    private String title;

    private String tags;

    private Integer answerCount;

    private Integer commentCount;

    private Integer favoriteCount;

    private LocalDateTime closedDate;

    private LocalDateTime communityOwnedDate;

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

FILE: Users.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Users {

    private int id;

    private Integer reputation;

    private LocalDateTime creationDate;

    private String displayName;

    private LocalDateTime lastAccessDate;

    private String websiteUrl;

    private String location;

    private String aboutMe;

    private Integer views;

    private Integer upVotes;

    private Integer downVotes;

    private String profileImageUrl;

    private String emailHash;

    private Integer accountId;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public Integer getReputation() {
        return reputation;
    }

    public void setReputation(Integer reputation) {
        this.reputation = reputation;
    }

    public LocalDateTime getCreationDate() {
        return creationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.creationDate = creationDate;
    }

    public String getDisplayName() {
        return displayName;
    }

    public void setDisplayName(String displayName) {
        this.displayName = displayName;
    }

    public LocalDateTime getLastAccessDate() {
        return lastAccessDate;
    }

    public void setLastAccessDate(LocalDateTime lastAccessDate) {
        this.lastAccessDate = lastAccessDate;
    }

    public String getWebsiteUrl() {
        return websiteUrl;
    }

    public void setWebsiteUrl(String websiteUrl) {
        this.websiteUrl = websiteUrl;
    }

    public String getLocation() {
        return location;
    }

    public void setLocation(String location) {
        this.location = location;
    }

    public String getAboutMe() {
        return aboutMe;
    }

    public void setAboutMe(String aboutMe) {
        this.aboutMe = aboutMe;
    }

    public Integer getViews() {
        return views;
    }

    public void setViews(Integer views) {
        this.views = views;
    }

    public Integer getUpVotes() {
        return upVotes;
    }

    public void setUpVotes(Integer upVotes) {
        this.upVotes = upVotes;
    }

    public Integer getDownVotes() {
        return downVotes;
    }

    public void setDownVotes(Integer downVotes) {
        this.downVotes = downVotes;
    }

    public String getProfileImageUrl() {
        return profileImageUrl;
    }

    public void setProfileImageUrl(String profileImageUrl) {
        this.profileImageUrl = profileImageUrl;
    }

    public String getEmailHash() {
        return emailHash;
    }

    public void setEmailHash(String emailHash) {
        this.emailHash = emailHash;
    }

    public Integer getAccountId() {
        return accountId;
    }

    public void setAccountId(Integer accountId) {
        this.accountId = accountId;
    }
}
```

FILE: Sede691445Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Sede691445Mapper">

    <select id="sede691445" resultType="map">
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
        where Tags like ('%' + #{TagNameInput} + '%')
        group by Location )
        select loc,
        sum(count) as total,
        sum(score) as score,
        CASE
        when sum(count) = 0 and sum(score) = 0 then 0
        WHEN sum(count) = 0 and sum(score) &gt; 0 THEN sum(score)
        when sum(score) = 0 and sum(count) &gt; 0 then 0
        else sum(score) * 1.0 / sum(count)
        END as 'degree'
        from T group by loc order by score desc
    </select>

</mapper>
```

FILE: Sede691445Mapper.java | JavaQuery
```java
package Shop;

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
  "model": "Claude Opus 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input namespace is Sede, but the required form fixes the package of every class, interface and mapper namespace as 'Shop', so 'Shop' was used everywhere (namespace 'Shop.Sede691445Mapper' in both the XML and the interface).",
    "Mapper document and interface were named 'Sede691445Mapper' after the input file 'Sede691445.sql'; the statement id and the method name are 'sede691445' as the call specification gives them.",
    "The single parameter keeps the source name 'TagNameInput' (the source's @TagNameInput), written as #{TagNameInput} in the SQL and as @Param(\"TagNameInput\") on the method; the Java parameter variable is also spelled TagNameInput for fidelity.",
    "Type mapping of the entities: int -> int, int? -> java.lang.Integer, byte? -> java.lang.Byte, string? -> java.lang.String, DateTime? -> java.time.LocalDateTime; nullable value types are boxed so that NULL columns stay null.",
    "Entity field names are written in idiomatic Java camelCase (id, postTypeId, ...) with standard getters/setters getId()/getPostTypeId() etc., because Java bean property names cannot reproduce C#'s capitalised names through getters; no entity is used as a resultType here, so this does not affect the returned rows.",
    "The SQL text was kept verbatim apart from the parameter placeholder and XML escaping of '>' as '&gt;': the single-quoted aliases 'count', 'score', 'degree' are legal T-SQL aliases and produce the required column labels loc, total, score, degree; the unqualified column references (OwnerUserId, location, Location, Tags, score) resolve exactly as in the source.",
    "resultType=\"map\" is used because the query is a projection; its keys are the column labels returned by the driver. With callSettersOnNulls=false in the caller's configuration, a row whose computed loc is NULL yields no 'loc' key in the map rather than a null value; this is a property of the given environment and cannot be changed by the translation.",
    "'{{schema}}' is written for both table references in the FROM and the JOIN, as required, and no schema is added to column references (the source has none).",
    "No mybatis-config, aliases, type handlers or databaseId were supplied; the built-in 'map' result type is relied on.",
    "The order-by clause was kept even though row order is not compared, so that the statement is a faithful translation."
  ]
}
```