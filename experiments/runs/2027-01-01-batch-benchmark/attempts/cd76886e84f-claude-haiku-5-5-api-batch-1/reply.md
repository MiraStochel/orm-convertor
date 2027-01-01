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

    public long getId() { return Id; }
    public void setId(long value) { this.Id = value; }

    public LocalDateTime getCreationDate() { return CreationDate; }
    public void setCreationDate(LocalDateTime value) { this.CreationDate = value; }

    public String getLocationIp() { return LocationIp; }
    public void setLocationIp(String value) { this.LocationIp = value; }

    public String getBrowserUsed() { return BrowserUsed; }
    public void setBrowserUsed(String value) { this.BrowserUsed = value; }

    public String getContent() { return Content; }
    public void setContent(String value) { this.Content = value; }

    public String getImageFile() { return ImageFile; }
    public void setImageFile(String value) { this.ImageFile = value; }

    public int getLength() { return Length; }
    public void setLength(int value) { this.Length = value; }

    public long getCreatorPersonId() { return CreatorPersonId; }
    public void setCreatorPersonId(long value) { this.CreatorPersonId = value; }

    public long getLocationCountryId() { return LocationCountryId; }
    public void setLocationCountryId(long value) { this.LocationCountryId = value; }

    public Long getParentMessageId() { return ParentMessageId; }
    public void setParentMessageId(Long value) { this.ParentMessageId = value; }

    public long getRootPostId() { return RootPostId; }
    public void setRootPostId(long value) { this.RootPostId = value; }

    public long getContainerForumId() { return ContainerForumId; }
    public void setContainerForumId(long value) { this.ContainerForumId = value; }

    public String getRootPostLanguage() { return RootPostLanguage; }
    public void setRootPostLanguage(String value) { this.RootPostLanguage = value; }
}
```

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package LdbcSnb;

public class Message_hasTag_Tag {
    private long MessageId;
    private long TagId;

    public long getMessageId() { return MessageId; }
    public void setMessageId(long value) { this.MessageId = value; }

    public long getTagId() { return TagId; }
    public void setTagId(long value) { this.TagId = value; }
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

    public long getId() { return Id; }
    public void setId(long value) { this.Id = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { this.LastName = value; }

    public String getGender() { return Gender; }
    public void setGender(String value) { this.Gender = value; }

    public LocalDate getBirthday() { return Birthday; }
    public void setBirthday(LocalDate value) { this.Birthday = value; }

    public LocalDateTime getCreationDate() { return CreationDate; }
    public void setCreationDate(LocalDateTime value) { this.CreationDate = value; }

    public String getLocationIp() { return LocationIp; }
    public void setLocationIp(String value) { this.LocationIp = value; }

    public String getBrowserUsed() { return BrowserUsed; }
    public void setBrowserUsed(String value) { this.BrowserUsed = value; }

    public long getLocationCityId() { return LocationCityId; }
    public void setLocationCityId(long value) { this.LocationCityId = value; }
}
```

FILE: Person_knows_Person.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Person_knows_Person {
    private long Person1Id;
    private long Person2Id;
    private LocalDateTime CreationDate;

    public long getPerson1Id() { return Person1Id; }
    public void setPerson1Id(long value) { this.Person1Id = value; }

    public long getPerson2Id() { return Person2Id; }
    public void setPerson2Id(long value) { this.Person2Id = value; }

    public LocalDateTime getCreationDate() { return CreationDate; }
    public void setCreationDate(LocalDateTime value) { this.CreationDate = value; }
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

    public long getId() { return Id; }
    public void setId(long value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getUrl() { return Url; }
    public void setUrl(String value) { this.Url = value; }

    public String getType() { return Type; }
    public void setType(String value) { this.Type = value; }

    public Long getPartOfPlaceId() { return PartOfPlaceId; }
    public void setPartOfPlaceId(Long value) { this.PartOfPlaceId = value; }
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

    public long getId() { return Id; }
    public void setId(long value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getUrl() { return Url; }
    public void setUrl(String value) { this.Url = value; }

    public long getTypeTagClassId() { return TypeTagClassId; }
    public void setTypeTagClassId(long value) { this.TypeTagClassId = value; }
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

    public long getId() { return Id; }
    public void setId(long value) { this.Id = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getUrl() { return Url; }
    public void setUrl(String value) { this.Url = value; }

    public Long getSubclassOfTagClassId() { return SubclassOfTagClassId; }
    public void setSubclassOfTagClassId(Long value) { this.SubclassOfTagClassId = value; }
}
```

FILE: LdbcBi10.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcBi10">
  <select id="ldbcBi10" resultType="map">
    SELECT TOP (100) e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
    FROM {{schema}}.Person AS e
    JOIN {{schema}}.Place AS ci ON ci.Id = e.LocationCityId
    JOIN {{schema}}.Place AS co ON co.Id = ci.PartOfPlaceId
    JOIN {{schema}}.Message AS m ON m.CreatorPersonId = e.Id
    JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
    JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
    WHERE co.Name = #{country}
      AND e.Id &lt;&gt; #{personId}
      AND (e.Id IN (SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                    JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                    JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                    WHERE k1.Person1Id = #{personId})
           OR e.Id IN (SELECT k4.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                       JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                       JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                       JOIN {{schema}}.Person_knows_Person AS k4 ON k4.Person1Id = k3.Person2Id
                       WHERE k1.Person1Id = #{personId}))
      AND e.Id NOT IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = #{personId})
      AND e.Id NOT IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                       JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                       WHERE k1.Person1Id = #{personId})
      AND EXISTS (
          SELECT ct.TagId FROM {{schema}}.Message_hasTag_Tag AS ct
          JOIN {{schema}}.Tag AS ctt ON ctt.Id = ct.TagId
          JOIN {{schema}}.TagClass AS tc ON tc.Id = ctt.TypeTagClassId
          WHERE ct.MessageId = m.Id AND tc.Name = #{tagClass})
    GROUP BY e.Id, t.Name
    ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
  </select>
</mapper>
```

FILE: LdbcBi10.java | JavaQuery
```java
package LdbcSnb;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface LdbcBi10 {
    List<Map<String, Object>> ldbcBi10(@Param("personId") long personId, @Param("country") String country, @Param("tagClass") String tagClass);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not confirmed by the model itself",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, following the rule that the package is the input's namespace where it has one; the example Shop was not used.",
    "Java field names keep the input spelling (Id, CreationDate, ...), with getters and setters named getX/setX after them.",
    "Setter parameters are named value to avoid shadowing the field names.",
    "C# long maps to Java long, long? to Long, int to int, string to String, DateTime to java.time.LocalDateTime, DateOnly to java.time.LocalDate.",
    "The personId argument is a 64-bit integer (long), because Person.Id is BIGINT.",
    "The SQL text is the T-SQL of the input unchanged except that each @parameter becomes #{parameter}, the less-than-greater-than operator is written as &lt;&gt; to keep the XML well formed, and the schema placeholder {{schema}} is kept unbracketed as in the input.",
    "The result is a projection, so resultType=\"map\" and the interface returns List<Map<String, Object>>; the map keys are the column labels ExpertCandidatePersonId, TagName and MessageCount.",
    "The mapper document declares the MyBatis 3.0 mapper DTD by its public identifier; that DTD is bundled with the MyBatis jar, so no network access is needed.",
    "The mapper document is named LdbcBi10.xml and its namespace LdbcSnb.LdbcBi10 matches the interface LdbcBi10.java.",
    "The Message, Person and other entity classes are not used by the query, so they are only domain classes; they hold no mapping annotations, as required.",
    "Parameters keep the plain #{name} form with no jdbcType, since the caller passes non-null values and the driver binds strings as nvarchar."
  ]
}
```