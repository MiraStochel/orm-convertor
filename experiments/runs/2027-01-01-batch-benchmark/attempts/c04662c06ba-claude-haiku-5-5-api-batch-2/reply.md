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
    @Column(name = "Id")
    private long Id;

    @Column(name = "CreationDate")
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp")
    private String LocationIp;

    @Column(name = "BrowserUsed")
    private String BrowserUsed;

    @Column(name = "Content")
    private String Content;

    @Column(name = "ImageFile")
    private String ImageFile;

    @Column(name = "Length")
    private int Length;

    @Column(name = "CreatorPersonId")
    private long CreatorPersonId;

    @Column(name = "LocationCountryId")
    private long LocationCountryId;

    @Column(name = "ParentMessageId")
    private Long ParentMessageId;

    @Column(name = "RootPostId")
    private long RootPostId;

    @Column(name = "ContainerForumId")
    private long ContainerForumId;

    @Column(name = "RootPostLanguage")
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

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "Message_hasTag_Tag", schema = "{{schema}}")
@IdClass(Message_hasTag_TagId.class)
public class Message_hasTag_Tag {

    @Id
    @Column(name = "MessageId")
    private long MessageId;

    @Id
    @Column(name = "TagId")
    private long TagId;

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
}
```

FILE: Message_hasTag_TagId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;

public class Message_hasTag_TagId implements Serializable {

    private static final long serialVersionUID = 1L;

    private long MessageId;

    private long TagId;

    public Message_hasTag_TagId() {
    }

    public Message_hasTag_TagId(long MessageId, long TagId) {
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
        if (!(o instanceof Message_hasTag_TagId other)) {
            return false;
        }
        return MessageId == other.MessageId && TagId == other.TagId;
    }

    @Override
    public int hashCode() {
        return 31 * Long.hashCode(MessageId) + Long.hashCode(TagId);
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
    @Column(name = "Id")
    private long Id;

    @Column(name = "FirstName")
    private String FirstName;

    @Column(name = "LastName")
    private String LastName;

    @Column(name = "Gender")
    private String Gender;

    @Column(name = "Birthday")
    private LocalDate Birthday;

    @Column(name = "CreationDate")
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp")
    private String LocationIp;

    @Column(name = "BrowserUsed")
    private String BrowserUsed;

    @Column(name = "LocationCityId")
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
    @Column(name = "Person1Id")
    private long Person1Id;

    @Id
    @Column(name = "Person2Id")
    private long Person2Id;

    @Column(name = "CreationDate")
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
        return 31 * Long.hashCode(Person1Id) + Long.hashCode(Person2Id);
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
    private long Id;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Url")
    private String Url;

    @Column(name = "Type")
    private String Type;

    @Column(name = "PartOfPlaceId")
    private Long PartOfPlaceId;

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
    @Column(name = "Id")
    private long Id;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Url")
    private String Url;

    @Column(name = "TypeTagClassId")
    private long TypeTagClassId;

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
    @Column(name = "Id")
    private long Id;

    @Column(name = "Name")
    private String Name;

    @Column(name = "Url")
    private String Url;

    @Column(name = "SubclassOfTagClassId")
    private Long SubclassOfTagClassId;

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
              AND (e.Id IN (SELECT k3.Person2Id FROM Person_knows_Person k1
                            JOIN Person_knows_Person k2 ON k2.Person1Id = k1.Person2Id
                            JOIN Person_knows_Person k3 ON k3.Person1Id = k2.Person2Id
                            WHERE k1.Person1Id = :personId)
                   OR e.Id IN (SELECT k4.Person2Id FROM Person_knows_Person k1
                               JOIN Person_knows_Person k2 ON k2.Person1Id = k1.Person2Id
                               JOIN Person_knows_Person k3 ON k3.Person1Id = k2.Person2Id
                               JOIN Person_knows_Person k4 ON k4.Person1Id = k3.Person2Id
                               WHERE k1.Person1Id = :personId))
              AND e.Id NOT IN (SELECT k1.Person2Id FROM Person_knows_Person k1 WHERE k1.Person1Id = :personId)
              AND e.Id NOT IN (SELECT k2.Person2Id FROM Person_knows_Person k1
                               JOIN Person_knows_Person k2 ON k2.Person1Id = k1.Person2Id
                               WHERE k1.Person1Id = :personId)
              AND EXISTS (SELECT ct.TagId FROM Message_hasTag_Tag ct
                          JOIN Tag ctt ON ctt.Id = ct.TagId
                          JOIN TagClass tc ON tc.Id = ctt.TypeTagClassId
                          WHERE ct.MessageId = m.Id AND tc.Name = :tagClass)
            GROUP BY e.Id, t.Name
            ORDER BY MessageCount DESC, TagName ASC, ExpertCandidatePersonId ASC
            """;

        return em.createQuery(jpql)
                .setParameter("personId", personId)
                .setParameter("country", country)
                .setParameter("tagClass", tagClass)
                .setMaxResults(100);
    }
}
```

FILE: ldbcBi10.jpql | JpqlQuery
```jpql
SELECT e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
FROM Person e
JOIN Place ci ON ci.Id = e.LocationCityId
JOIN Place co ON co.Id = ci.PartOfPlaceId
JOIN Message m ON m.CreatorPersonId = e.Id
JOIN Message_hasTag_Tag mt ON mt.MessageId = m.Id
JOIN Tag t ON t.Id = mt.TagId
WHERE co.Name = :country
  AND e.Id <> :personId
  AND (e.Id IN (SELECT k3.Person2Id FROM Person_knows_Person k1
                JOIN Person_knows_Person k2 ON k2.Person1Id = k1.Person2Id
                JOIN Person_knows_Person k3 ON k3.Person1Id = k2.Person2Id
                WHERE k1.Person1Id = :personId)
       OR e.Id IN (SELECT k4.Person2Id FROM Person_knows_Person k1
                   JOIN Person_knows_Person k2 ON k2.Person1Id = k1.Person2Id
                   JOIN Person_knows_Person k3 ON k3.Person1Id = k2.Person2Id
                   JOIN Person_knows_Person k4 ON k4.Person1Id = k3.Person2Id
                   WHERE k1.Person1Id = :personId))
  AND e.Id NOT IN (SELECT k1.Person2Id FROM Person_knows_Person k1 WHERE k1.Person1Id = :personId)
  AND e.Id NOT IN (SELECT k2.Person2Id FROM Person_knows_Person k1
                   JOIN Person_knows_Person k2 ON k2.Person1Id = k1.Person2Id
                   WHERE k1.Person1Id = :personId)
  AND EXISTS (SELECT ct.TagId FROM Message_hasTag_Tag ct
              JOIN Tag ctt ON ctt.Id = ct.TagId
              JOIN TagClass tc ON tc.Id = ctt.TypeTagClassId
              WHERE ct.MessageId = m.Id AND tc.Name = :tagClass)
GROUP BY e.Id, t.Name
ORDER BY MessageCount DESC, TagName ASC, ExpertCandidatePersonId ASC
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input files.",
    "The input query LdbcBi10.sql is translated to JPQL (role JpqlQuery) and called through em.createQuery, so no SqlQuery file is written; the T-SQL is not kept as native SQL.",
    "The TOP (100) of the source is implemented by setMaxResults(100) in the query method. The ORDER BY is applied before the limit, as TOP does, and the ordering keys are unique per group (e.Id, t.Name), so the 100 rows are deterministic.",
    "ORDER BY uses the result variables MessageCount, TagName and ExpertCandidatePersonId, which the JPA specification allows, instead of repeating aggregate expressions.",
    "The JOIN ... ON forms of the source are kept as JPA 2.1+ entity joins, which EclipseLink 5.0 supports. Each join condition is the same as in the source.",
    "The foreign key columns (LocationCityId, PartOfPlaceId, CreatorPersonId, etc.) are mapped as plain basic attributes, not as relationships, so the JPQL joins are exactly the source's joins and no implicit joins are added.",
    "Composite keys of Person_knows_Person and Message_hasTag_Tag use @IdClass, with the key classes in their own top-level files (Person_knows_PersonId, Message_hasTag_TagId), so each file holds one public class.",
    "The key classes and entity classes are named after the C# classes and keep the C# property names, including capitalised field names such as Id and Person1Id.",
    "Types: BIGINT NOT NULL maps to long, nullable BIGINT maps to Long, INT maps to int, NVARCHAR/VARCHAR map to String, DATETIME2(3) maps to LocalDateTime, DATE maps to LocalDate.",
    "The parameter personId is a Java long, since the database column is BIGINT and the source gives no more precise type for 'an integer'.",
    "The query method returns jakarta.persistence.Query, as the query is a projection that is read as Object[] rows.",
    "Each table has an explicit schema = \"{{schema}}\" in @Table; the JPQL and the JPA entity names match the class names.",
    "The JPQL text is embedded in the Java method as a text block, and the same text is given in ldbcBi10.jpql.",
    "Column-level nullability and length attributes are not added; the mapping relies on the existing table definitions.",
    "The NOT IN subqueries are free of NULLs, because Person_knows_Person.Person2Id is NOT NULL, so the NOT IN semantics are the same in SQL and JPQL.",
    "Collation Latin1_General_100_BIN2 is applied by the database to the same comparisons in both forms, so string comparisons and ordering are unchanged."
  ]
}
```