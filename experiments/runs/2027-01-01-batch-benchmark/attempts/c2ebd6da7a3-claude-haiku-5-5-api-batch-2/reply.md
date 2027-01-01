FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Message", schema = "{{schema}}")
public class Message {

    @Id
    @Column(name = "Id", nullable = false)
    private long id;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime creationDate;

    @Column(name = "LocationIp", nullable = false)
    private String locationIp = "";

    @Column(name = "BrowserUsed", nullable = false)
    private String browserUsed = "";

    @Nationalized
    @Column(name = "Content")
    private String content;

    @Column(name = "ImageFile")
    private String imageFile;

    @Column(name = "Length", nullable = false)
    private int length;

    @Column(name = "CreatorPersonId", nullable = false)
    private long creatorPersonId;

    @Column(name = "LocationCountryId", nullable = false)
    private long locationCountryId;

    @Column(name = "ParentMessageId")
    private Long parentMessageId;

    @Column(name = "RootPostId", nullable = false)
    private long rootPostId;

    @Column(name = "ContainerForumId", nullable = false)
    private long containerForumId;

    @Column(name = "RootPostLanguage")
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

FILE: Person.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDate;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Person", schema = "{{schema}}")
public class Person {

    @Id
    @Column(name = "Id", nullable = false)
    private long id;

    @Nationalized
    @Column(name = "FirstName", nullable = false)
    private String firstName = "";

    @Nationalized
    @Column(name = "LastName", nullable = false)
    private String lastName = "";

    @Column(name = "Gender", nullable = false)
    private String gender = "";

    @Column(name = "Birthday", nullable = false)
    private LocalDate birthday;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime creationDate;

    @Column(name = "LocationIp", nullable = false)
    private String locationIp = "";

    @Column(name = "BrowserUsed", nullable = false)
    private String browserUsed = "";

    @Column(name = "LocationCityId", nullable = false)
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(Person_knows_PersonId.class)
@Table(name = "Person_knows_Person", schema = "{{schema}}")
public class Person_knows_Person {

    @Id
    @Column(name = "Person1Id", nullable = false)
    private long person1Id;

    @Id
    @Column(name = "Person2Id", nullable = false)
    private long person2Id;

    @Column(name = "CreationDate", nullable = false)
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

FILE: Person_knows_PersonId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Person_knows_PersonId implements Serializable {

    private long person1Id;

    private long person2Id;

    public Person_knows_PersonId() {
    }

    public Person_knows_PersonId(long person1Id, long person2Id) {
        this.person1Id = person1Id;
        this.person2Id = person2Id;
    }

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

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (o == null || getClass() != o.getClass()) {
            return false;
        }
        Person_knows_PersonId other = (Person_knows_PersonId) o;
        return person1Id == other.person1Id && person2Id == other.person2Id;
    }

    @Override
    public int hashCode() {
        return Objects.hash(person1Id, person2Id);
    }
}
```

FILE: Person_likes_Message.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@IdClass(Person_likes_MessageId.class)
@Table(name = "Person_likes_Message", schema = "{{schema}}")
public class Person_likes_Message {

    @Id
    @Column(name = "PersonId", nullable = false)
    private long personId;

    @Id
    @Column(name = "MessageId", nullable = false)
    private long messageId;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime creationDate;

    public long getPersonId() {
        return personId;
    }

    public void setPersonId(long personId) {
        this.personId = personId;
    }

    public long getMessageId() {
        return messageId;
    }

    public void setMessageId(long messageId) {
        this.messageId = messageId;
    }

    public LocalDateTime getCreationDate() {
        return creationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.creationDate = creationDate;
    }
}
```

FILE: Person_likes_MessageId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Person_likes_MessageId implements Serializable {

    private long personId;

    private long messageId;

    public Person_likes_MessageId() {
    }

    public Person_likes_MessageId(long personId, long messageId) {
        this.personId = personId;
        this.messageId = messageId;
    }

    public long getPersonId() {
        return personId;
    }

    public void setPersonId(long personId) {
        this.personId = personId;
    }

    public long getMessageId() {
        return messageId;
    }

    public void setMessageId(long messageId) {
        this.messageId = messageId;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (o == null || getClass() != o.getClass()) {
            return false;
        }
        Person_likes_MessageId other = (Person_likes_MessageId) o;
        return personId == other.personId && messageId == other.messageId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(personId, messageId);
    }
}
```

FILE: LdbcIc7.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIc7 {

    private static final String SQL = """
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

    public static Query ldbcIc7(EntityManager em, long personId) {
        Query query = em.createNativeQuery(SQL);
        query.setParameter("personId", personId);
        return query;
    }
}
```

FILE: LdbcIc7.sql | SqlQuery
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
  "model": "Claude (Anthropic); the exact model version is not reported by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, rather than the example name Shop.",
    "ldbcIc7 is a projection, so it is written as a native T-SQL query (em.createNativeQuery) and returns Query, with Object[] rows. Hibernate Query Language has no dependable equivalent of DATEDIFF(minute, ...) with SQL Server's boundary-count semantics, so no JPQL file is written for it; the SqlQuery file LdbcIc7.sql holds the statement.",
    "The T-SQL parameter @personId is written as the Hibernate named parameter :personId in the Java text block and in LdbcIc7.sql. The SQL is otherwise unchanged, and {{schema}} stands in front of every table.",
    "personId is a Java long, since the Person and Message identifiers are BIGINT; an integer argument widens to it.",
    "Entities use the C# property names in camelCase (for example creationDate). Each column is named explicitly to match the SQL Server column, so the default naming strategies do not change the names.",
    "Columns of type NVARCHAR (Person.FirstName, Person.LastName, Message.Content) carry @Nationalized, because the SQL Server columns are nationalized.",
    "The composite keys of Person_knows_Person and Person_likes_Message use @IdClass with separate id classes, each in its own file. Those files are also role JavaEntity.",
    "The C# nullable reference types map to nullable columns. ParentMessageId is a Java Long so that it can be null, and the other nullable string columns are left as String fields.",
    "Entities have no @ManyToOne or @OneToMany relationships. The foreign keys are mapped only as plain columns, because the query joins on ids and the input has no navigation properties.",
    "The projected values come back through JDBC as Java types such as Integer for int, Long for bigint and java.sql.Timestamp for datetime2. The caller compares the rows under these types."
  ]
}
```