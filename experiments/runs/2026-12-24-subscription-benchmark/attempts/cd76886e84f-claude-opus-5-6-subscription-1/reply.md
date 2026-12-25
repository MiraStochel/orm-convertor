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

FILE: Person.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDate;
import java.time.LocalDateTime;

public class Person {
    private long id;
    private String firstName = "";
    private String lastName = "";
    private String gender = "";
    private LocalDate birthday;
    private LocalDateTime creationDate;
    private String locationIp = "";
    private String browserUsed = "";
    private long locationCityId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getGender() {
        return gender;
    }

    public void setGender(String gender) {
        this.gender = gender;
    }

    public LocalDate getBirthday() {
        return birthday;
    }

    public void setBirthday(LocalDate birthday) {
        this.birthday = birthday;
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

    public long getLocationCityId() {
        return locationCityId;
    }

    public void setLocationCityId(long locationCityId) {
        this.locationCityId = locationCityId;
    }
}
```

FILE: Person_knows_Person.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Person_knows_Person {
    private long person1Id;
    private long person2Id;
    private LocalDateTime creationDate;

    public long getPerson1Id() {
        return person1Id;
    }

    public void setPerson1Id(long person1Id) {
        this.person1Id = person1Id;
    }

    public long getPerson2Id() {
        return person2Id;
    }

    public void setPerson2Id(long person2Id) {
        this.person2Id = person2Id;
    }

    public LocalDateTime getCreationDate() {
        return creationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.creationDate = creationDate;
    }
}
```

FILE: Place.java | JavaEntity
```java
package LdbcSnb;

public class Place {
    private long id;
    private String name = "";
    private String url = "";
    private String type = "";
    private Long partOfPlaceId;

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

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public Long getPartOfPlaceId() {
        return partOfPlaceId;
    }

    public void setPartOfPlaceId(Long partOfPlaceId) {
        this.partOfPlaceId = partOfPlaceId;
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

FILE: TagClass.java | JavaEntity
```java
package LdbcSnb;

public class TagClass {
    private long id;
    private String name = "";
    private String url = "";
    private Long subclassOfTagClassId;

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

    public Long getSubclassOfTagClassId() {
        return subclassOfTagClassId;
    }

    public void setSubclassOfTagClassId(Long subclassOfTagClassId) {
        this.subclassOfTagClassId = subclassOfTagClassId;
    }
}
```

FILE: LdbcBi10Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcBi10Mapper">
  <select id="ldbcBi10" resultType="map"><![CDATA[
SELECT TOP (100) e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
FROM {{schema}}.Person AS e
JOIN {{schema}}.Place AS ci ON ci.Id = e.LocationCityId
JOIN {{schema}}.Place AS co ON co.Id = ci.PartOfPlaceId
JOIN {{schema}}.Message AS m ON m.CreatorPersonId = e.Id
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
WHERE co.Name = #{country}
  AND e.Id <> #{personId}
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
  ]]></select>
</mapper>
```

FILE: LdbcBi10Mapper.java | JavaQuery
```java
package LdbcSnb;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface LdbcBi10Mapper {
    List<Map<String, Object>> ldbcBi10(
            @Param("personId") long personId,
            @Param("country") String country,
            @Param("tagClass") String tagClass);
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt of the interface (Claude Agent SDK / Claude Code) with general instructions, including a note on the model's writing speed; not used for the translation",
    "The user's email address, attached automatically by the interface; ignored and not repeated here",
    "Environment information supplied by the interface (working directory, operating system, shell, model name, current date); ignored except for the model name given in this report"
  ],
  "assumptions": [
    "The namespace LdbcSnb of the input is kept unchanged as the Java package, although Java convention would write it in lower case.",
    "The query file LdbcBi10.sql becomes the mapper LdbcBi10Mapper with the method ldbcBi10.",
    "personId is declared as a primitive long, because it is compared with BIGINT columns; an int argument is widened to it.",
    "The properties keep their names in the JavaBean spelling: a field with a lower-case first letter and a getter and setter such as getId and setId.",
    "DATETIME2(3) / DateTime is mapped to java.time.LocalDateTime and DATE / DateOnly to java.time.LocalDate; nullable long becomes Long, non-nullable long and int become primitives.",
    "The empty-string initial values of the non-nullable C# string properties are kept as field initialisers.",
    "The SQL text is kept as in the input, apart from the parameter syntax; it stands in a CDATA section because of the <> operator.",
    "Each occurrence of #{personId} becomes a JDBC parameter of its own with the same value, which does not change the result.",
    "The rows are returned as List<Map<String, Object>> with the column labels ExpertCandidatePersonId, TagName and MessageCount as keys; none of these columns can be NULL.",
    "The code was neither compiled nor run."
  ]
}
```