FILE: Message.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Message", schema = "{{schema}}")
public class Message {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", nullable = false, length = 40)
    private String LocationIp = "";

    @Column(name = "BrowserUsed", nullable = false, length = 40)
    private String BrowserUsed = "";

    @Column(name = "Content", length = 2000)
    private String Content;

    @Column(name = "ImageFile", length = 256)
    private String ImageFile;

    @Column(name = "Length", nullable = false)
    private int Length;

    @Column(name = "CreatorPersonId", nullable = false)
    private long CreatorPersonId;

    @Column(name = "LocationCountryId", nullable = false)
    private long LocationCountryId;

    @Column(name = "ParentMessageId")
    private Long ParentMessageId;

    @Column(name = "RootPostId", nullable = false)
    private long RootPostId;

    @Column(name = "ContainerForumId", nullable = false)
    private long ContainerForumId;

    @Column(name = "RootPostLanguage", length = 40)
    private String RootPostLanguage;

    public long getId() {
        return Id;
    }

    public void setId(long id) {
        Id = id;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        CreationDate = creationDate;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String locationIp) {
        LocationIp = locationIp;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String browserUsed) {
        BrowserUsed = browserUsed;
    }

    public String getContent() {
        return Content;
    }

    public void setContent(String content) {
        Content = content;
    }

    public String getImageFile() {
        return ImageFile;
    }

    public void setImageFile(String imageFile) {
        ImageFile = imageFile;
    }

    public int getLength() {
        return Length;
    }

    public void setLength(int length) {
        Length = length;
    }

    public long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long creatorPersonId) {
        CreatorPersonId = creatorPersonId;
    }

    public long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(long locationCountryId) {
        LocationCountryId = locationCountryId;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long parentMessageId) {
        ParentMessageId = parentMessageId;
    }

    public long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(long rootPostId) {
        RootPostId = rootPostId;
    }

    public long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(long containerForumId) {
        ContainerForumId = containerForumId;
    }

    public String getRootPostLanguage() {
        return RootPostLanguage;
    }

    public void setRootPostLanguage(String rootPostLanguage) {
        RootPostLanguage = rootPostLanguage;
    }
}
```

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "Message_hasTag_Tag", schema = "{{schema}}")
@IdClass(Message_hasTag_TagId.class)
public class Message_hasTag_Tag {

    @Id
    @Column(name = "MessageId", nullable = false)
    private long MessageId;

    @Id
    @Column(name = "TagId", nullable = false)
    private long TagId;

    public long getMessageId() {
        return MessageId;
    }

    public void setMessageId(long messageId) {
        MessageId = messageId;
    }

    public long getTagId() {
        return TagId;
    }

    public void setTagId(long tagId) {
        TagId = tagId;
    }
}
```

FILE: Message_hasTag_TagId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class Message_hasTag_TagId implements Serializable {

    private static final long serialVersionUID = 1L;

    public long MessageId;
    public long TagId;

    public Message_hasTag_TagId() {
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof Message_hasTag_TagId that)) {
            return false;
        }
        return MessageId == that.MessageId && TagId == that.TagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(MessageId, TagId);
    }
}
```

FILE: Person.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDate;
import java.time.LocalDateTime;

@Entity
@Table(name = "Person", schema = "{{schema}}")
public class Person {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "FirstName", nullable = false, length = 80)
    private String FirstName = "";

    @Column(name = "LastName", nullable = false, length = 80)
    private String LastName = "";

    @Column(name = "Gender", nullable = false, length = 10)
    private String Gender = "";

    @Column(name = "Birthday", nullable = false)
    private LocalDate Birthday;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", nullable = false, length = 40)
    private String LocationIp = "";

    @Column(name = "BrowserUsed", nullable = false, length = 40)
    private String BrowserUsed = "";

    @Column(name = "LocationCityId", nullable = false)
    private long LocationCityId;

    public long getId() {
        return Id;
    }

    public void setId(long id) {
        Id = id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        FirstName = firstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        LastName = lastName;
    }

    public String getGender() {
        return Gender;
    }

    public void setGender(String gender) {
        Gender = gender;
    }

    public LocalDate getBirthday() {
        return Birthday;
    }

    public void setBirthday(LocalDate birthday) {
        Birthday = birthday;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        CreationDate = creationDate;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String locationIp) {
        LocationIp = locationIp;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String browserUsed) {
        BrowserUsed = browserUsed;
    }

    public long getLocationCityId() {
        return LocationCityId;
    }

    public void setLocationCityId(long locationCityId) {
        LocationCityId = locationCityId;
    }
}
```

FILE: Person_knows_Person.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_PersonId.class)
public class Person_knows_Person {

    @Id
    @Column(name = "Person1Id", nullable = false)
    private long Person1Id;

    @Id
    @Column(name = "Person2Id", nullable = false)
    private long Person2Id;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    public long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(long person1Id) {
        Person1Id = person1Id;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long person2Id) {
        Person2Id = person2Id;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        CreationDate = creationDate;
    }
}
```

FILE: Person_knows_PersonId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class Person_knows_PersonId implements Serializable {

    private static final long serialVersionUID = 1L;

    public long Person1Id;
    public long Person2Id;

    public Person_knows_PersonId() {
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof Person_knows_PersonId that)) {
            return false;
        }
        return Person1Id == that.Person1Id && Person2Id == that.Person2Id;
    }

    @Override
    public int hashCode() {
        return Objects.hash(Person1Id, Person2Id);
    }
}
```

FILE: Place.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Place", schema = "{{schema}}")
public class Place {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name = "";

    @Column(name = "Url", nullable = false, length = 256)
    private String Url = "";

    @Column(name = "Type", nullable = false, length = 12)
    private String Type = "";

    @Column(name = "PartOfPlaceId")
    private Long PartOfPlaceId;

    public long getId() {
        return Id;
    }

    public void setId(long id) {
        Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String url) {
        Url = url;
    }

    public String getType() {
        return Type;
    }

    public void setType(String type) {
        Type = type;
    }

    public Long getPartOfPlaceId() {
        return PartOfPlaceId;
    }

    public void setPartOfPlaceId(Long partOfPlaceId) {
        PartOfPlaceId = partOfPlaceId;
    }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name = "";

    @Column(name = "Url", nullable = false, length = 256)
    private String Url = "";

    @Column(name = "TypeTagClassId", nullable = false)
    private long TypeTagClassId;

    public long getId() {
        return Id;
    }

    public void setId(long id) {
        Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String url) {
        Url = url;
    }

    public long getTypeTagClassId() {
        return TypeTagClassId;
    }

    public void setTypeTagClassId(long typeTagClassId) {
        TypeTagClassId = typeTagClassId;
    }
}
```

FILE: TagClass.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "TagClass", schema = "{{schema}}")
public class TagClass {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name = "";

    @Column(name = "Url", nullable = false, length = 256)
    private String Url = "";

    @Column(name = "SubclassOfTagClassId")
    private Long SubclassOfTagClassId;

    public long getId() {
        return Id;
    }

    public void setId(long id) {
        Id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String url) {
        Url = url;
    }

    public Long getSubclassOfTagClassId() {
        return SubclassOfTagClassId;
    }

    public void setSubclassOfTagClassId(Long subclassOfTagClassId) {
        SubclassOfTagClassId = subclassOfTagClassId;
    }
}
```

FILE: ldbcBi10.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ldbcBi10 {

    public static Query ldbcBi10(EntityManager em, long personId, String country, String tagClass) {
        String sql = """
                SELECT TOP (100) e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
                FROM {{schema}}.Person AS e
                JOIN {{schema}}.Place AS ci ON ci.Id = e.LocationCityId
                JOIN {{schema}}.Place AS co ON co.Id = ci.PartOfPlaceId
                JOIN {{schema}}.Message AS m ON m.CreatorPersonId = e.Id
                JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
                JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
                WHERE co.Name = ?
                  AND e.Id <> ?
                  AND (e.Id IN (SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                                JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                                JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                                WHERE k1.Person1Id = ?)
                       OR e.Id IN (SELECT k4.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                                   JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                                   JOIN {{schema}}.Person_knows_Person AS k4 ON k4.Person1Id = k3.Person2Id
                                   WHERE k1.Person1Id = ?))
                  AND e.Id NOT IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = ?)
                  AND e.Id NOT IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                                   WHERE k1.Person1Id = ?)
                  AND EXISTS (
                      SELECT ct.TagId FROM {{schema}}.Message_hasTag_Tag AS ct
                      JOIN {{schema}}.Tag AS ctt ON ctt.Id = ct.TagId
                      JOIN {{schema}}.TagClass AS tc ON tc.Id = ctt.TypeTagClassId
                      WHERE ct.MessageId = m.Id AND tc.Name = ?)
                GROUP BY e.Id, t.Name
                ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
                """;

        Query query = em.createNativeQuery(sql);
        query.setParameter(1, country);
        query.setParameter(2, personId);
        query.setParameter(3, personId);
        query.setParameter(4, personId);
        query.setParameter(5, personId);
        query.setParameter(6, personId);
        query.setParameter(7, tagClass);
        return query;
    }
}
```

FILE: ldbcBi10.sql | SqlQuery
```sql
SELECT TOP (100) e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
FROM {{schema}}.Person AS e
JOIN {{schema}}.Place AS ci ON ci.Id = e.LocationCityId
JOIN {{schema}}.Place AS co ON co.Id = ci.PartOfPlaceId
JOIN {{schema}}.Message AS m ON m.CreatorPersonId = e.Id
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
WHERE co.Name = ?
  AND e.Id <> ?
  AND (e.Id IN (SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                WHERE k1.Person1Id = ?)
       OR e.Id IN (SELECT k4.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                   JOIN {{schema}}.Person_knows_Person AS k4 ON k4.Person1Id = k3.Person2Id
                   WHERE k1.Person1Id = ?))
  AND e.Id NOT IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = ?)
  AND e.Id NOT IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   WHERE k1.Person1Id = ?)
  AND EXISTS (
      SELECT ct.TagId FROM {{schema}}.Message_hasTag_Tag AS ct
      JOIN {{schema}}.Tag AS ctt ON ctt.Id = ct.TagId
      JOIN {{schema}}.TagClass AS tc ON tc.Id = ctt.TypeTagClassId
      WHERE ct.MessageId = m.Id AND tc.Name = ?)
GROUP BY e.Id, t.Name
ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The required Java package is Shop, as explicitly stated in the output rules, rather than the source namespace LdbcSnb.",
    "The integer parameter personId is declared as long because the compared source columns are BIGINT; a Java int argument widens to long.",
    "Composite primary keys use public serializable @IdClass support classes named Message_hasTag_TagId and Person_knows_PersonId, included with role JavaEntity.",
    "DATETIME2 and DATE columns are mapped to java.time.LocalDateTime and java.time.LocalDate respectively.",
    "The projection query is implemented as native T-SQL to preserve TOP (100) and the exact SQL Server query semantics; JDBC positional placeholders are bound in their SQL occurrence order.",
    "The schema placeholder {{schema}} is retained verbatim in table annotations and SQL text as required."
  ]
}
```