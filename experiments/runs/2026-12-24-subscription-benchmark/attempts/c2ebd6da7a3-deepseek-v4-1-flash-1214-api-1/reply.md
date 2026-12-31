FILE: Message.java | JavaEntity
```java
package LdbcSnb;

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
    private String LocationIp;

    @Column(name = "BrowserUsed", nullable = false, length = 40)
    private String BrowserUsed;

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

@Entity
@Table(name = "Person", schema = "{{schema}}")
public class Person {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "FirstName", nullable = false, length = 80)
    private String FirstName;

    @Column(name = "LastName", nullable = false, length = 80)
    private String LastName;

    @Column(name = "Gender", nullable = false, length = 10)
    private String Gender;

    @Column(name = "Birthday", nullable = false)
    private LocalDate Birthday;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", nullable = false, length = 40)
    private String LocationIp;

    @Column(name = "BrowserUsed", nullable = false, length = 40)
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
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_Person.PK.class)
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

    public static class PK implements Serializable {

        private static final long serialVersionUID = 1L;

        public long Person1Id;
        public long Person2Id;

        public PK() {
        }

        public PK(long Person1Id, long Person2Id) {
            this.Person1Id = Person1Id;
            this.Person2Id = Person2Id;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof PK)) {
                return false;
            }
            PK other = (PK) o;
            return Person1Id == other.Person1Id && Person2Id == other.Person2Id;
        }

        @Override
        public int hashCode() {
            return 31 * Long.hashCode(Person1Id) + Long.hashCode(Person2Id);
        }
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
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity
@Table(name = "Person_likes_Message", schema = "{{schema}}")
@IdClass(Person_likes_Message.PK.class)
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

    public static class PK implements Serializable {

        private static final long serialVersionUID = 1L;

        public long PersonId;
        public long MessageId;

        public PK() {
        }

        public PK(long PersonId, long MessageId) {
            this.PersonId = PersonId;
            this.MessageId = MessageId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof PK)) {
                return false;
            }
            PK other = (PK) o;
            return PersonId == other.PersonId && MessageId == other.MessageId;
        }

        @Override
        public int hashCode() {
            return 31 * Long.hashCode(PersonId) + Long.hashCode(MessageId);
        }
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
        String jpql = """
                select f.Id, f.FirstName, f.LastName, l.CreationDate, m.Id,
                       coalesce(m.Content, m.ImageFile),
                       cast(timestampdiff(minute, m.CreationDate, l.CreationDate) as Integer)
                           - case when timestampadd(minute, timestampdiff(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                                  then 1 else 0 end,
                       case when k.Person1Id is null then 1 else 0 end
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
                             or (later.CreationDate = l.CreationDate and later.MessageId < l.MessageId))
                  )
                order by l.CreationDate desc, f.Id asc
                """;
        Query query = em.createQuery(jpql);
        query.setParameter("personId", personId);
        query.setMaxResults(20);
        return query;
    }
}
```

FILE: ldbcIc7.jpql | JpqlQuery
```jpql
select f.Id, f.FirstName, f.LastName, l.CreationDate, m.Id,
       coalesce(m.Content, m.ImageFile),
       cast(timestampdiff(minute, m.CreationDate, l.CreationDate) as Integer)
           - case when timestampadd(minute, timestampdiff(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                  then 1 else 0 end,
       case when k.Person1Id is null then 1 else 0 end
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
             or (later.CreationDate = l.CreationDate and later.MessageId < l.MessageId))
  )
order by l.CreationDate desc, f.Id asc
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace LdbcSnb determines the Java package, so all generated classes use package LdbcSnb.",
    "SQL Server DATETIME2 values are mapped to java.time.LocalDateTime and DATE values to java.time.LocalDate.",
    "Hibernate's timestampdiff and timestampadd HQL functions are used because the SQL Server dialect translates them to T-SQL DATEDIFF and DATEADD with the same argument order and minute-boundary semantics.",
    "The final latency expression is cast to Integer so its projection type corresponds to T-SQL's int result.",
    "setMaxResults(20) implements TOP (20).",
    "The query class is LdbcIc7, the method is ldbcIc7, and the JPQL file is named after that method.",
    "personId is declared as long to match the BIGINT identifier columns; an int argument is accepted by Java widening conversion.",
    "Composite primary keys are represented with nested @IdClass classes while retaining the input property names and types."
  ]
}
```