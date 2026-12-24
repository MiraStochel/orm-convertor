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
    @Column(name = "Id")
    private Long Id;

    @Column(name = "CreationDate", secondPrecision = 3, nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", length = 40, nullable = false)
    private String LocationIp = "";

    @Column(name = "BrowserUsed", length = 40, nullable = false)
    private String BrowserUsed = "";

    @Column(name = "Content", length = 2000, nullable = true, columnDefinition = "nvarchar(2000)")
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

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "Message_hasTag_Tag", schema = "{{schema}}")
@IdClass(Message_hasTag_Tag.Message_hasTag_TagId.class)
public class Message_hasTag_Tag {

    @Id
    @Column(name = "MessageId")
    private Long MessageId;

    @Id
    @Column(name = "TagId")
    private Long TagId;

    public static class Message_hasTag_TagId implements Serializable {
        private Long MessageId;
        private Long TagId;

        public Message_hasTag_TagId() {
        }

        public Message_hasTag_TagId(Long MessageId, Long TagId) {
            this.MessageId = MessageId;
            this.TagId = TagId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Message_hasTag_TagId other
                && Objects.equals(MessageId, other.MessageId)
                && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(MessageId, TagId);
        }
    }

    public Long getMessageId() {
        return MessageId;
    }

    public void setMessageId(Long value) {
        this.MessageId = value;
    }

    public Long getTagId() {
        return TagId;
    }

    public void setTagId(Long value) {
        this.TagId = value;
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
    @Column(name = "Id")
    private Long Id;

    @Column(name = "FirstName", length = 80, nullable = false, columnDefinition = "nvarchar(80)")
    private String FirstName = "";

    @Column(name = "LastName", length = 80, nullable = false, columnDefinition = "nvarchar(80)")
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

FILE: Place.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Place", schema = "{{schema}}")
public class Place {

    @Id
    @Column(name = "Id")
    private Long Id;

    @Column(name = "Name", length = 256, nullable = false, columnDefinition = "nvarchar(256)")
    private String Name = "";

    @Column(name = "Url", length = 256, nullable = false, columnDefinition = "nvarchar(256)")
    private String Url = "";

    @Column(name = "Type", length = 12, nullable = false)
    private String Type = "";

    @Column(name = "PartOfPlaceId", nullable = true)
    private Long PartOfPlaceId;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String value) {
        this.Url = value;
    }

    public String getType() {
        return Type;
    }

    public void setType(String value) {
        this.Type = value;
    }

    public Long getPartOfPlaceId() {
        return PartOfPlaceId;
    }

    public void setPartOfPlaceId(Long value) {
        this.PartOfPlaceId = value;
    }
}
```

FILE: Tag.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @Column(name = "Id")
    private Long Id;

    @Column(name = "Name", length = 256, nullable = false, columnDefinition = "nvarchar(256)")
    private String Name = "";

    @Column(name = "Url", length = 256, nullable = false, columnDefinition = "nvarchar(256)")
    private String Url = "";

    @Column(name = "TypeTagClassId", nullable = false)
    private long TypeTagClassId;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String value) {
        this.Url = value;
    }

    public long getTypeTagClassId() {
        return TypeTagClassId;
    }

    public void setTypeTagClassId(long value) {
        this.TypeTagClassId = value;
    }
}
```

FILE: TagClass.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "TagClass", schema = "{{schema}}")
public class TagClass {

    @Id
    @Column(name = "Id")
    private Long Id;

    @Column(name = "Name", length = 256, nullable = false, columnDefinition = "nvarchar(256)")
    private String Name = "";

    @Column(name = "Url", length = 256, nullable = false, columnDefinition = "nvarchar(256)")
    private String Url = "";

    @Column(name = "SubclassOfTagClassId", nullable = true)
    private Long SubclassOfTagClassId;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String value) {
        this.Url = value;
    }

    public Long getSubclassOfTagClassId() {
        return SubclassOfTagClassId;
    }

    public void setSubclassOfTagClassId(Long value) {
        this.SubclassOfTagClassId = value;
    }
}
```

FILE: LdbcBi10Query.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class LdbcBi10Query {
public static Query ldbcBi10(EntityManager em, String country, long personId, String tagClass) {
    return em.createQuery("""
        select e.Id as ExpertCandidatePersonId, t.Name as TagName, count(distinct m.Id) as MessageCount
        from Person e
            join Place ci on ci.Id = e.LocationCityId
            join Place co on co.Id = ci.PartOfPlaceId
            join Message m on m.CreatorPersonId = e.Id
            join Message_hasTag_Tag mt on mt.MessageId = m.Id
            join Tag t on t.Id = mt.TagId
        where co.Name = :country and e.Id <> :personId and (e.Id in (select k3.Person2Id from Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3 where k2.Person1Id = k1.Person2Id and k3.Person1Id = k2.Person2Id and k1.Person1Id = :personId) or e.Id in (select k4.Person2Id from Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3, Person_knows_Person k4 where k2.Person1Id = k1.Person2Id and k3.Person1Id = k2.Person2Id and k4.Person1Id = k3.Person2Id and k1.Person1Id = :personId)) and not (e.Id in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)) and not (e.Id in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2 where k2.Person1Id = k1.Person2Id and k1.Person1Id = :personId)) and exists (select ct.TagId from Message_hasTag_Tag ct, Tag ctt, TagClass tc where ctt.Id = ct.TagId and tc.Id = ctt.TypeTagClassId and ct.MessageId = m.Id and tc.Name = :tagClass)
        group by e.Id, t.Name
        order by MessageCount desc, t.Name asc, e.Id asc
        """)
        .setParameter("country", country)
        .setParameter("personId", personId)
        .setParameter("tagClass", tagClass)
        .setMaxResults(100);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select e.Id as ExpertCandidatePersonId, t.Name as TagName, count(distinct m.Id) as MessageCount
from Person e
    join Place ci on ci.Id = e.LocationCityId
    join Place co on co.Id = ci.PartOfPlaceId
    join Message m on m.CreatorPersonId = e.Id
    join Message_hasTag_Tag mt on mt.MessageId = m.Id
    join Tag t on t.Id = mt.TagId
where co.Name = :country and e.Id <> :personId and (e.Id in (select k3.Person2Id from Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3 where k2.Person1Id = k1.Person2Id and k3.Person1Id = k2.Person2Id and k1.Person1Id = :personId) or e.Id in (select k4.Person2Id from Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3, Person_knows_Person k4 where k2.Person1Id = k1.Person2Id and k3.Person1Id = k2.Person2Id and k4.Person1Id = k3.Person2Id and k1.Person1Id = :personId)) and not (e.Id in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)) and not (e.Id in (select k2.Person2Id from Person_knows_Person k1, Person_knows_Person k2 where k2.Person1Id = k1.Person2Id and k1.Person1Id = :personId)) and exists (select ct.TagId from Message_hasTag_Tag ct, Tag ctt, TagClass tc where ctt.Id = ct.TagId and tc.Id = ctt.TypeTagClassId and ct.MessageId = m.Id and tc.Name = :tagClass)
group by e.Id, t.Name
order by MessageCount desc, t.Name asc, e.Id asc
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
    "Supplied (Message_hasTag_Tag): Table name 'Message_hasTag_Tag' supplied by the database catalog.",
    "Supplied (Message_hasTag_Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Message_hasTag_Tag.MessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag.MessageId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag.TagId): Database type BigInt supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag.TagId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag): Primary key (MessageId, TagId) supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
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
    "Supplied (Place): Table name 'Place' supplied by the database catalog.",
    "Supplied (Place): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Place.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Name): Length 256 supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Url): Database type VarChar supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Url): Length 256 supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Url): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Type): Database type VarChar supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Type): Length 12 supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Type): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.PartOfPlaceId): Database type BigInt supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.PartOfPlaceId): Nullability (NULL) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place): Primary key (Id) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Tag): Table name 'Tag' supplied by the database catalog.",
    "Supplied (Tag): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Tag.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Length 256 supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Length 256 supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TypeTagClassId): Database type BigInt supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TypeTagClassId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag): Primary key (Id) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (TagClass): Table name 'TagClass' supplied by the database catalog.",
    "Supplied (TagClass): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (TagClass.Id): Database type BigInt supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Name): Database type VarChar supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Name): Length 256 supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Url): Database type VarChar supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Url): Length 256 supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Url): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.SubclassOfTagClassId): Database type BigInt supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.SubclassOfTagClassId): Nullability (NULL) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass): Primary key (Id) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_CreatorPerson towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_LocationCountry towards 'Place', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_ParentMessage towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message): The catalog states the foreign key FK_Message_RootPost towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message_hasTag_Tag): The catalog states the foreign key FK_Message_hasTag_Tag_Message towards 'Message', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Message_hasTag_Tag): The catalog states the foreign key FK_Message_hasTag_Tag_Tag towards 'Tag', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person): The catalog states the foreign key FK_Person_LocationCity towards 'Place', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person1 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person2 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Place): The catalog states the foreign key FK_Place_PartOfPlace towards 'Place', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Tag): The catalog states the foreign key FK_Tag_TypeTagClass towards 'TagClass', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (TagClass): The catalog states the foreign key FK_TagClass_SubclassOfTagClass towards 'TagClass', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (Message_hasTag_Tag): The whole primary key of '{{schema}}.Message_hasTag_Tag' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (Person_knows_Person): The whole primary key of '{{schema}}.Person_knows_Person' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Convention (Message_hasTag_Tag, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'Message_hasTag_TagId' by convention (decision 077).",
    "Convention (Person_knows_Person, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'Person_knows_PersonId' by convention (decision 077)."
  ]
}
```
