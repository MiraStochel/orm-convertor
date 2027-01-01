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
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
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
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, and not the example name Shop.",
    "The query is named ldbcIs4, the mapper interface and namespace are LdbcIs4 (file name of the query), and the mapper document is LdbcIs4.xml.",
    "The parameter messageId is a Java long, because the source column Message.Id is BIGINT and the source type is long; the caller's integer argument widens to long at compile time.",
    "The result is a projection, so resultType is map and the method returns List<Map<String, Object>>; the keys are the column labels MessageCreationDate and MessageContent, which MyBatis takes from getColumnLabel with useColumnLabel at its default of true.",
    "The table is written as [{{schema}}].[Message] with brackets, so the schema placeholder is the only schema text in the SQL.",
    "The mapper documents use the public DTD identifier of MyBatis 3 mapper documents; MyBatis resolves it to the DTD bundled in its jar, so no network access is needed.",
    "The entity Message maps DATETIME2 to java.time.LocalDateTime and the nullable BIGINT ParentMessageId to java.lang.Long; the entity is not used by the query and only serves as the domain class.",
    "The T-SQL COALESCE of nvarchar Content and varchar ImageFile is left as in the source; SQL Server returns nvarchar, which the driver delivers as String.",
    "The entity keeps the empty-string defaults of the source for LocationIp and BrowserUsed; the nullable source properties are plain nullable Java references."
  ]
}
```