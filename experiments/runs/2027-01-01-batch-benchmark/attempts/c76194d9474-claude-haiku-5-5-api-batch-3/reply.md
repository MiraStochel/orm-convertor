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

    public void setId(long Id) {
        this.Id = Id;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String LocationIp) {
        this.LocationIp = LocationIp;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String BrowserUsed) {
        this.BrowserUsed = BrowserUsed;
    }

    public String getContent() {
        return Content;
    }

    public void setContent(String Content) {
        this.Content = Content;
    }

    public String getImageFile() {
        return ImageFile;
    }

    public void setImageFile(String ImageFile) {
        this.ImageFile = ImageFile;
    }

    public int getLength() {
        return Length;
    }

    public void setLength(int Length) {
        this.Length = Length;
    }

    public long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long CreatorPersonId) {
        this.CreatorPersonId = CreatorPersonId;
    }

    public long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(long LocationCountryId) {
        this.LocationCountryId = LocationCountryId;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long ParentMessageId) {
        this.ParentMessageId = ParentMessageId;
    }

    public long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(long RootPostId) {
        this.RootPostId = RootPostId;
    }

    public long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(long ContainerForumId) {
        this.ContainerForumId = ContainerForumId;
    }

    public String getRootPostLanguage() {
        return RootPostLanguage;
    }

    public void setRootPostLanguage(String RootPostLanguage) {
        this.RootPostLanguage = RootPostLanguage;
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

    public void setMessageId(long MessageId) {
        this.MessageId = MessageId;
    }

    public long getTagId() {
        return TagId;
    }

    public void setTagId(long TagId) {
        this.TagId = TagId;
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

    public void setId(long Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String Url) {
        this.Url = Url;
    }

    public long getTypeTagClassId() {
        return TypeTagClassId;
    }

    public void setTypeTagClassId(long TypeTagClassId) {
        this.TypeTagClassId = TypeTagClassId;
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
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Shop, as the form requires; the input namespace LdbcSnb was not kept.",
    "Property names are kept as in the input (Id, CreationDate, ...), so the Java getters and setters are getId, getCreationDate, and so on.",
    "DATETIME2(3) maps to java.time.LocalDateTime for the Message.CreationDate property. The entity is not used by the query.",
    "Nullable C# types map to boxed Java types: long? to Long (ParentMessageId), string? to String. Non-nullable string properties keep the C# default of an empty string.",
    "The SQL keeps the placeholder {{schema}} in every table reference; it is replaced before compilation.",
    "The C# parameter @tag becomes #{tag} in the mapper, and the mapper method takes @Param(\"tag\") String tag.",
    "The result is a projection, so the query uses resultType=\"map\" and the mapper method returns List<Map<String, Object>>. The map keys are the column labels RelatedTagName and ReplyCount.",
    "The SQL text contains no characters that need XML escaping (no <, > or &), so it needs no CDATA section.",
    "The string parameter is sent as nvarchar by the driver default (sendStringParametersAsUnicode=true), so the comparison against the column runs with the column collation, as in the Dapper version.",
    "The DOCTYPE uses the MyBatis mapper 3.0 public identifier and the official DTD system identifier, so the mapper validates offline against the DTD bundled with MyBatis.",
    "The ORDER BY clause references the select alias ReplyCount, which SQL Server accepts; the result ordering is not compared by the caller."
  ]
}
```