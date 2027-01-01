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

FILE: LdbcIs4.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcIs4">

  <select id="ldbcIs4" resultType="map">
    SELECT m.CreationDate AS MessageCreationDate, COALESCE(m.Content, m.ImageFile) AS MessageContent
    FROM [{{schema}}].[Message] AS m
    WHERE m.Id = #{messageId}
  </select>

</mapper>
```

FILE: LdbcIs4.java | JavaQuery
```java
package LdbcSnb;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface LdbcIs4 {

    List<Map<String, Object>> ldbcIs4(@Param("messageId") long messageId);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input Message.cs, and not the placeholder 'Shop' shown in the rules; the mapper namespace is therefore LdbcSnb.LdbcIs4.",
    "The query has one parameter, messageId, declared as primitive long because the source Id is a BIGINT; an integer argument from the caller is accepted by widening.",
    "The query returns a projection, so the result type is the alias 'map' and each row is a Map<String, Object> keyed by the column labels MessageCreationDate and MessageContent.",
    "The table is written as [{{schema}}].[Message] with brackets; the input's unbracketed form was considered equivalent.",
    "The Message domain class mirrors the C# entity: DATETIME2 maps to LocalDateTime, nullable columns map to reference types (Long, String), and the C# default empty strings are kept as Java field initializers. The entity is not used by the query, since the result is a map.",
    "The mapper document uses the MyBatis 3.0 mapper DTD, which the MyBatis jar resolves locally, so no network access is needed for validation.",
    "No mapper-level parameterType is declared; MyBatis infers the parameter from the single @Param argument.",
    "The COALESCE result is returned as a nullable value; null rows are returned as null map values, matching the source query."
  ]
}
```