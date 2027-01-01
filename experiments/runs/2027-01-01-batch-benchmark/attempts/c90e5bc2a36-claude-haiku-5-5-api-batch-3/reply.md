FILE: Forum.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Forum {

    private long id;

    private String title = "";

    private LocalDateTime creationDate;

    private Long moderatorPersonId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public LocalDateTime getCreationDate() {
        return creationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.creationDate = creationDate;
    }

    public Long getModeratorPersonId() {
        return moderatorPersonId;
    }

    public void setModeratorPersonId(Long moderatorPersonId) {
        this.moderatorPersonId = moderatorPersonId;
    }
}
```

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
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, rather than the example name Shop, because the input has a namespace and the rule says to use it.",
    "Fields use lower camel case (id, creationDate, ...) while getters and setters follow the input property names (getId, getCreationDate, ...). Class names are kept.",
    "Person.Birthday (DateOnly) maps to java.time.LocalDate and the DateTime properties map to java.time.LocalDateTime; MyBatis 3.5.19 has built-in handlers for both.",
    "The source of ldbcBi3 (Dapper code) was not supplied; only the SQL file was. The parameters @country and @tagClass are assumed to be non-null strings bound as NVARCHAR through the driver default sendStringParametersAsUnicode = true.",
    "The query returns a projection, so the mapper uses resultType=\"map\" and the interface returns List<Map<String, Object>>. The map keys are the column labels ForumId, ForumTitle, ForumCreationDate, PersonId and MessageCount.",
    "The method parameters are declared in the caller's order (tagClass, then country) and are bound by @Param names, so the order of arguments does not affect the binding.",
    "The mapper namespace is LdbcSnb.LdbcBi3, the fully qualified name of the interface, and the statement id is ldbcBi3, the method name.",
    "The SQL text is kept as in the input, with {{schema}} as the schema of each table and @country and @tagClass replaced by #{country} and #{tagClass}. No brackets were added to the schema placeholder.",
    "The SQL contains no characters that need XML escaping, so it is not wrapped in CDATA.",
    "The mapper document uses the MyBatis 3.0 mapper DTD public identifier, which MyBatis resolves from its own jar.",
    "The entity classes are translated although the query does not use them. Nullable columns map to boxed types (Long) and non-nullable columns to primitives or non-null String defaults, as in the input."
  ]
}
```