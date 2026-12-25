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

    public Message() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long id) {
        this.Id = id;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.CreationDate = creationDate;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String locationIp) {
        this.LocationIp = locationIp;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String browserUsed) {
        this.BrowserUsed = browserUsed;
    }

    public String getContent() {
        return Content;
    }

    public void setContent(String content) {
        this.Content = content;
    }

    public String getImageFile() {
        return ImageFile;
    }

    public void setImageFile(String imageFile) {
        this.ImageFile = imageFile;
    }

    public int getLength() {
        return Length;
    }

    public void setLength(int length) {
        this.Length = length;
    }

    public long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long creatorPersonId) {
        this.CreatorPersonId = creatorPersonId;
    }

    public long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(long locationCountryId) {
        this.LocationCountryId = locationCountryId;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long parentMessageId) {
        this.ParentMessageId = parentMessageId;
    }

    public long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(long rootPostId) {
        this.RootPostId = rootPostId;
    }

    public long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(long containerForumId) {
        this.ContainerForumId = containerForumId;
    }

    public String getRootPostLanguage() {
        return RootPostLanguage;
    }

    public void setRootPostLanguage(String rootPostLanguage) {
        this.RootPostLanguage = rootPostLanguage;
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

    public Person() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long id) {
        this.Id = id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        this.FirstName = firstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        this.LastName = lastName;
    }

    public String getGender() {
        return Gender;
    }

    public void setGender(String gender) {
        this.Gender = gender;
    }

    public LocalDate getBirthday() {
        return Birthday;
    }

    public void setBirthday(LocalDate birthday) {
        this.Birthday = birthday;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.CreationDate = creationDate;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String locationIp) {
        this.LocationIp = locationIp;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String browserUsed) {
        this.BrowserUsed = browserUsed;
    }

    public long getLocationCityId() {
        return LocationCityId;
    }

    public void setLocationCityId(long locationCityId) {
        this.LocationCityId = locationCityId;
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

    public Person_knows_Person() {
    }

    public long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(long person1Id) {
        this.Person1Id = person1Id;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long person2Id) {
        this.Person2Id = person2Id;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.CreationDate = creationDate;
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

    public Person_knows_PersonId(long person1Id, long person2Id) {
        this.Person1Id = person1Id;
        this.Person2Id = person2Id;
    }

    public long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(long person1Id) {
        this.Person1Id = person1Id;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long person2Id) {
        this.Person2Id = person2Id;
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

FILE: LdbcIc2.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class LdbcIc2 {

    private static final String JPQL = """
            select f.Id as PersonId, f.FirstName as PersonFirstName, f.LastName as PersonLastName,
                   m.Id as MessageId, coalesce(m.Content, m.ImageFile) as MessageContent,
                   m.CreationDate as MessageCreationDate
            from Person_knows_Person k
            join Person f on f.Id = k.Person2Id
            join Message m on m.CreatorPersonId = f.Id
            where k.Person1Id = :personId and m.CreationDate < :maxDate
            order by m.CreationDate desc, m.Id asc
            fetch first 20 rows only
            """;

    public static Query ldbcIc2(EntityManager em, long personId, LocalDateTime maxDate) {
        return em.createQuery(JPQL)
                .setParameter("personId", personId)
                .setParameter("maxDate", maxDate);
    }
}
```

FILE: LdbcIc2.jpql | JpqlQuery
```jpql
select f.Id as PersonId, f.FirstName as PersonFirstName, f.LastName as PersonLastName,
       m.Id as MessageId, coalesce(m.Content, m.ImageFile) as MessageContent,
       m.CreationDate as MessageCreationDate
from Person_knows_Person k
join Person f on f.Id = k.Person2Id
join Message m on m.CreatorPersonId = f.Id
where k.Person1Id = :personId and m.CreationDate < :maxDate
order by m.CreationDate desc, m.Id asc
fetch first 20 rows only
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt (Claude agent built on the Claude Agent SDK, with instructions about time estimates); it did not influence the translation.",
    "The interface supplied environment details (working directory, platform, shell, OS version, model name, current date); ignored for the translation, except that the model name is used in this report.",
    "The interface supplied the user's email address as automatic context; ignored."
  ],
  "assumptions": [
    "The code was neither compiled nor run; it is written from knowledge of Hibernate ORM 7 and Jakarta Persistence.",
    "The namespace LdbcSnb becomes the Java package LdbcSnb.",
    "The property names keep the PascalCase spelling of the input as Java field names, with field access, so the JPQL attribute names are the same as the C# property names; getters and setters follow the usual getX/setX form.",
    "Person_knows_Person has the composite primary key (Person1Id, Person2Id) of the DDL, mapped with @IdClass; the additional class Person_knows_PersonId is the key class, is not an entity, and is given the role JavaEntity because no other role fits.",
    "Foreign keys stay plain scalar attributes as in the input; no associations were added, and the query uses entity joins with explicit ON conditions.",
    "NOT NULL numeric columns are mapped to Java primitives and the nullable ParentMessageId to Long; DATETIME2(3) is mapped to LocalDateTime and DATE to LocalDate.",
    "NVARCHAR columns carry Hibernate's @Nationalized; VARCHAR columns are plain String attributes.",
    "The parameter personId is typed long, because it is compared with a BIGINT column, and maxDate is typed java.time.LocalDateTime.",
    "TOP (20) is written as 'fetch first 20 rows only' inside the query text, which is HQL syntax and not part of standard JPQL, so that the .jpql file is complete without a setMaxResults call.",
    "A .NET DateTime sent through Dapper normally arrives as the SQL type datetime, rounded to 1/300 second, while the Java driver sends a LocalDateTime as datetime2; the results could differ only for a maxDate with a fractional second that datetime cannot represent exactly and a message at that boundary."
  ]
}
```