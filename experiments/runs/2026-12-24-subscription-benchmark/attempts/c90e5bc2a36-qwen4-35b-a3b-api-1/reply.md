FILE: Forum.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Forum {

    private long Id;

    private String Title;

    private LocalDateTime CreationDate;

    private Long ModeratorPersonId;

    public long getId() {
        return Id;
    }

    public void setId(long Id) {
        this.Id = Id;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String Title) {
        this.Title = Title;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }

    public Long getModeratorPersonId() {
        return ModeratorPersonId;
    }

    public void setModeratorPersonId(Long ModeratorPersonId) {
        this.ModeratorPersonId = ModeratorPersonId;
    }
}
```

FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Message {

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
package LdbcSnb;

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

FILE: Person.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDate;
import java.time.LocalDateTime;

public class Person {

    private long Id;

    private String FirstName;

    private String LastName;

    private String Gender;

    private LocalDate Birthday;

    private LocalDateTime CreationDate;

    private String LocationIp;

    private String BrowserUsed;

    private long LocationCityId;

    public long getId() {
        return Id;
    }

    public void setId(long Id) {
        this.Id = Id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getGender() {
        return Gender;
    }

    public void setGender(String Gender) {
        this.Gender = Gender;
    }

    public LocalDate getBirthday() {
        return Birthday;
    }

    public void setBirthday(LocalDate Birthday) {
        this.Birthday = Birthday;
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

    public long getLocationCityId() {
        return LocationCityId;
    }

    public void setLocationCityId(long LocationCityId) {
        this.LocationCityId = LocationCityId;
    }
}
```

FILE: Place.java | JavaEntity
```java
package LdbcSnb;

public class Place {

    private long Id;

    private String Name;

    private String Url;

    private String Type;

    private Long PartOfPlaceId;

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

    public String getType() {
        return Type;
    }

    public void setType(String Type) {
        this.Type = Type;
    }

    public Long getPartOfPlaceId() {
        return PartOfPlaceId;
    }

    public void setPartOfPlaceId(Long PartOfPlaceId) {
        this.PartOfPlaceId = PartOfPlaceId;
    }
}
```

FILE: Tag.java | JavaEntity
```java
package LdbcSnb;

public class Tag {

    private long Id;

    private String Name;

    private String Url;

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

FILE: TagClass.java | JavaEntity
```java
package LdbcSnb;

public class TagClass {

    private long Id;

    private String Name;

    private String Url;

    private Long SubclassOfTagClassId;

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

    public Long getSubclassOfTagClassId() {
        return SubclassOfTagClassId;
    }

    public void setSubclassOfTagClassId(Long SubclassOfTagClassId) {
        this.SubclassOfTagClassId = SubclassOfTagClassId;
    }
}
```

FILE: LdbcBi3Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcBi3Mapper">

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
package LdbcSnb;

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
  "model": "Qwen (Qwen3 series) instruct large language model; the exact version identifier is not disclosed to me.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input namespace is 'LdbcSnb', so the rule 'all classes in one package (package Shop; - the namespace of the input where it has one)' was read as an example placeholder and the input namespace 'LdbcSnb' was used for the domain classes, the mapper interface and the mapper namespace 'LdbcSnb.LdbcBi3Mapper'.",
    "The single source query 'LdbcBi3.sql' became one mapper interface named after that source, LdbcBi3Mapper (files LdbcBi3Mapper.java / LdbcBi3Mapper.xml), holding the one method 'ldbcBi3' under the name the caller uses; parameters are 'tagClass' then 'country', both String with @Param.",
    "The query returns a projection, so resultType=\"map\" is used and the return type is List<Map<String, Object>>; the column labels ForumId, ForumTitle, ForumCreationDate, PersonId, MessageCount are kept exactly as aliases in the SQL, and with mapUnderscoreToCamelCase=false they are also the map keys.",
    "Type mapping for the entity classes: long -> long, int -> int, string -> String, nullable long -> java.lang.Long, DateTime (DATETIME2) -> java.time.LocalDateTime, DateOnly (DATE) -> java.time.LocalDate. These classes carry no annotations and no mapper refers to them (the only query returns a map), but all input files were translated.",
    "Field names were kept verbatim as in the C# sources (Id, Title, CreationDate, ModeratorPersonId, ...); accessors follow the JavaBean form get<Name>/set<Name> (getId, setId, ...), which is the only spelling Java allows for a getter/setter pair.",
    "The T-SQL was carried over unchanged: TOP (20), the join order, the GROUP BY list and the ORDER BY MessageCount DESC, f.Id ASC are identical to the source, so the same rows and the same twenty rows are produced; only @country / @tagClass were rewritten as #{country} / #{tagClass}.",
    "The literal placeholder {{schema}} was written in front of every table name in the SQL text, exactly as the input writes it, for later textual replacement.",
    "With the caller's defaults (callSettersOnNulls=false) a null column value is simply absent from the returned map; a Forum row whose ModeratorPersonId is NULL therefore yields a map without the key 'PersonId'. This is the configured MyBatis default and was not altered, since the caller's configuration may not be changed.",
    "The mapper document declares the standard MyBatis 3 mapper DOCTYPE; MyBatis resolves it from its own jar, so no network access is needed for validation.",
    "No DDL, configuration file, type alias, type handler, databaseId or result map was written, and no schema, namespace or table other than those of the input appears anywhere in the translation."
  ]
}
```