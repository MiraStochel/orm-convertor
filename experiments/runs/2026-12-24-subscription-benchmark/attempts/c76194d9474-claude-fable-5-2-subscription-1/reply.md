FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Message {

    private long id;
    private LocalDateTime creationDate;
    private String locationIp = "";
    private String browserUsed = "";
    private String content;
    private String imageFile;
    private int length;
    private long creatorPersonId;
    private long locationCountryId;
    private Long parentMessageId;
    private long rootPostId;
    private long containerForumId;
    private String rootPostLanguage;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public LocalDateTime getCreationDate() {
        return creationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.creationDate = creationDate;
    }

    public String getLocationIp() {
        return locationIp;
    }

    public void setLocationIp(String locationIp) {
        this.locationIp = locationIp;
    }

    public String getBrowserUsed() {
        return browserUsed;
    }

    public void setBrowserUsed(String browserUsed) {
        this.browserUsed = browserUsed;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public String getImageFile() {
        return imageFile;
    }

    public void setImageFile(String imageFile) {
        this.imageFile = imageFile;
    }

    public int getLength() {
        return length;
    }

    public void setLength(int length) {
        this.length = length;
    }

    public long getCreatorPersonId() {
        return creatorPersonId;
    }

    public void setCreatorPersonId(long creatorPersonId) {
        this.creatorPersonId = creatorPersonId;
    }

    public long getLocationCountryId() {
        return locationCountryId;
    }

    public void setLocationCountryId(long locationCountryId) {
        this.locationCountryId = locationCountryId;
    }

    public Long getParentMessageId() {
        return parentMessageId;
    }

    public void setParentMessageId(Long parentMessageId) {
        this.parentMessageId = parentMessageId;
    }

    public long getRootPostId() {
        return rootPostId;
    }

    public void setRootPostId(long rootPostId) {
        this.rootPostId = rootPostId;
    }

    public long getContainerForumId() {
        return containerForumId;
    }

    public void setContainerForumId(long containerForumId) {
        this.containerForumId = containerForumId;
    }

    public String getRootPostLanguage() {
        return rootPostLanguage;
    }

    public void setRootPostLanguage(String rootPostLanguage) {
        this.rootPostLanguage = rootPostLanguage;
    }
}
```

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package LdbcSnb;

public class Message_hasTag_Tag {

    private long messageId;
    private long tagId;

    public long getMessageId() {
        return messageId;
    }

    public void setMessageId(long messageId) {
        this.messageId = messageId;
    }

    public long getTagId() {
        return tagId;
    }

    public void setTagId(long tagId) {
        this.tagId = tagId;
    }
}
```

FILE: Tag.java | JavaEntity
```java
package LdbcSnb;

public class Tag {

    private long id;
    private String name = "";
    private String url = "";
    private long typeTagClassId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public long getTypeTagClassId() {
        return typeTagClassId;
    }

    public void setTypeTagClassId(long typeTagClassId) {
        this.typeTagClassId = typeTagClassId;
    }
}
```

FILE: LdbcBi7Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcBi7Mapper">
  <select id="ldbcBi7" resultType="map">
    SELECT TOP (100) rt.Name AS RelatedTagName, COUNT(DISTINCT c.Id) AS ReplyCount
    FROM {{schema}}.Tag AS t
    JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.TagId = t.Id
    JOIN {{schema}}.Message AS c ON c.ParentMessageId = mt.MessageId
    JOIN {{schema}}.Message_hasTag_Tag AS ct ON ct.MessageId = c.Id
    JOIN {{schema}}.Tag AS rt ON rt.Id = ct.TagId
    WHERE t.Name = #{tag}
      AND NOT EXISTS (
          SELECT own.TagId FROM {{schema}}.Message_hasTag_Tag AS own
          WHERE own.MessageId = c.Id AND own.TagId = t.Id)
    GROUP BY rt.Name
    ORDER BY ReplyCount DESC, rt.Name ASC
  </select>
</mapper>
```

FILE: LdbcBi7Mapper.java | JavaQuery
```java
package LdbcSnb;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface LdbcBi7Mapper {

    List<Map<String, Object>> ldbcBi7(@Param("tag") String tag);
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied account context (the user's email address) alongside the message; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input files.",
    "The mapper interface and its mapper document are named LdbcBi7Mapper (namespace LdbcSnb.LdbcBi7Mapper), with the single method ldbcBi7 named after the query.",
    "Entity properties keep the input names through their accessors (getId/setId, getCreationDate/setCreationDate, ...); the private fields use Java lower-camel spelling (id, creationDate, ...), which MyBatis matches case-insensitively to the column names.",
    "C# long maps to Java long, long? to java.lang.Long, int to int, string and string? to String (non-nullable strings keep the \"\" initializer), and DateTime (DATETIME2(3)) to java.time.LocalDateTime.",
    "The query returns a projection, so the method returns List<Map<String, Object>> with the keys RelatedTagName (String) and ReplyCount (Integer), exactly as the column labels are aliased in the SQL.",
    "The String parameter #{tag} is sent as NVARCHAR by the JDBC driver (sendStringParametersAsUnicode = true), matching the way Dapper sends a .NET string, so the comparison with Tag.Name (NVARCHAR, BIN2 collation) behaves the same.",
    "The SQL text is kept unchanged apart from the parameter marker (@tag became #{tag}); {{schema}} is written unbracketed as in the input, on every table.",
    "The mapper document declares the MyBatis 3 mapper DTD, which MyBatis resolves from its own jar without network access."
  ]
}
```