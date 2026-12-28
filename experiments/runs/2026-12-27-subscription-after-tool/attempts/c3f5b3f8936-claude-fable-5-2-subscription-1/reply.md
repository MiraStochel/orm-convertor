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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached (recorded by the rule-based program for the classes and result maps it generated; not used for the query written here)",
    "The interface attached a system reminder with the e-mail address of the user's account; it was ignored and is not used anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Query Sede691445: the program generated no artifact for it (LTRIM outside its expression vocabulary). It is written here by hand as the mapper document Sede691445Mapper.xml and the interface Sede691445Mapper.java.",
    "Query Sede691445: the mapper is named Sede691445Mapper in the package Sede (the namespace of the input), and its method is named sede691445, the name under which the task says the caller calls it.",
    "Query Sede691445: the T-SQL text of the source is kept as it is (same CTE, same joins, same grouping, same string-literal column aliases), with only the Dapper parameter @TagNameInput rewritten as #{TagNameInput,jdbcType=NVARCHAR}. The tables were already written with {{schema}} in the source and stay so.",
    "Query Sede691445: jdbcType=NVARCHAR is stated on the parameter so that a null argument is bound as a typed NVARCHAR null instead of the default jdbcTypeForNull OTHER, and a non-null argument is sent as Unicode text, as Dapper sends a .NET string. With a null argument the LIKE pattern is NULL and the query returns no rows, as in the source.",
    "Query Sede691445: the result is a projection, so resultType=\"map\" is used and the method returns List<Map<String, Object>> with the keys loc, total, score and degree. Because callSettersOnNulls is false, a NULL column (loc for users with a NULL Location, score where every Score is NULL, degree where it computes to NULL) is absent from the map and reads as null.",
    "Query Sede691445: total and score are INT and arrive as Integer; degree is NUMERIC (the CASE mixes INT with INT * 1.0 / INT) and arrives as BigDecimal; loc arrives as String.",
    "Query Sede691445: the ORDER BY of the source is kept, although the order of the rows is not compared.",
    "Query Sede691445: the statement was not executed (no tools were used); that it returns the same rows as the source rests on the SQL text being the same, not on a comparison of rows.",
    "Posts.java, Users.java, Posts.xml and Users.xml are left exactly as the program generated them; the new query does not need them changed. Posts.xml and Users.xml hold result maps only and no query.",
    "Supplied (Posts.Id): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.PostTypeId): Database type TinyInt supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.AcceptedAnswerId): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ParentId): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.DeletionDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Score): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ViewCount): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Body): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.OwnerUserId): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.OwnerDisplayName): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditorUserId): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditorDisplayName): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastEditDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.LastActivityDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.Tags): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.AnswerCount): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CommentCount): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.FavoriteCount): Database type Integer supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ClosedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.CommunityOwnedDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts.ContentLicense): Database type VarChar supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Posts): Primary key (Id) supplied by the database catalog from '{{schema}}.Posts'.",
    "Supplied (Users.Id): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Reputation): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.DisplayName): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.LastAccessDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.WebsiteUrl): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Location): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.AboutMe): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.Views): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.UpVotes): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.DownVotes): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.ProfileImageUrl): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.EmailHash): Database type VarChar supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users.AccountId): Database type Integer supplied by the database catalog from '{{schema}}.Users'.",
    "Supplied (Users): Primary key (Id) supplied by the database catalog from '{{schema}}.Users'.",
    "Loss (Posts.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Posts.CreationDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped.",
    "Loss (Posts.DeletionDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped.",
    "Loss (Posts.LastEditDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped.",
    "Loss (Posts.LastActivityDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped.",
    "Loss (Posts.ClosedDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped.",
    "Loss (Posts.CommunityOwnedDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped.",
    "Loss (Users.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Users.CreationDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped.",
    "Loss (Users.LastAccessDate, artifact XML): The source spells the column type 'datetime' literally, and a MyBatis mapper has no counterpart of columnDefinition - jdbcType names a JDBC family, not a type of one database system; the spelling was dropped."
  ]
}
```