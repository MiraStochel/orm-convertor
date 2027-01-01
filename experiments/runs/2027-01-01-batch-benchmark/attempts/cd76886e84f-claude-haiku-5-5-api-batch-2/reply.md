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

FILE: Person.java | JavaEntity
```java
package Shop;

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
package Shop;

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
package Shop;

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

FILE: TagClass.java | JavaEntity
```java
package Shop;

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

FILE: LdbcBi10.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.LdbcBi10">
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
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface LdbcBi10 {
    List<Map<String, Object>> ldbcBi10(@Param("personId") int personId, @Param("country") String country, @Param("tagClass") String tagClass);
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Shop, as the explicit examples in the rules state (package Shop;), although the input's namespace is LdbcSnb.",
    "Every table is written as {{schema}}.<Table> in the SQL text, as in the input; the placeholder is left for the caller to replace.",
    "The SQL is copied unchanged except that @personId, @country and @tagClass become #{personId}, #{country} and #{tagClass}, and the '<>' operator is written as &lt;&gt; so that the XML is well formed.",
    "personId is mapped to Java int, matching the integer argument the caller passes; it is compared with bigint columns, which SQL Server converts implicitly.",
    "country and tagClass are mapped to String, sent as nvarchar by the driver; the comparisons use the column collation, as in the source.",
    "The projection uses resultType=\"map\"; the map keys are the column labels ExpertCandidatePersonId, TagName and MessageCount, which MyBatis takes from the result set metadata.",
    "The interface returns List<Map<String, Object>>, the row type of the map result; the order of rows is not compared, so the ORDER BY is kept only for fidelity.",
    "The mapper DTD is declared by its public identifier (-//mybatis.org//DTD Mapper 3.0//EN), which MyBatis resolves locally without network access.",
    "Domain classes use Java types: bigint as long, nullable bigint as Long, int as int, nvarchar/varchar as String, DATETIME2 as LocalDateTime and DATE as LocalDate; they carry the non-null string defaults of the input, have no annotations, and are not used by the query.",
    "Domain class files and the interface are compiled against MyBatis only; no other library is needed."
  ]
}
```