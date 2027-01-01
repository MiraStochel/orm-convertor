FILE: Message.java | JavaEntity
```java
package Shop;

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
package Shop;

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
package Shop;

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

FILE: LdbcBi7.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.LdbcBi7">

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

FILE: LdbcBi7.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface LdbcBi7 {
    List<Map<String, Object>> ldbcBi7(@Param("tag") String tag);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Shop, as the literal 'package Shop;' in the rules states, although the input namespace is LdbcSnb.",
    "The {{schema}} placeholder is written literally in the SQL text of the mapper document, as the rules require.",
    "The T-SQL parameter @tag is written as the MyBatis parameter #{tag}; MyBatis binds it as a JDBC parameter.",
    "ldbcBi7 is a projection, so its mapper method returns List<Map<String, Object>> and its statement uses resultType=\"map\"; the map keys are the column labels RelatedTagName and ReplyCount.",
    "The SQL text is copied unchanged apart from the parameter syntax and the schema placeholder, so the ORDER BY alias ReplyCount, TOP (100) and the NOT EXISTS clause keep their T-SQL semantics.",
    "The SQL text contains no characters that are special in XML (<, > or &), so it needs no escaping or CDATA section.",
    "The mapper method and the statement id are named ldbcBi7, the mapper interface and its file are named LdbcBi7, and the namespace is Shop.LdbcBi7.",
    "The domain classes are translated from the input C# classes: long stays long, long? becomes Long, int stays int, string? becomes String, and DateTime becomes java.time.LocalDateTime for DATETIME2(3).",
    "The domain classes get no annotations and no mapper documents, because no query maps to them; Message, Message_hasTag_Tag and Tag are translated because the input contains them.",
    "The DOCTYPE of the mapper document is the public MyBatis 3.0 mapper DTD, which MyBatis resolves locally for validation."
  ]
}
```