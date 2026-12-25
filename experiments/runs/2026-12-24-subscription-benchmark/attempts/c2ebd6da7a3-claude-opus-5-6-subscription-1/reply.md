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

    public Person_likes_MessageId(long personId, long messageId) {
        this.PersonId = personId;
        this.MessageId = messageId;
    }

    public long getPersonId() {
        return PersonId;
    }

    public void setPersonId(long personId) {
        this.PersonId = personId;
    }

    public long getMessageId() {
        return MessageId;
    }

    public void setMessageId(long messageId) {
        this.MessageId = messageId;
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

    public Person_likes_Message() {
    }

    public long getPersonId() {
        return PersonId;
    }

    public void setPersonId(long personId) {
        this.PersonId = personId;
    }

    public long getMessageId() {
        return MessageId;
    }

    public void setMessageId(long messageId) {
        this.MessageId = messageId;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.CreationDate = creationDate;
    }
}
```

FILE: LdbcIc7.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIc7 {

    private static final String JPQL = """
            select f.Id as PersonId,
                   f.FirstName as PersonFirstName,
                   f.LastName as PersonLastName,
                   l.CreationDate as LikeCreationDate,
                   m.Id as MessageId,
                   coalesce(m.Content, m.ImageFile) as MessageContent,
                   cast(timestampdiff(minute, m.CreationDate, l.CreationDate)
                       - case when timestampadd(minute, timestampdiff(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                              then 1 else 0 end as Integer) as MinutesLatency,
                   case when k.Person1Id is null then 1 else 0 end as IsNew
            from Message m
            join Person_likes_Message l on l.MessageId = m.Id
            join Person f on f.Id = l.PersonId
            left join Person_knows_Person k on k.Person1Id = m.CreatorPersonId and k.Person2Id = f.Id
            where m.CreatorPersonId = :personId
              and not exists (
                  select later.MessageId
                  from Person_likes_Message later
                  join Message lm on lm.Id = later.MessageId
                  where later.PersonId = l.PersonId
                    and lm.CreatorPersonId = :personId
                    and (later.CreationDate > l.CreationDate
                         or (later.CreationDate = l.CreationDate and later.MessageId < l.MessageId)))
            order by l.CreationDate desc, f.Id asc
            limit 20
            """;

    public static Query ldbcIc7(EntityManager em, long personId) {
        return em.createQuery(JPQL)
                .setParameter("personId", personId);
    }
}
```

FILE: ldbcIc7.jpql | JpqlQuery
```sql
select f.Id as PersonId,
       f.FirstName as PersonFirstName,
       f.LastName as PersonLastName,
       l.CreationDate as LikeCreationDate,
       m.Id as MessageId,
       coalesce(m.Content, m.ImageFile) as MessageContent,
       cast(timestampdiff(minute, m.CreationDate, l.CreationDate)
           - case when timestampadd(minute, timestampdiff(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                  then 1 else 0 end as Integer) as MinutesLatency,
       case when k.Person1Id is null then 1 else 0 end as IsNew
from Message m
join Person_likes_Message l on l.MessageId = m.Id
join Person f on f.Id = l.PersonId
left join Person_knows_Person k on k.Person1Id = m.CreatorPersonId and k.Person2Id = f.Id
where m.CreatorPersonId = :personId
  and not exists (
      select later.MessageId
      from Person_likes_Message later
      join Message lm on lm.Id = later.MessageId
      where later.PersonId = l.PersonId
        and lm.CreatorPersonId = :personId
        and (later.CreationDate > l.CreationDate
             or (later.CreationDate = l.CreationDate and later.MessageId < l.MessageId)))
order by l.CreationDate desc, f.Id asc
limit 20
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Claude Code / Claude Agent SDK system prompt with environment details (working directory, platform, shell, OS version, current date, model name); not used for the translation",
    "A context reminder supplied by the interface containing the user's account e-mail address; ignored and not used for the translation"
  ],
  "assumptions": [
    "The code was neither compiled nor run; it is written from knowledge of Hibernate ORM 7 and SQL Server.",
    "The package is LdbcSnb, the namespace of the input, with its spelling kept.",
    "The persistent fields keep the PascalCase names of the C# properties (Id, CreationDate, ...), because rule 5 asks to keep the names and Hibernate field access accepts them; getters and setters are getId/setId and so on.",
    "The composite primary keys of Person_knows_Person and Person_likes_Message are mapped with @IdClass; the two added key classes Person_knows_PersonId and Person_likes_MessageId are not entities and are given the role JavaEntity because no other role fits.",
    "Foreign keys are mapped as plain scalar columns, as in the input, and the query joins the entities explicitly with ON conditions.",
    "DATETIME2(3) is mapped to LocalDateTime, DATE to LocalDate, nullable BIGINT to Long; NVARCHAR columns carry @Nationalized.",
    "The query text uses Hibernate's HQL extensions to JPQL: timestampdiff, timestampadd and LIMIT. TOP (20) is written as 'limit 20' in the query text, so that the .jpql file is complete without a setMaxResults call.",
    "timestampdiff(minute, ...) counts crossed minute boundaries on SQL Server like DATEDIFF, because Hibernate renders it as datediff_big; the difference is cast to Integer so that MinutesLatency has the int type of the source query.",
    "The parameter personId is declared as a primitive long, matching the BIGINT column; it accepts int, long and Long arguments.",
    "The query class is named LdbcIc7 after the input file, its method ldbcIc7 after the calling description, and the JPQL file ldbcIc7.jpql after the method."
  ]
}
```