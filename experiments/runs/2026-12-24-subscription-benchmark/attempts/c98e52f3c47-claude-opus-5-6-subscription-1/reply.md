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

FILE: LdbcIs4Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcIs4Mapper">
    <select id="ldbcIs4" resultType="map">
        SELECT m.CreationDate AS MessageCreationDate, COALESCE(m.Content, m.ImageFile) AS MessageContent
        FROM {{schema}}.Message AS m
        WHERE m.Id = #{messageId}
    </select>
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

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt supplied by the interface: the agent's identity (Claude Agent SDK), a note on writing speed and time estimates, environment details (working directory, platform, shell, OS version, general handling rules for files and commands), the model name and the current date. Not used for the translation.",
    "The user's email address, attached automatically by the interface. Not used for the translation and not repeated here."
  ],
  "assumptions": [
    "The namespace LdbcSnb of the input is kept unchanged as the Java package name, including its capital letters.",
    "The mapper is named LdbcIs4Mapper after the input file LdbcIs4.sql, and its method is ldbcIs4 as the call description names it.",
    "The parameter messageId is typed as primitive long, because it is compared with the BIGINT column Message.Id; an int argument is widened to it.",
    "The C# properties become Java bean properties with lower-case first letters in the private fields (CreationDate becomes creationDate with getCreationDate and setCreationDate).",
    "DateTime is mapped to java.time.LocalDateTime, long? to Long, and the non-nullable long and int to the Java primitives; the empty-string initial values of LocationIp and BrowserUsed are kept.",
    "In the map of a row, MessageCreationDate has the type the JDBC driver returns for DATETIME2 by default, java.sql.Timestamp.",
    "With callSettersOnNulls = false, a NULL MessageContent leaves its key out of the row map; reading the key with get returns null, which equals the NULL of the source query."
  ]
}
```