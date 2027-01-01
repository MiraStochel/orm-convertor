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

FILE: LdbcBi7.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcBi7">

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
package LdbcSnb;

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
  "model": "Claude, Anthropic model (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, and not the literal example name Shop; the caller compiles whatever package is used consistently, so the mapper namespace and the interface use LdbcSnb.",
    "The mapper namespace is LdbcSnb.LdbcBi7 and the interface LdbcBi7 is named after the source file LdbcBi7.sql; the single method is ldbcBi7, as the caller invokes it.",
    "The SQL text is copied unchanged except that @tag became #{tag} and {{schema}} is kept as the schema of every table reference.",
    "The query returns a projection, so the mapper uses resultType=\"map\" and the interface returns List<Map<String, Object>>; the keys are the column labels RelatedTagName and ReplyCount.",
    "COUNT yields an int in SQL Server, so ReplyCount arrives as an Integer in the map; no cast is added.",
    "The T-SQL text, including TOP (100) with its ORDER BY, is unchanged, so the same rows are selected as in the source.",
    "The comparison t.Name = #{tag} relies on the column collation Latin1_General_100_BIN2 as in the source; the String parameter is sent as nvarchar by the driver in both versions.",
    "C# non-nullable reference properties with initializers (\"\") keep their initial value as Java field initializers; nullable C# properties (string?) map to nullable Java String, and long? maps to Long.",
    "DATETIME2(3) maps to java.time.LocalDateTime; the time zone is UTC in the caller, so no zone conversion is involved.",
    "The int Length maps to Java int, and bigint columns map to Java long; no annotations are used on the entities, as required.",
    "The mapper document uses the public DTD identifier -//mybatis.org//DTD Mapper 3.0//EN with the system identifier http://mybatis.org/dtd/mybatis-3-mapper.dtd, which MyBatis resolves from its own jar.",
    "No parameterType is declared; MyBatis takes the type of the String argument from its runtime value.",
    "The entity classes have no constructors beyond the implicit default one, and no other code is produced."
  ]
}
```