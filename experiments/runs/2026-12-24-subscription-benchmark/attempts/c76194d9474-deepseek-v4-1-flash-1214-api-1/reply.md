FILE: Message.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Message {
    private long Id;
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

    public long getId() {
        return Id;
    }

    public void setId(long id) {
        Id = id;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        CreationDate = creationDate;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String locationIp) {
        LocationIp = locationIp;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String browserUsed) {
        BrowserUsed = browserUsed;
    }

    public String getContent() {
        return Content;
    }

    public void setContent(String content) {
        Content = content;
    }

    public String getImageFile() {
        return ImageFile;
    }

    public void setImageFile(String imageFile) {
        ImageFile = imageFile;
    }

    public int getLength() {
        return Length;
    }

    public void setLength(int length) {
        Length = length;
    }

    public long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long creatorPersonId) {
        CreatorPersonId = creatorPersonId;
    }

    public long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(long locationCountryId) {
        LocationCountryId = locationCountryId;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long parentMessageId) {
        ParentMessageId = parentMessageId;
    }

    public long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(long rootPostId) {
        RootPostId = rootPostId;
    }

    public long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(long containerForumId) {
        ContainerForumId = containerForumId;
    }

    public String getRootPostLanguage() {
        return RootPostLanguage;
    }

    public void setRootPostLanguage(String rootPostLanguage) {
        RootPostLanguage = rootPostLanguage;
    }
}
```

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package Shop;

public class Message_hasTag_Tag {
    private long MessageId;
    private long TagId;

    public long getMessageId() {
        return MessageId;
    }

    public void setMessageId(long messageId) {
        MessageId = messageId;
    }

    public long getTagId() {
        return TagId;
    }

    public void setTagId(long tagId) {
        TagId = tagId;
    }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

public class Tag {
    private long Id;
    private String Name = "";
    private String Url = "";
    private long TypeTagClassId;

    public long getId() {
        return Id;
    }

    public void setId(long id) {
        Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String url) {
        Url = url;
    }

    public long getTypeTagClassId() {
        return TypeTagClassId;
    }

    public void setTypeTagClassId(long typeTagClassId) {
        TypeTagClassId = typeTagClassId;
    }
}
```

FILE: LdbcBi7Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
    PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
    "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.LdbcBi7Mapper">
    <select id="LdbcBi7" resultType="map">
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
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface LdbcBi7Mapper {
    List<Map<String, Object>> LdbcBi7(@Param("tag") String tag);
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The single query is exposed through mapper interface Shop.LdbcBi7Mapper and statement/method LdbcBi7, preserving the input query name.",
    "C# DateTime is represented as java.time.LocalDateTime and nullable long as java.lang.Long.",
    "The projection is returned as List<Map<String, Object>> with the SQL column labels as map keys.",
    "Entity field names preserve the input property spelling; standard JavaBeans-style getters and setters are supplied."
  ]
}
```