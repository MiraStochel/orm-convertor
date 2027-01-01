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
    private long Id;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", length = 40, nullable = false)
    private String LocationIp;

    @Column(name = "BrowserUsed", length = 40, nullable = false)
    private String BrowserUsed;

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
    private long Id;

    @Nationalized
    @Column(name = "FirstName", length = 80, nullable = false)
    private String FirstName;

    @Nationalized
    @Column(name = "LastName", length = 80, nullable = false)
    private String LastName;

    @Column(name = "Gender", length = 10, nullable = false)
    private String Gender;

    @Column(name = "Birthday", nullable = false)
    private LocalDate Birthday;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", length = 40, nullable = false)
    private String LocationIp;

    @Column(name = "BrowserUsed", length = 40, nullable = false)
    private String BrowserUsed;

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
        if (!(o instanceof Person_knows_PersonId)) {
            return false;
        }
        Person_knows_PersonId other = (Person_knows_PersonId) o;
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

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
        if (!(o instanceof Person_likes_MessageId)) {
            return false;
        }
        Person_likes_MessageId other = (Person_likes_MessageId) o;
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
                FROM [{{schema}}].[Message] AS m
                JOIN [{{schema}}].[Person_likes_Message] AS l ON l.MessageId = m.Id
                JOIN [{{schema}}].[Person] AS f ON f.Id = l.PersonId
                LEFT JOIN [{{schema}}].[Person_knows_Person] AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id
                WHERE m.CreatorPersonId = :personId
                  AND NOT EXISTS (
                      SELECT later.MessageId
                      FROM [{{schema}}].[Person_likes_Message] AS later
                      JOIN [{{schema}}].[Message] AS lm ON lm.Id = later.MessageId
                      WHERE later.PersonId = l.PersonId
                        AND lm.CreatorPersonId = :personId
                        AND (later.CreationDate > l.CreationDate
                             OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))
                ORDER BY l.CreationDate DESC, f.Id ASC
                """;
        Query query = em.createNativeQuery(sql);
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
FROM [{{schema}}].[Message] AS m
JOIN [{{schema}}].[Person_likes_Message] AS l ON l.MessageId = m.Id
JOIN [{{schema}}].[Person] AS f ON f.Id = l.PersonId
LEFT JOIN [{{schema}}].[Person_knows_Person] AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id
WHERE m.CreatorPersonId = :personId
  AND NOT EXISTS (
      SELECT later.MessageId
      FROM [{{schema}}].[Person_likes_Message] AS later
      JOIN [{{schema}}].[Message] AS lm ON lm.Id = later.MessageId
      WHERE later.PersonId = l.PersonId
        AND lm.CreatorPersonId = :personId
        AND (later.CreationDate > l.CreationDate
             OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))
ORDER BY l.CreationDate DESC, f.Id ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, not the Shop example in the instructions.",
    "{{schema}} is written in every @Table schema attribute and in every bracketed SQL table name; it is not otherwise quoted.",
    "ldbcIc7 is translated as a native SQL query (em.createNativeQuery) instead of JPQL, because the source relies on T-SQL DATEDIFF/DATEADD minute semantics and TOP (20); the native form keeps these exactly. Therefore no JpqlQuery file is produced, and the SQL is in LdbcIc7.sql and inside the Java text block.",
    "The personId parameter is typed as long, since CreatorPersonId is BIGINT; the source gives no explicit type.",
    "The method returns the unexecuted Query with the parameter set; TOP (20) stays in the SQL, so no setMaxResults is called.",
    "Field names keep the input spelling (Id, CreationDate, ...), and the getters and setters are getId/setId and so on.",
    "Entity Person_knows_Person and Person_likes_Message use @IdClass with separate public key classes Person_knows_PersonId and Person_likes_MessageId, which are listed as JavaEntity files.",
    "Foreign-key columns (CreatorPersonId, ParentMessageId, RootPostId, Person1Id, and so on) are mapped as plain scalar columns, not as associations, because the query uses explicit joins and no relationship navigation.",
    "Date-time columns are mapped to java.time.LocalDateTime and the DATE column to java.time.LocalDate; the default Hibernate mapping is used and no column definition is given.",
    "NVARCHAR columns (Content, FirstName, LastName) carry org.hibernate.annotations.Nationalized, which is assumed to exist in Hibernate ORM 7.4.5.Final.",
    "The nullable and length attributes on @Column document the schema only; nothing validates them at run time.",
    "The native SQL text appears twice: inside the Java text block of LdbcIc7.java and as the SqlQuery file LdbcIc7.sql, with :personId as the Hibernate named parameter in both."
  ]
}
```