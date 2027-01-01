FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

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
    private String LocationIp;

    @Column(name = "BrowserUsed", nullable = false, length = 40)
    private String BrowserUsed;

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

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "Message_hasTag_Tag", schema = "{{schema}}")
@IdClass(Message_hasTag_Tag.Key.class)
public class Message_hasTag_Tag {

    @Id
    @Column(name = "MessageId", nullable = false)
    private long MessageId;

    @Id
    @Column(name = "TagId", nullable = false)
    private long TagId;

    public Message_hasTag_Tag() {
    }

    public long getMessageId() {
        return MessageId;
    }

    public void setMessageId(long MessageId) {
        this.MessageId = MessageId;
    }

    public long getTagId() {
        return TagId;
    }

    public void setTagId(long TagId) {
        this.TagId = TagId;
    }

    public static class Key implements Serializable {

        private long MessageId;

        private long TagId;

        public Key() {
        }

        public Key(long MessageId, long TagId) {
            this.MessageId = MessageId;
            this.TagId = TagId;
        }

        public long getMessageId() {
            return MessageId;
        }

        public void setMessageId(long MessageId) {
            this.MessageId = MessageId;
        }

        public long getTagId() {
            return TagId;
        }

        public void setTagId(long TagId) {
            this.TagId = TagId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof Key other)) {
                return false;
            }
            return MessageId == other.MessageId && TagId == other.TagId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(MessageId, TagId);
        }
    }
}
```

FILE: Person.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDate;
import java.time.LocalDateTime;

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

    public Person() {
    }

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

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_Person.Key.class)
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

    public static class Key implements Serializable {

        private long Person1Id;

        private long Person2Id;

        public Key() {
        }

        public Key(long Person1Id, long Person2Id) {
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
            if (!(o instanceof Key other)) {
                return false;
            }
            return Person1Id == other.Person1Id && Person2Id == other.Person2Id;
        }

        @Override
        public int hashCode() {
            return Objects.hash(Person1Id, Person2Id);
        }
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
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name;

    @Column(name = "Url", nullable = false, length = 256)
    private String Url;

    @Column(name = "Type", nullable = false, length = 12)
    private String Type;

    @Column(name = "PartOfPlaceId", nullable = true)
    private Long PartOfPlaceId;

    public Place() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String Url) {
        this.Url = Url;
    }

    public String getType() {
        return Type;
    }

    public void setType(String Type) {
        this.Type = Type;
    }

    public Long getPartOfPlaceId() {
        return PartOfPlaceId;
    }

    public void setPartOfPlaceId(Long PartOfPlaceId) {
        this.PartOfPlaceId = PartOfPlaceId;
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
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name;

    @Column(name = "Url", nullable = false, length = 256)
    private String Url;

    @Column(name = "TypeTagClassId", nullable = false)
    private long TypeTagClassId;

    public Tag() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String Url) {
        this.Url = Url;
    }

    public long getTypeTagClassId() {
        return TypeTagClassId;
    }

    public void setTypeTagClassId(long TypeTagClassId) {
        this.TypeTagClassId = TypeTagClassId;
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
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name;

    @Column(name = "Url", nullable = false, length = 256)
    private String Url;

    @Column(name = "SubclassOfTagClassId", nullable = true)
    private Long SubclassOfTagClassId;

    public TagClass() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long Id) {
        this.Id = Id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String Url) {
        this.Url = Url;
    }

    public Long getSubclassOfTagClassId() {
        return SubclassOfTagClassId;
    }

    public void setSubclassOfTagClassId(Long SubclassOfTagClassId) {
        this.SubclassOfTagClassId = SubclassOfTagClassId;
    }
}
```

FILE: LdbcBi10.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcBi10 {

    public static Query ldbcBi10(EntityManager em, long personId, String country, String tagClass) {
        String jpql = """
            SELECT e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
            FROM Person e
            JOIN Place ci ON ci.Id = e.LocationCityId
            JOIN Place co ON co.Id = ci.PartOfPlaceId
            JOIN Message m ON m.CreatorPersonId = e.Id
            JOIN Message_hasTag_Tag mt ON mt.MessageId = m.Id
            JOIN Tag t ON t.Id = mt.TagId
            WHERE co.Name = :country
              AND e.Id <> :personId
              AND (e.Id IN (SELECT ka3.Person2Id FROM Person_knows_Person ka1
                            JOIN Person_knows_Person ka2 ON ka2.Person1Id = ka1.Person2Id
                            JOIN Person_knows_Person ka3 ON ka3.Person1Id = ka2.Person2Id
                            WHERE ka1.Person1Id = :personId)
                   OR e.Id IN (SELECT kb4.Person2Id FROM Person_knows_Person kb1
                               JOIN Person_knows_Person kb2 ON kb2.Person1Id = kb1.Person2Id
                               JOIN Person_knows_Person kb3 ON kb3.Person1Id = kb2.Person2Id
                               JOIN Person_knows_Person kb4 ON kb4.Person1Id = kb3.Person2Id
                               WHERE kb1.Person1Id = :personId))
              AND e.Id NOT IN (SELECT kc1.Person2Id FROM Person_knows_Person kc1 WHERE kc1.Person1Id = :personId)
              AND e.Id NOT IN (SELECT kd2.Person2Id FROM Person_knows_Person kd1
                               JOIN Person_knows_Person kd2 ON kd2.Person1Id = kd1.Person2Id
                               WHERE kd1.Person1Id = :personId)
              AND EXISTS (SELECT ct.TagId FROM Message_hasTag_Tag ct
                          JOIN Tag ctt ON ctt.Id = ct.TagId
                          JOIN TagClass tc ON tc.Id = ctt.TypeTagClassId
                          WHERE ct.MessageId = m.Id AND tc.Name = :tagClass)
            GROUP BY e.Id, t.Name
            ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
            """;
        Query query = em.createQuery(jpql);
        query.setParameter("personId", personId);
        query.setParameter("country", country);
        query.setParameter("tagClass", tagClass);
        query.setMaxResults(100);
        return query;
    }
}
```

FILE: ldbcBi10.jpql | JpqlQuery
```text
SELECT e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
FROM Person e
JOIN Place ci ON ci.Id = e.LocationCityId
JOIN Place co ON co.Id = ci.PartOfPlaceId
JOIN Message m ON m.CreatorPersonId = e.Id
JOIN Message_hasTag_Tag mt ON mt.MessageId = m.Id
JOIN Tag t ON t.Id = mt.TagId
WHERE co.Name = :country
  AND e.Id <> :personId
  AND (e.Id IN (SELECT ka3.Person2Id FROM Person_knows_Person ka1
                JOIN Person_knows_Person ka2 ON ka2.Person1Id = ka1.Person2Id
                JOIN Person_knows_Person ka3 ON ka3.Person1Id = ka2.Person2Id
                WHERE ka1.Person1Id = :personId)
       OR e.Id IN (SELECT kb4.Person2Id FROM Person_knows_Person kb1
                   JOIN Person_knows_Person kb2 ON kb2.Person1Id = kb1.Person2Id
                   JOIN Person_knows_Person kb3 ON kb3.Person1Id = kb2.Person2Id
                   JOIN Person_knows_Person kb4 ON kb4.Person1Id = kb3.Person2Id
                   WHERE kb1.Person1Id = :personId))
  AND e.Id NOT IN (SELECT kc1.Person2Id FROM Person_knows_Person kc1 WHERE kc1.Person1Id = :personId)
  AND e.Id NOT IN (SELECT kd2.Person2Id FROM Person_knows_Person kd1
                   JOIN Person_knows_Person kd2 ON kd2.Person1Id = kd1.Person2Id
                   WHERE kd1.Person1Id = :personId)
  AND EXISTS (SELECT ct.TagId FROM Message_hasTag_Tag ct
              JOIN Tag ctt ON ctt.Id = ct.TagId
              JOIN TagClass tc ON tc.Id = ctt.TypeTagClassId
              WHERE ct.MessageId = m.Id AND tc.Name = :tagClass)
GROUP BY e.Id, t.Name
ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not stated to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is LdbcSnb, the namespace of the input, used for all entity and query classes.",
    "Property names are kept in Pascal case (Id, CreationDate, CreatorPersonId, ...) as the input has them, so JPQL uses the same spelling.",
    "Foreign-key columns are mapped as plain scalar attributes, not as relationships, because the input has no navigation properties; the query joins use JPQL entity joins with ON conditions (JPA 2.1 style).",
    "Nullable columns (ParentMessageId, PartOfPlaceId, SubclassOfTagClassId) are mapped as boxed Long; the others as primitive long or int.",
    "Composite keys of Message_hasTag_Tag and Person_knows_Person use @IdClass with a nested public static Key class that implements Serializable, equals and hashCode, with field names matching the entity id attributes.",
    "DateOnly is mapped to java.time.LocalDate (SQL DATE) and DateTime to java.time.LocalDateTime (DATETIME2(3)).",
    "Schema {{schema}} is written in every @Table annotation; entity names default to the class names.",
    "The input's personId is an integer; it is mapped to a Java long because the column Person.Id is BIGINT. An int argument widens to long at the call site.",
    "TOP (100) is replaced by setMaxResults(100) on the Query, which is not a run of the query; the ORDER BY key (MessageCount, TagName, PersonId) is unique per group because the groups are by PersonId and TagName, so the same 100 rows are returned.",
    "The ORDER BY uses the result variable MessageCount, as JPQL does not allow an aggregate in ORDER BY; EclipseLink accepts result variables in ORDER BY.",
    "COUNT(DISTINCT ...) returns Long under EclipseLink where Dapper-side code would see int; only the Java type of the value differs, not its value.",
    "Subquery aliases were renamed (ka*, kb*, kc*, kd*) so that every identification variable in the JPQL is unique across the query; the joins and predicates are unchanged.",
    "Tag rows are grouped by the name t.Name, not by Tag.Id, exactly as the source groups by t.Name.",
    "The query is not native SQL, so no SqlQuery file is written; the JPQL is kept in ldbcBi10.jpql, named after the method, and the same text is embedded in LdbcBi10.java.",
    "The query class is LdbcBi10 in LdbcBi10.java, and its method is ldbcBi10 returning Query, as the query returns a projection.",
    "Collation of the columns (Latin1_General_100_BIN2) is left to the database; no collation is set in the mapping, so comparisons keep the column collation.",
    "No relationship, cascade, fetch or converter is mapped, as none is needed by the query; no persistence.xml or configuration is written."
  ]
}
```