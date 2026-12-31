FILE: Posts.java | JavaEntity
```java
package Sede;

import java.time.LocalDateTime;

public class Posts {

    private Integer Id;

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

FILE: Posts.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Sede.PostsMapper">
    <resultMap id="Posts" type="Sede.Posts" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="PostTypeId" property="PostTypeId" jdbcType="TINYINT" />
        <result column="AcceptedAnswerId" property="AcceptedAnswerId" jdbcType="INTEGER" />
        <result column="ParentId" property="ParentId" jdbcType="INTEGER" />
        <result column="CreationDate" property="CreationDate" jdbcType="TIMESTAMP" />
        <result column="DeletionDate" property="DeletionDate" jdbcType="TIMESTAMP" />
        <result column="Score" property="Score" jdbcType="INTEGER" />
        <result column="ViewCount" property="ViewCount" jdbcType="INTEGER" />
        <result column="Body" property="Body" jdbcType="NVARCHAR" />
        <result column="OwnerUserId" property="OwnerUserId" jdbcType="INTEGER" />
        <result column="OwnerDisplayName" property="OwnerDisplayName" jdbcType="NVARCHAR" />
        <result column="LastEditorUserId" property="LastEditorUserId" jdbcType="INTEGER" />
        <result column="LastEditorDisplayName" property="LastEditorDisplayName" jdbcType="NVARCHAR" />
        <result column="LastEditDate" property="LastEditDate" jdbcType="TIMESTAMP" />
        <result column="LastActivityDate" property="LastActivityDate" jdbcType="TIMESTAMP" />
        <result column="Title" property="Title" jdbcType="NVARCHAR" />
        <result column="Tags" property="Tags" jdbcType="NVARCHAR" />
        <result column="AnswerCount" property="AnswerCount" jdbcType="INTEGER" />
        <result column="CommentCount" property="CommentCount" jdbcType="INTEGER" />
        <result column="FavoriteCount" property="FavoriteCount" jdbcType="INTEGER" />
        <result column="ClosedDate" property="ClosedDate" jdbcType="TIMESTAMP" />
        <result column="CommunityOwnedDate" property="CommunityOwnedDate" jdbcType="TIMESTAMP" />
        <result column="ContentLicense" property="ContentLicense" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: Users.java | JavaEntity
```java
package Sede;

import java.time.LocalDateTime;

public class Users {

    private Integer Id;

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

    public Integer getId() {
        return Id;
    }

    public void setId(Integer value) {
        this.Id = value;
    }

    public Integer getReputation() {
        return Reputation;
    }

    public void setReputation(Integer value) {
        this.Reputation = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public String getDisplayName() {
        return DisplayName;
    }

    public void setDisplayName(String value) {
        this.DisplayName = value;
    }

    public LocalDateTime getLastAccessDate() {
        return LastAccessDate;
    }

    public void setLastAccessDate(LocalDateTime value) {
        this.LastAccessDate = value;
    }

    public String getWebsiteUrl() {
        return WebsiteUrl;
    }

    public void setWebsiteUrl(String value) {
        this.WebsiteUrl = value;
    }

    public String getLocation() {
        return Location;
    }

    public void setLocation(String value) {
        this.Location = value;
    }

    public String getAboutMe() {
        return AboutMe;
    }

    public void setAboutMe(String value) {
        this.AboutMe = value;
    }

    public Integer getViews() {
        return Views;
    }

    public void setViews(Integer value) {
        this.Views = value;
    }

    public Integer getUpVotes() {
        return UpVotes;
    }

    public void setUpVotes(Integer value) {
        this.UpVotes = value;
    }

    public Integer getDownVotes() {
        return DownVotes;
    }

    public void setDownVotes(Integer value) {
        this.DownVotes = value;
    }

    public String getProfileImageUrl() {
        return ProfileImageUrl;
    }

    public void setProfileImageUrl(String value) {
        this.ProfileImageUrl = value;
    }

    public String getEmailHash() {
        return EmailHash;
    }

    public void setEmailHash(String value) {
        this.EmailHash = value;
    }

    public Integer getAccountId() {
        return AccountId;
    }

    public void setAccountId(Integer value) {
        this.AccountId = value;
    }
}
```

FILE: Users.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Sede.UsersMapper">
    <resultMap id="Users" type="Sede.Users" autoMapping="false">
        <id column="Id" property="Id" jdbcType="INTEGER" />
        <result column="Reputation" property="Reputation" jdbcType="INTEGER" />
        <result column="CreationDate" property="CreationDate" jdbcType="TIMESTAMP" />
        <result column="DisplayName" property="DisplayName" jdbcType="NVARCHAR" />
        <result column="LastAccessDate" property="LastAccessDate" jdbcType="TIMESTAMP" />
        <result column="WebsiteUrl" property="WebsiteUrl" jdbcType="NVARCHAR" />
        <result column="Location" property="Location" jdbcType="NVARCHAR" />
        <result column="AboutMe" property="AboutMe" jdbcType="NVARCHAR" />
        <result column="Views" property="Views" jdbcType="INTEGER" />
        <result column="UpVotes" property="UpVotes" jdbcType="INTEGER" />
        <result column="DownVotes" property="DownVotes" jdbcType="INTEGER" />
        <result column="ProfileImageUrl" property="ProfileImageUrl" jdbcType="NVARCHAR" />
        <result column="EmailHash" property="EmailHash" jdbcType="VARCHAR" />
        <result column="AccountId" property="AccountId" jdbcType="INTEGER" />
    </resultMap>
</mapper>
```

FILE: Sede691445Mapper.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Sede.Sede691445Mapper">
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
        from T group by loc order by sum(score) desc
    </select>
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
  "model": "Claude (Anthropic), Claude 4.x series - the exact version is not something I can verify from inside this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt supplied by my interface about handling truncated code output; no file or edit was truncated here and none of it was used."
  ],
  "assumptions": [
    "Convention (Posts.java, Users.java, Posts.xml, Users.xml): kept exactly as the translation had them; the query sede691445 returns a projection and needs neither of these result maps, so no class or mapping was changed.",
    "Fallback (query sede691445): the record of the translation says no artifact was generated because LTRIM inside the projected CASE is outside the expression vocabulary the translation carries. The statement was therefore written in T-SQL as the statement text of the <select>, with every table qualified by {{schema}} and no object created, altered or dropped.",
    "Supplied (query sede691445, spelling of the name): the input unit is named Sede691445.sql while the list of calls in the task names the query sede691445. The <select> id and the interface method are spelled sede691445, as the caller's list has it, since that is the name the caller calls the method by; the file name of the unit only capitalises the first letter.",
    "Incompleteness (query sede691445, name of the mapper): the input holds no mapper or interface name for this query. Named it Sede691445Mapper, in the <Name>Mapper form the translation used for the entity mappers, and made it the namespace of its document and the name of its interface file.",
    "Supplied (query sede691445, SQL text): the source T-SQL is kept word for word, including the single-quoted aliases 'count', 'score' and 'degree', the unqualified OwnerUserId in the join condition and the unqualified location in RIGHT; only @TagNameInput became #{TagNameInput}, and the two '>' in the CASE are written as &gt; for the XML, which the parser turns back into '>'. Nothing in the text was reworded, so the statement reads and returns what the source reads and returns.",
    "Convention (query sede691445, ORDER BY): the source ends 'order by score desc', where score is the select-list alias of sum(score) and not a groupable column of T. Written as 'order by sum(score) desc', the same ordering without leaving the name score to be bound to the column of the intermediate result; the order of the rows is not compared.",
    "Supplied (query sede691445, parameter type): the input holds no DECLARE for @TagNameInput, so its type is not stated anywhere. Taken as a string, as the call specification says, and bound with no jdbcType: MyBatis sets it with setString and the driver sends it as NVARCHAR (sendStringParametersAsUnicode = true), which is what the '%' + ? + '%' concatenation and the LIKE against nvarchar Tags need.",
    "Convention (query sede691445, row type): the query returns a projection, so resultType=\"map\" and the method returns List<Map<String, Object>>; the keys are the column labels the source spells - loc, total, score, degree - and no type conversion or type handler was added.",
    "Assumption (query sede691445, null rows): with callSettersOnNulls = false a NULL score or degree is simply absent from the row map, and reading it yields null. total is sum(count) and count(*) is never NULL in a group, so no row can come back entirely empty and returnInstanceForEmptyRow = false cannot drop a row the source returns.",
    "Convention (mapper documents): the DOCTYPE is declared as in the documents the framework already accepted, pointing at the MyBatis 3 mapper DTD; it was not fetched, no tool ran."
  ]
}
```