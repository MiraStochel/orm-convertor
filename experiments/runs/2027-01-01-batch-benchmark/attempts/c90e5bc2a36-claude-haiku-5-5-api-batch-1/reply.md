FILE: Forum.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Forum {
    private long Id;
    private String Title = "";
    private LocalDateTime CreationDate;
    private Long ModeratorPersonId;

    public long getId() {
        return Id;
    }

    public void setId(long value) {
        this.Id = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public Long getModeratorPersonId() {
        return ModeratorPersonId;
    }

    public void setModeratorPersonId(Long value) {
        this.ModeratorPersonId = value;
    }
}
```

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

    public void setId(long value) {
        this.Id = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String value) {
        this.LocationIp = value;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String value) {
        this.BrowserUsed = value;
    }

    public String getContent() {
        return Content;
    }

    public void setContent(String value) {
        this.Content = value;
    }

    public String getImageFile() {
        return ImageFile;
    }

    public void setImageFile(String value) {
        this.ImageFile = value;
    }

    public int getLength() {
        return Length;
    }

    public void setLength(int value) {
        this.Length = value;
    }

    public long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long value) {
        this.CreatorPersonId = value;
    }

    public long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(long value) {
        this.LocationCountryId = value;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long value) {
        this.ParentMessageId = value;
    }

    public long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(long value) {
        this.RootPostId = value;
    }

    public long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(long value) {
        this.ContainerForumId = value;
    }

    public String getRootPostLanguage() {
        return RootPostLanguage;
    }

    public void setRootPostLanguage(String value) {
        this.RootPostLanguage = value;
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

    public void setMessageId(long value) {
        this.MessageId = value;
    }

    public long getTagId() {
        return TagId;
    }

    public void setTagId(long value) {
        this.TagId = value;
    }
}
```

FILE: Person.java | JavaEntity
```java
package Shop;

import java.time.LocalDate;
import java.time.LocalDateTime;

public class Person {
    private long Id;
    private String FirstName = "";
    private String LastName = "";
    private String Gender = "";
    private LocalDate Birthday;
    private LocalDateTime CreationDate;
    private String LocationIp = "";
    private String BrowserUsed = "";
    private long LocationCityId;

    public long getId() {
        return Id;
    }

    public void setId(long value) {
        this.Id = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getGender() {
        return Gender;
    }

    public void setGender(String value) {
        this.Gender = value;
    }

    public LocalDate getBirthday() {
        return Birthday;
    }

    public void setBirthday(LocalDate value) {
        this.Birthday = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String value) {
        this.LocationIp = value;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String value) {
        this.BrowserUsed = value;
    }

    public long getLocationCityId() {
        return LocationCityId;
    }

    public void setLocationCityId(long value) {
        this.LocationCityId = value;
    }
}
```

FILE: Place.java | JavaEntity
```java
package Shop;

public class Place {
    private long Id;
    private String Name = "";
    private String Url = "";
    private String Type = "";
    private Long PartOfPlaceId;

    public long getId() {
        return Id;
    }

    public void setId(long value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String value) {
        this.Url = value;
    }

    public String getType() {
        return Type;
    }

    public void setType(String value) {
        this.Type = value;
    }

    public Long getPartOfPlaceId() {
        return PartOfPlaceId;
    }

    public void setPartOfPlaceId(Long value) {
        this.PartOfPlaceId = value;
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

    public void setId(long value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String value) {
        this.Url = value;
    }

    public long getTypeTagClassId() {
        return TypeTagClassId;
    }

    public void setTypeTagClassId(long value) {
        this.TypeTagClassId = value;
    }
}
```

FILE: TagClass.java | JavaEntity
```java
package Shop;

public class TagClass {
    private long Id;
    private String Name = "";
    private String Url = "";
    private Long SubclassOfTagClassId;

    public long getId() {
        return Id;
    }

    public void setId(long value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String value) {
        this.Url = value;
    }

    public Long getSubclassOfTagClassId() {
        return SubclassOfTagClassId;
    }

    public void setSubclassOfTagClassId(Long value) {
        this.SubclassOfTagClassId = value;
    }
}
```

FILE: LdbcBi3Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.LdbcBi3Mapper">
  <select id="ldbcBi3" resultType="map">
    SELECT TOP (20) f.Id AS ForumId, f.Title AS ForumTitle, f.CreationDate AS ForumCreationDate,
           f.ModeratorPersonId AS PersonId, COUNT(DISTINCT m.Id) AS MessageCount
    FROM {{schema}}.Place AS co
    JOIN {{schema}}.Place AS ci ON ci.PartOfPlaceId = co.Id
    JOIN {{schema}}.Person AS p ON p.LocationCityId = ci.Id
    JOIN {{schema}}.Forum AS f ON f.ModeratorPersonId = p.Id
    JOIN {{schema}}.Message AS m ON m.ContainerForumId = f.Id
    JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
    JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
    JOIN {{schema}}.TagClass AS tc ON tc.Id = t.TypeTagClassId
    WHERE co.Name = #{country} AND tc.Name = #{tagClass}
    GROUP BY f.Id, f.Title, f.CreationDate, f.ModeratorPersonId
    ORDER BY MessageCount DESC, f.Id ASC
  </select>
</mapper>
```

FILE: LdbcBi3Mapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface LdbcBi3Mapper {
    List<Map<String, Object>> ldbcBi3(@Param("tagClass") String tagClass, @Param("country") String country);
}
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Shop, as the rules specify with 'package Shop;', although the input's namespace is LdbcSnb.",
    "The query LdbcBi3.sql is translated to the mapper LdbcBi3Mapper (files LdbcBi3Mapper.xml and LdbcBi3Mapper.java); the mapper namespace is Shop.LdbcBi3Mapper and the statement id is ldbcBi3, the name of the query.",
    "Each C# entity is mapped to a Java class with the same name and the same property names kept as field names with getters and setters named by the usual Java convention (getId, setId and so on). The entity classes are not referenced by any query, since the only query returns a projection.",
    "Type mapping of the entities: bigint NOT NULL to long, bigint NULL to Long, int to int, DATETIME2(3) to java.time.LocalDateTime, DATE to java.time.LocalDate, nvarchar and varchar to String; string properties with a non-null default in the input keep the default \"\" and nullable strings have no default.",
    "The parameters are written as #{country} and #{tagClass} with no declared jdbcType or parameterType; MyBatis binds String values with setString, which the driver sends as nvarchar, as with Dapper.",
    "The SQL text is kept verbatim, with {{schema}} written before each table name and the @ parameters replaced by #{...}; the SQL has no characters that need XML escaping.",
    "The rows are read as maps (resultType=\"map\") keyed by the column labels ForumId, ForumTitle, ForumCreationDate, PersonId and MessageCount, whose value types are those the JDBC driver returns for bigint, datetime2 and int columns.",
    "The DOCTYPE uses the public identifier of the MyBatis 3 mapper DTD, which MyBatis resolves from its own bundled resource without network access.",
    "The interface method is named ldbcBi3 with the parameters tagClass and country in the order the caller passes them, and it returns List<Map<String, Object>>."
  ]
}
```