FILE: Forum.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Forum {
    private long Id;
    private String Title = "";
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
    private String Name = "";
    private String Url = "";
    private String Type = "";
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

FILE: TagClass.java | JavaEntity
```java
package LdbcSnb;

public class TagClass {
    private long Id;
    private String Name = "";
    private String Url = "";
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

FILE: LdbcBi3.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcBi3">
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

FILE: LdbcBi3.java | JavaQuery
```java
package LdbcSnb;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface LdbcBi3 {
    List<Map<String, Object>> ldbcBi3(@Param("tagClass") String tagClass, @Param("country") String country);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not reported by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input; the 'Shop' in the rules was read as a format example, not as a required name.",
    "Property names are kept as in the input (Id, Title, CreationDate, ...) for the fields; getters and setters are getX/setX as Java bean convention requires.",
    "Type mapping: long to long, long? to Long, int to int, string to String, DateTime to java.time.LocalDateTime, DateOnly to java.time.LocalDate.",
    "Non-nullable string properties keep the C# initializer \"\" as the Java field initializer; nullable and other properties have no initializer.",
    "The domain classes are produced for every input .cs file; no query maps to them because LdbcBi3 returns a projection with resultType=\"map\".",
    "The query is named ldbcBi3 in the mapper document and the interface method; the mapper interface is LdbcBi3, and the namespace is LdbcSnb.LdbcBi3.",
    "The method returns List<Map<String, Object>>, so the TRow type is Map<String, Object>.",
    "The SQL is kept as written in the input, with {{schema}} left in place for every table, and @country and @tagClass rewritten as #{country} and #{tagClass}.",
    "The SQL has no characters that need XML escaping, so it is written without CDATA.",
    "All projected columns are non-null: ModeratorPersonId is joined through Person and cannot be null in the result, and the other values are NOT NULL columns, so callSettersOnNulls=false does not drop any map entry.",
    "The map keys are the column labels ForumId, ForumTitle, ForumCreationDate, PersonId and MessageCount, as set by the aliases.",
    "The translation was not run against the database; the equivalence of the rows is reasoned from the SQL text, not tested."
  ]
}
```