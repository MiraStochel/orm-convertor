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
    SELECT m.CreationDate AS MessageCreationDate,
           COALESCE(m.Content, m.ImageFile) AS MessageContent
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
  "model": "Claude, by Anthropic (exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, rather than the example name Shop; the mapper namespace is therefore LdbcSnb.LdbcIs4.",
    "Every table reference is written as [{{schema}}].[Message], with the schema placeholder inside brackets, so that it is replaced textually before compilation.",
    "The messageId parameter is declared as primitive long in the interface, matching the BIGINT column Id; an integer argument is accepted by direct call and by reflective invocation through widening.",
    "The projection uses resultType=\"map\" with the column labels MessageCreationDate and MessageContent as keys; MyBatis takes the labels from the result set metadata with useColumnLabel on by default.",
    "With callSettersOnNulls=false, MyBatis omits a key from the map when its column value is NULL. The caller reads the fields by key, and a missing key reads as null, so the rows compare equal to the source.",
    "CreationDate (DATETIME2(3)) reaches the map as a java.sql.Timestamp, and MessageContent as a String, through the default JDBC type handling.",
    "The mapper document declares the MyBatis 3.0 mapper DTD by its public identifier; MyBatis resolves that DTD from its own resources, so validation needs no network access.",
    "The query returns at most one row, because Id is the primary key and the filter is an equality on it."
  ]
}
```