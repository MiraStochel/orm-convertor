FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

import org.hibernate.annotations.Nationalized;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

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

    @Nationalized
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

FILE: Person.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDate;
import java.time.LocalDateTime;

import org.hibernate.annotations.Nationalized;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Person", schema = "{{schema}}")
public class Person {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Nationalized
    @Column(name = "FirstName", nullable = false, length = 80)
    private String FirstName = "";

    @Nationalized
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

FILE: Person_knows_Person.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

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

    public void setPerson1Id(long Person1Id) {
        this.Person1Id = Person1Id;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long Person2Id) {
        this.Person2Id = Person2Id;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }
}
```

FILE: Person_knows_PersonId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Person_knows_PersonId implements Serializable {

    private static final long serialVersionUID = 1L;

    private long Person1Id;

    private long Person2Id;

    public Person_knows_PersonId() {
    }

    public Person_knows_PersonId(long Person1Id, long Person2Id) {
        this.Person1Id = Person1Id;
        this.Person2Id = Person2Id;
    }

    public long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(long Person1Id) {
        this.Person1Id = Person1Id;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long Person2Id) {
        this.Person2Id = Person2Id;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof Person_knows_PersonId other)) {
            return false;
        }
        return Person1Id == other.Person1Id && Person2Id == other.Person2Id;
    }

    @Override
    public int hashCode() {
        return Objects.hash(Person1Id, Person2Id);
    }
}
```

FILE: Person_likes_Message.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "Person_likes_Message", schema = "{{schema}}")
@IdClass(Person_likes_MessageId.class)
public class Person_likes_Message {

    @Id
    @Column(name = "PersonId", nullable = false)
    private long PersonId;

    @Id
    @Column(name = "MessageId", nullable = false)
    private long MessageId;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    public long getPersonId() {
        return PersonId;
    }

    public void setPersonId(long PersonId) {
        this.PersonId = PersonId;
    }

    public long getMessageId() {
        return MessageId;
    }

    public void setMessageId(long MessageId) {
        this.MessageId = MessageId;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }
}
```

FILE: Person_likes_MessageId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Person_likes_MessageId implements Serializable {

    private static final long serialVersionUID = 1L;

    private long PersonId;

    private long MessageId;

    public Person_likes_MessageId() {
    }

    public Person_likes_MessageId(long PersonId, long MessageId) {
        this.PersonId = PersonId;
        this.MessageId = MessageId;
    }

    public long getPersonId() {
        return PersonId;
    }

    public void setPersonId(long PersonId) {
        this.PersonId = PersonId;
    }

    public long getMessageId() {
        return MessageId;
    }

    public void setMessageId(long MessageId) {
        this.MessageId = MessageId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof Person_likes_MessageId other)) {
            return false;
        }
        return PersonId == other.PersonId && MessageId == other.MessageId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PersonId, MessageId);
    }
}
```

FILE: LdbcIc7.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIc7 {

    public static Query ldbcIc7(EntityManager em, long personId) {
        String sql = """
            SELECT TOP (20) f.Id AS PersonId, f.FirstName AS PersonFirstName, f.LastName AS PersonLastName,
                   l.CreationDate AS LikeCreationDate, m.Id AS MessageId,
                   COALESCE(m.Content, m.ImageFile) AS MessageContent,
                   DATEDIFF(minute, m.CreationDate, l.CreationDate)
                       - CASE WHEN DATEADD(minute, DATEDIFF(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                              THEN 1 ELSE 0 END AS MinutesLatency,
                   CASE WHEN k.Person1Id IS NULL THEN 1 ELSE 0 END AS IsNew
            FROM {{schema}}.Message AS m
            JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id
            JOIN {{schema}}.Person AS f ON f.Id = l.PersonId
            LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id
            WHERE m.CreatorPersonId = :personId
              AND NOT EXISTS (
                  SELECT later.MessageId
                  FROM {{schema}}.Person_likes_Message AS later
                  JOIN {{schema}}.Message AS lm ON lm.Id = later.MessageId
                  WHERE later.PersonId = l.PersonId
                    AND lm.CreatorPersonId = :personId
                    AND (later.CreationDate > l.CreationDate
                         OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))
            ORDER BY l.CreationDate DESC, f.Id ASC
            """;
        return em.createNativeQuery(sql).setParameter("personId", personId);
    }
}
```

FILE: ldbcIc7.sql | SqlQuery
```sql
SELECT TOP (20) f.Id AS PersonId, f.FirstName AS PersonFirstName, f.LastName AS PersonLastName,
       l.CreationDate AS LikeCreationDate, m.Id AS MessageId,
       COALESCE(m.Content, m.ImageFile) AS MessageContent,
       DATEDIFF(minute, m.CreationDate, l.CreationDate)
           - CASE WHEN DATEADD(minute, DATEDIFF(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                  THEN 1 ELSE 0 END AS MinutesLatency,
       CASE WHEN k.Person1Id IS NULL THEN 1 ELSE 0 END AS IsNew
FROM {{schema}}.Message AS m
JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id
JOIN {{schema}}.Person AS f ON f.Id = l.PersonId
LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id
WHERE m.CreatorPersonId = :personId
  AND NOT EXISTS (
      SELECT later.MessageId
      FROM {{schema}}.Person_likes_Message AS later
      JOIN {{schema}}.Message AS lm ON lm.Id = later.MessageId
      WHERE later.PersonId = l.PersonId
        AND lm.CreatorPersonId = :personId
        AND (later.CreationDate > l.CreationDate
             OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))
ORDER BY l.CreationDate DESC, f.Id ASC
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, not Shop, because the input has a namespace.",
    "ldbcIc7 is written as native SQL (em.createNativeQuery) and not as JPQL. Its DATEDIFF/DATEADD minute arithmetic and TOP (20) have no exact JPQL equivalent, so the SQL text is kept as the source wrote it. Therefore no JpqlQuery file is given for it; the SQL is in ldbcIc7.sql and embedded identically as a text block in LdbcIc7.java.",
    "The SQL named parameters @personId are written as :personId, because Hibernate native queries take colon-style named parameters; the parameter is bound once by name and used in both places.",
    "TOP (20) is kept in the SQL text; no setMaxResults is called, so Hibernate does not add its own row limit to the native query.",
    "The method parameter personId is a long, matching the BIGINT column Person.Id; the caller may pass an int, which widens.",
    "The method ldbcIc7 returns Query, with the parameter set and nothing run; the caller reads each row as an Object[] in the column order of the select list.",
    "The method and the SQL file are named ldbcIc7 (the method name), and the class is LdbcIc7 (the file name), following the rule that the class is named after its file.",
    "Entity properties keep the input's PascalCase names as field names, with getters and setters named after them; field access is used because the @Id annotations are on the fields.",
    "The foreign-key columns (CreatorPersonId, ParentMessageId, RootPostId, ContainerForumId, LocationCountryId, LocationCityId, Person1Id, Person2Id, PersonId, MessageId) are mapped as plain scalar columns, not as @ManyToOne associations, so each entity's property types match the input exactly.",
    "Person_knows_Person and Person_likes_Message have composite primary keys and are mapped with @IdClass; their key classes are Person_knows_PersonId and Person_likes_MessageId, each in its own file with role JavaEntity.",
    "The key classes are not annotated, since they are not entities, embeddables or converters; they implement Serializable and provide equals and hashCode.",
    "NVARCHAR columns (Message.Content, Person.FirstName, Person.LastName) are mapped with @Nationalized; the other string columns are VARCHAR and are not marked.",
    "DATETIME2(3) columns are mapped to java.time.LocalDateTime and DATE to java.time.LocalDate; the input's DateTime and DateOnly are mapped to these.",
    "Nullable columns (Message.Content, ImageFile, ParentMessageId, RootPostLanguage) are mapped without nullable = false and use the wrapper type Long for ParentMessageId, since the input's long? is nullable.",
    "Table annotations use schema = \"{{schema}}\" and the SQL text uses {{schema}}.Table as written in the input, so the placeholder is replaced before compilation.",
    "The input's initializers (\"\") for non-nullable strings are kept as field initializers.",
    "The dialect, the driver and all settings are the caller's; no configuration or persistence.xml is written, and no table is created or altered."
  ]
}
```