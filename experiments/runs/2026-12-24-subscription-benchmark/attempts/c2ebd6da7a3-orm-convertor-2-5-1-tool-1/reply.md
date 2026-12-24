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
    @Column(name = "Id")
    private Long Id;

    @Column(name = "CreationDate", secondPrecision = 3, nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", length = 40, nullable = false)
    private String LocationIp = "";

    @Column(name = "BrowserUsed", length = 40, nullable = false)
    private String BrowserUsed = "";

    @Column(name = "Content", length = 2000, nullable = true)
    @Nationalized
    private String Content;

    @Column(name = "ImageFile", length = 256, nullable = true)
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

    @Column(name = "RootPostLanguage", length = 40, nullable = true)
    private String RootPostLanguage;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
        this.Id = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String value) {
        this.LocationIp = value;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String value) {
        this.BrowserUsed = value;
    }

    public String getContent() {
        return Content;
    }

    public void setContent(String value) {
        this.Content = value;
    }

    public String getImageFile() {
        return ImageFile;
    }

    public void setImageFile(String value) {
        this.ImageFile = value;
    }

    public int getLength() {
        return Length;
    }

    public void setLength(int value) {
        this.Length = value;
    }

    public long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long value) {
        this.CreatorPersonId = value;
    }

    public long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(long value) {
        this.LocationCountryId = value;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long value) {
        this.ParentMessageId = value;
    }

    public long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(long value) {
        this.RootPostId = value;
    }

    public long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(long value) {
        this.ContainerForumId = value;
    }

    public String getRootPostLanguage() {
        return RootPostLanguage;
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

@Entity
@Table(name = "Person", schema = "{{schema}}")
public class Person {

    @Id
    @Column(name = "Id")
    private Long Id;

    @Column(name = "FirstName", length = 80, nullable = false)
    @Nationalized
    private String FirstName = "";

    @Column(name = "LastName", length = 80, nullable = false)
    @Nationalized
    private String LastName = "";

    @Column(name = "Gender", length = 10, nullable = false)
    private String Gender = "";

    @Column(name = "Birthday", nullable = false)
    private LocalDate Birthday;

    @Column(name = "CreationDate", secondPrecision = 3, nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", length = 40, nullable = false)
    private String LocationIp = "";

    @Column(name = "BrowserUsed", length = 40, nullable = false)
    private String BrowserUsed = "";

    @Column(name = "LocationCityId", nullable = false)
    private long LocationCityId;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
        this.Id = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getGender() {
        return Gender;
    }

    public void setGender(String value) {
        this.Gender = value;
    }

    public LocalDate getBirthday() {
        return Birthday;
    }

    public void setBirthday(LocalDate value) {
        this.Birthday = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String value) {
        this.LocationIp = value;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String value) {
        this.BrowserUsed = value;
    }

    public long getLocationCityId() {
        return LocationCityId;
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

@Entity
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_Person.Person_knows_PersonId.class)
public class Person_knows_Person {

    @Id
    @Column(name = "Person1Id")
    private Long Person1Id;

    @Id
    @Column(name = "Person2Id")
    private Long Person2Id;

    @Column(name = "CreationDate", secondPrecision = 3, nullable = false)
    private LocalDateTime CreationDate;

    public static class Person_knows_PersonId implements Serializable {
        private Long Person1Id;
        private Long Person2Id;

        public Person_knows_PersonId() {
        }

        public Person_knows_PersonId(Long Person1Id, Long Person2Id) {
            this.Person1Id = Person1Id;
            this.Person2Id = Person2Id;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Person_knows_PersonId other
                && Objects.equals(Person1Id, other.Person1Id)
                && Objects.equals(Person2Id, other.Person2Id);
        }

        @Override
        public int hashCode() {
            return Objects.hash(Person1Id, Person2Id);
        }
    }

    public Long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(Long value) {
        this.Person1Id = value;
    }

    public Long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(Long value) {
        this.Person2Id = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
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

@Entity
@Table(name = "Person_likes_Message", schema = "{{schema}}")
@IdClass(Person_likes_Message.Person_likes_MessageId.class)
public class Person_likes_Message {

    @Id
    @Column(name = "PersonId")
    private Long PersonId;

    @Id
    @Column(name = "MessageId")
    private Long MessageId;

    @Column(name = "CreationDate", secondPrecision = 3, nullable = false)
    private LocalDateTime CreationDate;

    public static class Person_likes_MessageId implements Serializable {
        private Long PersonId;
        private Long MessageId;

        public Person_likes_MessageId() {
        }

        public Person_likes_MessageId(Long PersonId, Long MessageId) {
            this.PersonId = PersonId;
            this.MessageId = MessageId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Person_likes_MessageId other
                && Objects.equals(PersonId, other.PersonId)
                && Objects.equals(MessageId, other.MessageId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PersonId, MessageId);
        }
    }

    public Long getPersonId() {
        return PersonId;
    }

    public void setPersonId(Long value) {
        this.PersonId = value;
    }

    public Long getMessageId() {
        return MessageId;
    }

    public void setMessageId(Long value) {
        this.MessageId = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }
}
```

FILE: LdbcIc7Query.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class LdbcIc7Query {
public static Query ldbcIc7(EntityManager em, long personId) {
    return em.createQuery("""
        select f.Id as PersonId, f.FirstName as PersonFirstName, f.LastName as PersonLastName, l.CreationDate as LikeCreationDate, m.Id as MessageId, coalesce(m.Content, m.ImageFile) as MessageContent, timestampdiff(minute, m.CreationDate, l.CreationDate) - case when timestampadd(minute, timestampdiff(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate then 1 else 0 end as MinutesLatency, case when k.Person1Id is null then 1 else 0 end as IsNew
        from Message m
            join Person_likes_Message l on l.MessageId = m.Id
            join Person f on f.Id = l.PersonId
            left join Person_knows_Person k on (k.Person1Id = m.CreatorPersonId and k.Person2Id = f.Id)
        where m.CreatorPersonId = :personId and not (exists (select later.MessageId from Person_likes_Message later join Message lm on lm.Id = later.MessageId where later.PersonId = l.PersonId and lm.CreatorPersonId = :personId and (later.CreationDate > l.CreationDate or (later.CreationDate = l.CreationDate and later.MessageId < l.MessageId))))
        order by l.CreationDate desc, f.Id asc
        """)
        .setParameter("personId", personId)
        .setMaxResults(20);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select f.Id as PersonId, f.FirstName as PersonFirstName, f.LastName as PersonLastName, l.CreationDate as LikeCreationDate, m.Id as MessageId, coalesce(m.Content, m.ImageFile) as MessageContent, timestampdiff(minute, m.CreationDate, l.CreationDate) - case when timestampadd(minute, timestampdiff(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate then 1 else 0 end as MinutesLatency, case when k.Person1Id is null then 1 else 0 end as IsNew
from Message m
    join Person_likes_Message l on l.MessageId = m.Id
    join Person f on f.Id = l.PersonId
    left join Person_knows_Person k on (k.Person1Id = m.CreatorPersonId and k.Person2Id = f.Id)
where m.CreatorPersonId = :personId and not (exists (select later.MessageId from Person_likes_Message later join Message lm on lm.Id = later.MessageId where later.PersonId = l.PersonId and lm.CreatorPersonId = :personId and (later.CreationDate > l.CreationDate or (later.CreationDate = l.CreationDate and later.MessageId < l.MessageId))))
order by l.CreationDate desc, f.Id asc
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Message): Table name 'Message' supplied by the database catalog.",
    "Supplied (Message): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Message.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Length 2000 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Length 256 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Database type Integer supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Length 40 supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Nullability (NULL) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message): Primary key (Id) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Person): Table name 'Person' supplied by the database catalog.",
    "Supplied (Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Length 80 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Length 80 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Length 10 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Database type Date supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Length 40 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Length 40 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person): Primary key (Id) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person_knows_Person): Table name 'Person_knows_Person' supplied by the database catalog.",
    "Supplied (Person_knows_Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_knows_Person.Person1Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person1Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person): Primary key (Person1Id, Person2Id) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_likes_Message): Table name 'Person_likes_Message' supplied by the database catalog.",
    "Supplied (Person_likes_Message): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_likes_Message.PersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.PersonId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.MessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.MessageId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Supplied (Person_likes_Message): Primary key (PersonId, MessageId) supplied by the database catalog from '{{schema}}.Person_likes_Message'.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_CreatorPerson towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_ParentMessage towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_RootPost towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person1 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person2 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_likes_Message): The catalog states the foreign key FK_Person_likes_Message_Message towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_likes_Message): The catalog states the foreign key FK_Person_likes_Message_Person towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (Person_knows_Person): The whole primary key of '{{schema}}.Person_knows_Person' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (Person_likes_Message): The whole primary key of '{{schema}}.Person_likes_Message' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Convention (Person_knows_Person, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'Person_knows_PersonId' by convention (decision 077).",
    "Convention (Person_likes_Message, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'Person_likes_MessageId' by convention (decision 077)."
  ]
}
```
