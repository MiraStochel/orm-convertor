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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's account e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name and ID); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "The package of all Java files is LdbcSnb, the namespace of the input, rather than the example package Shop.",
    "The mapper is named LdbcIs4Mapper after the source file LdbcIs4.sql; its files are LdbcIs4Mapper.java and LdbcIs4Mapper.xml, with namespace LdbcSnb.LdbcIs4Mapper and method ldbcIs4.",
    "The parameter messageId is declared as primitive long, matching the BIGINT column Message.Id; a reflective call with an Integer or a Long argument is both accepted by widening.",
    "The domain class Message uses private lower-camel-case fields (id, creationDate, ...) with JavaBean accessors (getId/setId, ...); MyBatis sees the properties as id, creationDate, ..., which is the Java spelling of the input's property names.",
    "The .NET types are mapped as: long -> long, long? -> Long, int -> int, string/string? -> String, DateTime -> java.time.LocalDateTime (DATETIME2(3), no time zone).",
    "The Message class is not referenced by the query, because the query returns a projection (resultType=\"map\"); it is translated because every input file must be translated.",
    "With resultType=\"map\" the keys are the column labels MessageCreationDate and MessageContent as the driver returns them; MessageCreationDate arrives as the driver's default object for DATETIME2 (java.sql.Timestamp).",
    "When both Content and ImageFile are NULL, the key MessageContent is absent from the row map (callSettersOnNulls = false), so the caller reads it as null.",
    "The table reference is kept as {{schema}}.Message without brackets, exactly as the input SQL writes it.",
    "The mapper DTD is declared with the public id -//mybatis.org//DTD Mapper 3.0//EN and the system id https://mybatis.org/dtd/mybatis-3-mapper.dtd, which MyBatis resolves offline from its own jar."
  ]
}
```