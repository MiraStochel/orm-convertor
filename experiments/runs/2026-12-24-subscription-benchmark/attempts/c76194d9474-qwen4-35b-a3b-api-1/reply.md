FILE: Message.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Message
{
    private long Id;

    private LocalDateTime CreationDate;

    private String LocationIp;

    private String BrowserUsed;

    private String Content;

    private String ImageFile;

    private int Length;

    private long CreatorPersonId;

    private long LocationCountryId;

    private Long ParentMessageId;

    private long RootPostId;

    private long ContainerForumId;

    private String RootPostLanguage;

    public long getId()
    {
        return Id;
    }

    public void setId(long Id)
    {
        this.Id = Id;
    }

    public LocalDateTime getCreationDate()
    {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate)
    {
        this.CreationDate = CreationDate;
    }

    public String getLocationIp()
    {
        return LocationIp;
    }

    public void setLocationIp(String LocationIp)
    {
        this.LocationIp = LocationIp;
    }

    public String getBrowserUsed()
    {
        return BrowserUsed;
    }

    public void setBrowserUsed(String BrowserUsed)
    {
        this.BrowserUsed = BrowserUsed;
    }

    public String getContent()
    {
        return Content;
    }

    public void setContent(String Content)
    {
        this.Content = Content;
    }

    public String getImageFile()
    {
        return ImageFile;
    }

    public void setImageFile(String ImageFile)
    {
        this.ImageFile = ImageFile;
    }

    public int getLength()
    {
        return Length;
    }

    public void setLength(int Length)
    {
        this.Length = Length;
    }

    public long getCreatorPersonId()
    {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long CreatorPersonId)
    {
        this.CreatorPersonId = CreatorPersonId;
    }

    public long getLocationCountryId()
    {
        return LocationCountryId;
    }

    public void setLocationCountryId(long LocationCountryId)
    {
        this.LocationCountryId = LocationCountryId;
    }

    public Long getParentMessageId()
    {
        return ParentMessageId;
    }

    public void setParentMessageId(Long ParentMessageId)
    {
        this.ParentMessageId = ParentMessageId;
    }

    public long getRootPostId()
    {
        return RootPostId;
    }

    public void setRootPostId(long RootPostId)
    {
        this.RootPostId = RootPostId;
    }

    public long getContainerForumId()
    {
        return ContainerForumId;
    }

    public void setContainerForumId(long ContainerForumId)
    {
        this.ContainerForumId = ContainerForumId;
    }

    public String getRootPostLanguage()
    {
        return RootPostLanguage;
    }

    public void setRootPostLanguage(String RootPostLanguage)
    {
        this.RootPostLanguage = RootPostLanguage;
    }
}
```

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package Shop;

public class Message_hasTag_Tag
{
    private long MessageId;

    private long TagId;

    public long getMessageId()
    {
        return MessageId;
    }

    public void setMessageId(long MessageId)
    {
        this.MessageId = MessageId;
    }

    public long getTagId()
    {
        return TagId;
    }

    public void setTagId(long TagId)
    {
        this.TagId = TagId;
    }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

public class Tag
{
    private long Id;

    private String Name;

    private String Url;

    private long TypeTagClassId;

    public long getId()
    {
        return Id;
    }

    public void setId(long Id)
    {
        this.Id = Id;
    }

    public String getName()
    {
        return Name;
    }

    public void setName(String Name)
    {
        this.Name = Name;
    }

    public String getUrl()
    {
        return Url;
    }

    public void setUrl(String Url)
    {
        this.Url = Url;
    }

    public long getTypeTagClassId()
    {
        return TypeTagClassId;
    }

    public void setTypeTagClassId(long TypeTagClassId)
    {
        this.TypeTagClassId = TypeTagClassId;
    }
}
```

FILE: LdbcBi7Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.LdbcBi7Mapper">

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
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface LdbcBi7Mapper
{
    List<Map<String, Object>> ldbcBi7(@Param("tag") String tag);
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Method and statement identifier: the source file is LdbcBi7.sql, but the calling specification names the query `ldbcBi7`; the mapper method and the <select id> are therefore `ldbcBi7`. The mapper interface is named after the input file (LdbcBi7Mapper), its document carries the matching namespace Shop.LdbcBi7Mapper.",
    "The query returns a projection, so resultType=\"map\" is used and the method returns List<Map<String, Object>>; the map keys are the column labels RelatedTagName and ReplyCount exactly as the T-SQL aliases spell them.",
    "The SQL text is kept verbatim as T-SQL, including TOP (100), the ORDER BY on the column alias and the NOT EXISTS subquery; only @tag became #{tag}. The {{schema}} token is left literally in every table reference so the caller can substitute the real schema.",
    "Type mapping for the domain classes: C# long -> long (BIGINT), int -> int (INT), DateTime -> java.time.LocalDateTime (DATETIME2), nullable long -> java.lang.Long, nullable string -> String, string -> String. Field names keep the input's PascalCase spelling; accessors follow the JavaBean form (getId/setId, getCreationDate/setCreationDate, ...). The C# initialisers (`= \"\"`) are not reproduced, so string fields default to null.",
    "Message, Message_hasTag_Tag and Tag are translated as domain classes only: the single source query is a projection, so no resultMap and no entity resultType was needed, and the schema qualifier appears only in the SQL text.",
    "The string parameter is sent by the driver as nvarchar (sendStringParametersAsUnicode = true), matching the source's comparison of the nvarchar, binary-collated Tag.Name column, so the same rows are selected.",
    "No mybatis-config.xml, no type aliases, no type handlers and no databaseId were produced, since the caller builds its configuration in code."
  ]
}
```