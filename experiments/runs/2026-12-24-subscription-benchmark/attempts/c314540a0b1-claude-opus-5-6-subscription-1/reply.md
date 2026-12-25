FILE: Posts.java | JavaEntity
```java
package Sede;

import java.time.LocalDateTime;

public class Posts {
    private int id;
    private Short postTypeId;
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

    public Short getPostTypeId() {
        return postTypeId;
    }

    public void setPostTypeId(Short postTypeId) {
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
package Sede;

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
        where Tags like ('%' + #{TagNameInput} + '%')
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A context block added by the interface (Claude Code) with the user's email address; ignored, not used in the translation.",
    "System prompt of the interface: the agent's identity, an instruction on time estimates, and environment details (working directory, operating system, shell, model name, current date); not used in the translation, except the model name for this report."
  ],
  "assumptions": [
    "The mapper is named Sede691445Mapper and its method sede691445, after the source file Sede691445.sql and the query name given in the task; the package is Sede, the namespace of the input.",
    "The properties follow the JavaBeans spelling: private fields in camelCase with getters and setters such as getPostTypeId/setPostTypeId for the source property PostTypeId.",
    "TINYINT (byte?) is mapped to Short, because the SQL Server type is unsigned (0-255) and a Java Byte is signed; DATETIME (DateTime?) is mapped to java.time.LocalDateTime.",
    "The SQL text is kept as in the source, apart from the parameter syntax (@TagNameInput became #{TagNameInput}) and trailing whitespace; it is wrapped in a CDATA section.",
    "With callSettersOnNulls = false, a column that is NULL has no key in the row map; the caller reads it with Map.get, which returns null.",
    "The argument TagNameInput is not null, as the task describes it as a string."
  ]
}
```