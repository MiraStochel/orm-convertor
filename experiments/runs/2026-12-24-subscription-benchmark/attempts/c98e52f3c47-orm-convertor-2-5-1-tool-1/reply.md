FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Message {

    private Long Id;

    private LocalDateTime CreationDate;

    private String LocationIp = "";

    private String BrowserUsed = "";

    private String Content;

    private String ImageFile;

    private int Length;

    private long CreatorPersonId;

    private long LocationCountryId;

    private Long ParentMessageId;

    private long RootPostId;

    private long ContainerForumId;

    private String RootPostLanguage;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
        this.Id = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String value) {
        this.LocationIp = value;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String value) {
        this.BrowserUsed = value;
    }

    public String getContent() {
        return Content;
    }

    public void setContent(String value) {
        this.Content = value;
    }

    public String getImageFile() {
        return ImageFile;
    }

    public void setImageFile(String value) {
        this.ImageFile = value;
    }

    public int getLength() {
        return Length;
    }

    public void setLength(int value) {
        this.Length = value;
    }

    public long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long value) {
        this.CreatorPersonId = value;
    }

    public long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(long value) {
        this.LocationCountryId = value;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long value) {
        this.ParentMessageId = value;
    }

    public long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(long value) {
        this.RootPostId = value;
    }

    public long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(long value) {
        this.ContainerForumId = value;
    }

    public String getRootPostLanguage() {
        return RootPostLanguage;
    }

    public void setRootPostLanguage(String value) {
        this.RootPostLanguage = value;
    }
}
```

FILE: Message.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.MessageMapper">
    <resultMap id="Message" type="LdbcSnb.Message" autoMapping="false">
        <id column="Id" property="Id" jdbcType="BIGINT" />
        <result column="CreationDate" property="CreationDate" jdbcType="TIMESTAMP" />
        <result column="LocationIp" property="LocationIp" jdbcType="VARCHAR" />
        <result column="BrowserUsed" property="BrowserUsed" jdbcType="VARCHAR" />
        <result column="Content" property="Content" jdbcType="NVARCHAR" />
        <result column="ImageFile" property="ImageFile" jdbcType="VARCHAR" />
        <result column="Length" property="Length" jdbcType="INTEGER" />
        <result column="CreatorPersonId" property="CreatorPersonId" jdbcType="BIGINT" />
        <result column="LocationCountryId" property="LocationCountryId" jdbcType="BIGINT" />
        <result column="ParentMessageId" property="ParentMessageId" jdbcType="BIGINT" />
        <result column="RootPostId" property="RootPostId" jdbcType="BIGINT" />
        <result column="ContainerForumId" property="ContainerForumId" jdbcType="BIGINT" />
        <result column="RootPostLanguage" property="RootPostLanguage" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: LdbcIs4Mapper.java | JavaQuery
```java
package LdbcSnb;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface LdbcIs4Mapper {
List<Map<String, Object>> ldbcIs4(@Param("messageId") long messageId);
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcIs4Mapper">
    <select id="ldbcIs4" resultType="map">
        SELECT m.CreationDate AS MessageCreationDate, COALESCE(m.Content, m.ImageFile) AS MessageContent
        FROM {{schema}}.Message AS m
        WHERE m.Id = #{messageId}
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Message.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Database type Integer supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message): Primary key (Id) supplied by the database catalog from '{{schema}}.Message'.",
    "Loss (Message.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output."
  ]
}
```
