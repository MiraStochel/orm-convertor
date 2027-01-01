FILE: Posts.java | JavaEntity
```java
package Sede;

import java.time.LocalDateTime;

public class Posts {

    private int Id;
    private Byte PostTypeId;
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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public Byte getPostTypeId() { return PostTypeId; }
    public void setPostTypeId(Byte PostTypeId) { this.PostTypeId = PostTypeId; }

    public Integer getAcceptedAnswerId() { return AcceptedAnswerId; }
    public void setAcceptedAnswerId(Integer AcceptedAnswerId) { this.AcceptedAnswerId = AcceptedAnswerId; }

    public Integer getParentId() { return ParentId; }
    public void setParentId(Integer ParentId) { this.ParentId = ParentId; }

    public LocalDateTime getCreationDate() { return CreationDate; }
    public void setCreationDate(LocalDateTime CreationDate) { this.CreationDate = CreationDate; }

    public LocalDateTime getDeletionDate() { return DeletionDate; }
    public void setDeletionDate(LocalDateTime DeletionDate) { this.DeletionDate = DeletionDate; }

    public Integer getScore() { return Score; }
    public void setScore(Integer Score) { this.Score = Score; }

    public Integer getViewCount() { return ViewCount; }
    public void setViewCount(Integer ViewCount) { this.ViewCount = ViewCount; }

    public String getBody() { return Body; }
    public void setBody(String Body) { this.Body = Body; }

    public Integer getOwnerUserId() { return OwnerUserId; }
    public void setOwnerUserId(Integer OwnerUserId) { this.OwnerUserId = OwnerUserId; }

    public String getOwnerDisplayName() { return OwnerDisplayName; }
    public void setOwnerDisplayName(String OwnerDisplayName) { this.OwnerDisplayName = OwnerDisplayName; }

    public Integer getLastEditorUserId() { return LastEditorUserId; }
    public void setLastEditorUserId(Integer LastEditorUserId) { this.LastEditorUserId = LastEditorUserId; }

    public String getLastEditorDisplayName() { return LastEditorDisplayName; }
    public void setLastEditorDisplayName(String LastEditorDisplayName) { this.LastEditorDisplayName = LastEditorDisplayName; }

    public LocalDateTime getLastEditDate() { return LastEditDate; }
    public void setLastEditDate(LocalDateTime LastEditDate) { this.LastEditDate = LastEditDate; }

    public LocalDateTime getLastActivityDate() { return LastActivityDate; }
    public void setLastActivityDate(LocalDateTime LastActivityDate) { this.LastActivityDate = LastActivityDate; }

    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }

    public String getTags() { return Tags; }
    public void setTags(String Tags) { this.Tags = Tags; }

    public Integer getAnswerCount() { return AnswerCount; }
    public void setAnswerCount(Integer AnswerCount) { this.AnswerCount = AnswerCount; }

    public Integer getCommentCount() { return CommentCount; }
    public void setCommentCount(Integer CommentCount) { this.CommentCount = CommentCount; }

    public Integer getFavoriteCount() { return FavoriteCount; }
    public void setFavoriteCount(Integer FavoriteCount) { this.FavoriteCount = FavoriteCount; }

    public LocalDateTime getClosedDate() { return ClosedDate; }
    public void setClosedDate(LocalDateTime ClosedDate) { this.ClosedDate = ClosedDate; }

    public LocalDateTime getCommunityOwnedDate() { return CommunityOwnedDate; }
    public void setCommunityOwnedDate(LocalDateTime CommunityOwnedDate) { this.CommunityOwnedDate = CommunityOwnedDate; }

    public String getContentLicense() { return ContentLicense; }
    public void setContentLicense(String ContentLicense) { this.ContentLicense = ContentLicense; }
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

    public int getId() { return Id; }
    public void setId(int Id) { this.Id = Id; }

    public Integer getReputation() { return Reputation; }
    public void setReputation(Integer Reputation) { this.Reputation = Reputation; }

    public LocalDateTime getCreationDate() { return CreationDate; }
    public void setCreationDate(LocalDateTime CreationDate) { this.CreationDate = CreationDate; }

    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String DisplayName) { this.DisplayName = DisplayName; }

    public LocalDateTime getLastAccessDate() { return LastAccessDate; }
    public void setLastAccessDate(LocalDateTime LastAccessDate) { this.LastAccessDate = LastAccessDate; }

    public String getWebsiteUrl() { return WebsiteUrl; }
    public void setWebsiteUrl(String WebsiteUrl) { this.WebsiteUrl = WebsiteUrl; }

    public String getLocation() { return Location; }
    public void setLocation(String Location) { this.Location = Location; }

    public String getAboutMe() { return AboutMe; }
    public void setAboutMe(String AboutMe) { this.AboutMe = AboutMe; }

    public Integer getViews() { return Views; }
    public void setViews(Integer Views) { this.Views = Views; }

    public Integer getUpVotes() { return UpVotes; }
    public void setUpVotes(Integer UpVotes) { this.UpVotes = UpVotes; }

    public Integer getDownVotes() { return DownVotes; }
    public void setDownVotes(Integer DownVotes) { this.DownVotes = DownVotes; }

    public String getProfileImageUrl() { return ProfileImageUrl; }
    public void setProfileImageUrl(String ProfileImageUrl) { this.ProfileImageUrl = ProfileImageUrl; }

    public String getEmailHash() { return EmailHash; }
    public void setEmailHash(String EmailHash) { this.EmailHash = EmailHash; }

    public Integer getAccountId() { return AccountId; }
    public void setAccountId(Integer AccountId) { this.AccountId = AccountId; }
}
```

FILE: Sede691445.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Sede.Sede691445">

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
        WHEN sum(count) = 0 and sum(score) > 0 THEN sum(score)
        when sum(score) = 0 and sum(count) > 0 then 0
        else sum(score) * 1.0 / sum(count)
      END as 'degree'
from T group by loc order by score desc
  </select>

</mapper>
```

FILE: Sede691445.java | JavaQuery
```java
package Sede;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface Sede691445 {

    List<Map<String, Object>> sede691445(@Param("TagNameInput") String TagNameInput);
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not reliably known to me from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Sede, taken from the namespace of the input (namespace Sede;), not from the example in the rules.",
    "The mapper namespace is Sede.Sede691445, the interface is Sede.Sede691445 in file Sede691445.java, and the statement and method are named sede691445 (the query name as the caller calls it).",
    "The single parameter is named TagNameInput, as in @TagNameInput of the source, and is bound with @Param(\"TagNameInput\") and #{TagNameInput}.",
    "The query returns a projection, so resultType=\"map\" and the return type is List<Map<String, Object>>; the map keys are the column labels loc, total, score and degree, and the values are not converted by the translation.",
    "The SQL text is kept as in the source, with {{schema}} written unbracketed before Posts and Users as the source writes it; no bracketing or other rewriting was applied.",
    "The identifier count used as a column name (sum(count)) is kept as in the source; it is assumed to parse as a column reference in T-SQL, as the source presumes.",
    "The > characters in the XML text are legal unescaped in element content and are left as written.",
    "The domain classes use Byte for the tinyint column, Integer for nullable int columns, primitive int for the non-null Id columns, String for the nvarchar and varchar columns, and java.time.LocalDateTime for the datetime columns; the entities are not used by the query.",
    "Field names keep the PascalCase property names of the input, with getters and setters named get<Name> and set<Name>.",
    "The mapper DTD public identifier is the standard MyBatis 3.0 mapper DTD, which MyBatis resolves locally without network access."
  ]
}
```