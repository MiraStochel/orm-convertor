FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Message")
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
    @Column(name = "Content", nullable = true, length = 2000)
    private String Content;

    @Column(name = "ImageFile", nullable = true, length = 256)
    private String ImageFile;

    @Column(name = "Length", nullable = false)
    private int Length;

    @Column(name = "CreatorPersonId", nullable = false)
    private long CreatorPersonId;

    @Column(name = "LocationCountryId", nullable = false)
    private long LocationCountryId;

    @Column(name = "ParentMessageId", nullable = true)
    private Long ParentMessageId;

    @Column(name = "RootPostId", nullable = false)
    private long RootPostId;

    @Column(name = "ContainerForumId", nullable = false)
    private long ContainerForumId;

    @Column(name = "RootPostLanguage", nullable = true, length = 40)
    private String RootPostLanguage;

    public Message() {
    }

    public long getId() {
        return this.Id;
    }

    public void setId(long value) {
        this.Id = value;
    }

    public LocalDateTime getCreationDate() {
        return this.CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public String getLocationIp() {
        return this.LocationIp;
    }

    public void setLocationIp(String value) {
        this.LocationIp = value;
    }

    public String getBrowserUsed() {
        return this.BrowserUsed;
    }

    public void setBrowserUsed(String value) {
        this.BrowserUsed = value;
    }

    public String getContent() {
        return this.Content;
    }

    public void setContent(String value) {
        this.Content = value;
    }

    public String getImageFile() {
        return this.ImageFile;
    }

    public void setImageFile(String value) {
        this.ImageFile = value;
    }

    public int getLength() {
        return this.Length;
    }

    public void setLength(int value) {
        this.Length = value;
    }

    public long getCreatorPersonId() {
        return this.CreatorPersonId;
    }

    public void setCreatorPersonId(long value) {
        this.CreatorPersonId = value;
    }

    public long getLocationCountryId() {
        return this.LocationCountryId;
    }

    public void setLocationCountryId(long value) {
        this.LocationCountryId = value;
    }

    public Long getParentMessageId() {
        return this.ParentMessageId;
    }

    public void setParentMessageId(Long value) {
        this.ParentMessageId = value;
    }

    public long getRootPostId() {
        return this.RootPostId;
    }

    public void setRootPostId(long value) {
        this.RootPostId = value;
    }

    public long getContainerForumId() {
        return this.ContainerForumId;
    }

    public void setContainerForumId(long value) {
        this.ContainerForumId = value;
    }

    public String getRootPostLanguage() {
        return this.RootPostLanguage;
    }

    public void setRootPostLanguage(String value) {
        this.RootPostLanguage = value;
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

@Entity(name = "Person")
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
        return this.Id;
    }

    public void setId(long value) {
        this.Id = value;
    }

    public String getFirstName() {
        return this.FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return this.LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getGender() {
        return this.Gender;
    }

    public void setGender(String value) {
        this.Gender = value;
    }

    public LocalDate getBirthday() {
        return this.Birthday;
    }

    public void setBirthday(LocalDate value) {
        this.Birthday = value;
    }

    public LocalDateTime getCreationDate() {
        return this.CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public String getLocationIp() {
        return this.LocationIp;
    }

    public void setLocationIp(String value) {
        this.LocationIp = value;
    }

    public String getBrowserUsed() {
        return this.BrowserUsed;
    }

    public void setBrowserUsed(String value) {
        this.BrowserUsed = value;
    }

    public long getLocationCityId() {
        return this.LocationCityId;
    }

    public void setLocationCityId(long value) {
        this.LocationCityId = value;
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
import java.util.Objects;

@Entity(name = "Person_knows_Person")
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_Person.Key.class)
public class Person_knows_Person {

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private long Person1Id;

        private long Person2Id;

        public Key() {
        }

        public Key(long person1Id, long person2Id) {
            this.Person1Id = person1Id;
            this.Person2Id = person2Id;
        }

        public long getPerson1Id() {
            return this.Person1Id;
        }

        public void setPerson1Id(long value) {
            this.Person1Id = value;
        }

        public long getPerson2Id() {
            return this.Person2Id;
        }

        public void setPerson2Id(long value) {
            this.Person2Id = value;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key)) {
                return false;
            }
            Key other = (Key) o;
            return this.Person1Id == other.Person1Id && this.Person2Id == other.Person2Id;
        }

        @Override
        public int hashCode() {
            return Objects.hash(this.Person1Id, this.Person2Id);
        }
    }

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
        return this.Person1Id;
    }

    public void setPerson1Id(long value) {
        this.Person1Id = value;
    }

    public long getPerson2Id() {
        return this.Person2Id;
    }

    public void setPerson2Id(long value) {
        this.Person2Id = value;
    }

    public LocalDateTime getCreationDate() {
        return this.CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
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
import java.util.Objects;

@Entity(name = "Person_likes_Message")
@Table(name = "Person_likes_Message", schema = "{{schema}}")
@IdClass(Person_likes_Message.Key.class)
public class Person_likes_Message {

    public static class Key implements Serializable {

        private static final long serialVersionUID = 1L;

        private long PersonId;

        private long MessageId;

        public Key() {
        }

        public Key(long personId, long messageId) {
            this.PersonId = personId;
            this.MessageId = messageId;
        }

        public long getPersonId() {
            return this.PersonId;
        }

        public void setPersonId(long value) {
            this.PersonId = value;
        }

        public long getMessageId() {
            return this.MessageId;
        }

        public void setMessageId(long value) {
            this.MessageId = value;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key)) {
                return false;
            }
            Key other = (Key) o;
            return this.PersonId == other.PersonId && this.MessageId == other.MessageId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(this.PersonId, this.MessageId);
        }
    }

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
        return this.PersonId;
    }

    public void setPersonId(long value) {
        this.PersonId = value;
    }

    public long getMessageId() {
        return this.MessageId;
    }

    public void setMessageId(long value) {
        this.MessageId = value;
    }

    public LocalDateTime getCreationDate() {
        return this.CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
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
                        - (case when timestampadd(minute, timestampdiff(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                                then 1 else 0 end) as Integer) as MinutesLatency,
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
            fetch first 20 rows only
            """;

    public static Query ldbcIc7(EntityManager em, long personId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("personId", personId);
        return query;
    }
}
```

FILE: LdbcIc7.jpql | JpqlQuery
```jpql
select f.Id as PersonId,
       f.FirstName as PersonFirstName,
       f.LastName as PersonLastName,
       l.CreationDate as LikeCreationDate,
       m.Id as MessageId,
       coalesce(m.Content, m.ImageFile) as MessageContent,
       cast(timestampdiff(minute, m.CreationDate, l.CreationDate)
            - (case when timestampadd(minute, timestampdiff(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                    then 1 else 0 end) as Integer) as MinutesLatency,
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
fetch first 20 rows only
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached interface note containing the user's e-mail address; ignored, not used and not reproduced.",
    "An interface-supplied environment description (working directory, platform, shell, OS version, current date, model name); used only to name the model in this report, otherwise ignored."
  ],
  "assumptions": [
    "Package: the input declares the namespace LdbcSnb, so every file uses 'package LdbcSnb;'; 'package Shop;' in the task text was read as the example for inputs without a namespace of their own.",
    "The query class is LdbcIc7 (files LdbcIc7.java and LdbcIc7.jpql) and its static method is ldbcIc7(EntityManager em, long personId). The parameter is declared as primitive long because Person.Id is BIGINT; an int, Integer, long or Long argument is accepted by method-invocation conversion.",
    "Property names are kept in the PascalCase spelling of the input as Java field names with field access, so the HQL attribute names equal the input names (m.Id, l.CreationDate, ...); getters and setters are getX/setX.",
    "The composite primary keys of Person_knows_Person and Person_likes_Message are mapped with @IdClass, using a public static nested class Key inside each entity file, to keep one top-level public class per file.",
    "The foreign keys are mapped as plain scalar columns, as in the input classes; no associations are introduced, and the query uses entity joins with ON conditions.",
    "DATETIME2(3) is mapped to java.time.LocalDateTime and DATE to java.time.LocalDate; LikeCreationDate therefore comes back as a LocalDateTime.",
    "NVARCHAR columns (Person.FirstName, Person.LastName, Message.Content) carry org.hibernate.annotations.Nationalized; VARCHAR columns are plain String.",
    "TOP (20) is written as 'fetch first 20 rows only' in the HQL text itself, which the SQL Server dialect is expected to render as TOP for a root query without an offset. The ordering (l.CreationDate desc, f.Id asc) is total because the NOT EXISTS filter leaves at most one like per liking person.",
    "DATEDIFF(minute, ...) and DATEADD(minute, ...) are written with the HQL functions timestampdiff(minute, ...) and timestampadd(minute, ...), which SQLServerDialect is expected to render as datediff(minute, ...) and dateadd(minute, ...), keeping the minute-boundary semantics and the floor correction of the source.",
    "MinutesLatency is cast to Integer because timestampdiff is typed Long in HQL while the source expression is a T-SQL int. IsNew is an Integer, PersonId and MessageId are Long, and the name and content fields are String.",
    "The select aliases (PersonId, PersonFirstName, ...) are kept for readability only; the rows are returned as Object[] in the listed order.",
    "The NOT EXISTS subquery selects later.MessageId as in the source.",
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 6/7 behaviour and has not been tested against Hibernate ORM 7.4.5.Final."
  ]
}
```