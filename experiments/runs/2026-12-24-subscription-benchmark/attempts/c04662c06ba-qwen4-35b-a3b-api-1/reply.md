FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.time.LocalDateTime;

/**
 * Mapped to {{schema}}.Message.
 */
@Entity
@Table(name = "Message", schema = "{{schema}}")
public class Message {

    @Id
    @Column(name = "Id")
    private Long Id;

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
    private Integer Length;

    @Column(name = "CreatorPersonId", nullable = false)
    private Long CreatorPersonId;

    @Column(name = "LocationCountryId", nullable = false)
    private Long LocationCountryId;

    @Column(name = "ParentMessageId")
    private Long ParentMessageId;

    @Column(name = "RootPostId", nullable = false)
    private Long RootPostId;

    @Column(name = "ContainerForumId", nullable = false)
    private Long ContainerForumId;

    @Column(name = "RootPostLanguage", length = 40)
    private String RootPostLanguage;

    public Long getId() {
        return Id;
    }

    public void setId(Long Id) {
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

    public Integer getLength() {
        return Length;
    }

    public void setLength(Integer Length) {
        this.Length = Length;
    }

    public Long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(Long CreatorPersonId) {
        this.CreatorPersonId = CreatorPersonId;
    }

    public Long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(Long LocationCountryId) {
        this.LocationCountryId = LocationCountryId;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long ParentMessageId) {
        this.ParentMessageId = ParentMessageId;
    }

    public Long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(Long RootPostId) {
        this.RootPostId = RootPostId;
    }

    public Long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(Long ContainerForumId) {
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

/**
 * Mapped to {{schema}}.Message_hasTag_Tag, composite primary key (MessageId, TagId).
 */
@Entity
@Table(name = "Message_hasTag_Tag", schema = "{{schema}}")
@IdClass(Message_hasTag_TagId.class)
public class Message_hasTag_Tag {

    @Id
    @Column(name = "MessageId", nullable = false)
    private Long MessageId;

    @Id
    @Column(name = "TagId", nullable = false)
    private Long TagId;

    public Long getMessageId() {
        return MessageId;
    }

    public void setMessageId(Long MessageId) {
        this.MessageId = MessageId;
    }

    public Long getTagId() {
        return TagId;
    }

    public void setTagId(Long TagId) {
        this.TagId = TagId;
    }
}
```

FILE: Message_hasTag_TagId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

/**
 * Composite key of {{schema}}.Message_hasTag_Tag.
 */
public class Message_hasTag_TagId implements Serializable {

    private static final long serialVersionUID = 1L;

    private Long MessageId;

    private Long TagId;

    public Message_hasTag_TagId() {
    }

    public Message_hasTag_TagId(Long MessageId, Long TagId) {
        this.MessageId = MessageId;
        this.TagId = TagId;
    }

    public Long getMessageId() {
        return MessageId;
    }

    public void setMessageId(Long MessageId) {
        this.MessageId = MessageId;
    }

    public Long getTagId() {
        return TagId;
    }

    public void setTagId(Long TagId) {
        this.TagId = TagId;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof Message_hasTag_TagId)) {
            return false;
        }
        Message_hasTag_TagId o = (Message_hasTag_TagId) other;
        return Objects.equals(this.MessageId, o.MessageId) && Objects.equals(this.TagId, o.TagId);
    }

    @Override
    public int hashCode() {
        return Objects.hash(MessageId, TagId);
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

/**
 * Mapped to {{schema}}.Person.
 */
@Entity
@Table(name = "Person", schema = "{{schema}}")
public class Person {

    @Id
    @Column(name = "Id")
    private Long Id;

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
    private Long LocationCityId;

    public Long getId() {
        return Id;
    }

    public void setId(Long Id) {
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

    public Long getLocationCityId() {
        return LocationCityId;
    }

    public void setLocationCityId(Long LocationCityId) {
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

/**
 * Mapped to {{schema}}.Person_knows_Person, composite primary key (Person1Id, Person2Id).
 */
@Entity
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_PersonId.class)
public class Person_knows_Person {

    @Id
    @Column(name = "Person1Id", nullable = false)
    private Long Person1Id;

    @Id
    @Column(name = "Person2Id", nullable = false)
    private Long Person2Id;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    public Long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(Long Person1Id) {
        this.Person1Id = Person1Id;
    }

    public Long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(Long Person2Id) {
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

/**
 * Composite key of {{schema}}.Person_knows_Person.
 */
public class Person_knows_PersonId implements Serializable {

    private static final long serialVersionUID = 1L;

    private Long Person1Id;

    private Long Person2Id;

    public Person_knows_PersonId() {
    }

    public Person_knows_PersonId(Long Person1Id, Long Person2Id) {
        this.Person1Id = Person1Id;
        this.Person2Id = Person2Id;
    }

    public Long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(Long Person1Id) {
        this.Person1Id = Person1Id;
    }

    public Long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(Long Person2Id) {
        this.Person2Id = Person2Id;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof Person_knows_PersonId)) {
            return false;
        }
        Person_knows_PersonId o = (Person_knows_PersonId) other;
        return Objects.equals(this.Person1Id, o.Person1Id) && Objects.equals(this.Person2Id, o.Person2Id);
    }

    @Override
    public int hashCode() {
        return Objects.hash(Person1Id, Person2Id);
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

/**
 * Mapped to {{schema}}.Place.
 */
@Entity
@Table(name = "Place", schema = "{{schema}}")
public class Place {

    @Id
    @Column(name = "Id")
    private Long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name;

    @Column(name = "Url", nullable = false, length = 256)
    private String Url;

    @Column(name = "Type", nullable = false, length = 12)
    private String Type;

    @Column(name = "PartOfPlaceId")
    private Long PartOfPlaceId;

    public Long getId() {
        return Id;
    }

    public void setId(Long Id) {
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

/**
 * Mapped to {{schema}}.Tag.
 */
@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @Column(name = "Id")
    private Long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name;

    @Column(name = "Url", nullable = false, length = 256)
    private String Url;

    @Column(name = "TypeTagClassId", nullable = false)
    private Long TypeTagClassId;

    public Long getId() {
        return Id;
    }

    public void setId(Long Id) {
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

    public Long getTypeTagClassId() {
        return TypeTagClassId;
    }

    public void setTypeTagClassId(Long TypeTagClassId) {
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

/**
 * Mapped to {{schema}}.TagClass.
 */
@Entity
@Table(name = "TagClass", schema = "{{schema}}")
public class TagClass {

    @Id
    @Column(name = "Id")
    private Long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name;

    @Column(name = "Url", nullable = false, length = 256)
    private String Url;

    @Column(name = "SubclassOfTagClassId")
    private Long SubclassOfTagClassId;

    public Long getId() {
        return Id;
    }

    public void setId(Long Id) {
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

/**
 * LDBC BI-10: expert candidates for a tag class.
 *
 * The statement is written as native T-SQL (see LdbcBi10.sql): the source query keeps its
 * TOP (100), its aliases of the same table in one subquery, its correlated EXISTS, its
 * IN / NOT IN subqueries and its ORDER BY on a select-list alias, so the native form returns
 * exactly the rows of the source query, with the same column order and the same column types.
 * Each row of the result is an Object[] holding ExpertCandidatePersonId, TagName, MessageCount.
 */
public class LdbcBi10 {

    private static final String SQL = """
            SELECT TOP (100) e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
            FROM {{schema}}.Person AS e
            JOIN {{schema}}.Place AS ci ON ci.Id = e.LocationCityId
            JOIN {{schema}}.Place AS co ON co.Id = ci.PartOfPlaceId
            JOIN {{schema}}.Message AS m ON m.CreatorPersonId = e.Id
            JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
            JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
            WHERE co.Name = :country
              AND e.Id <> :personId
              AND (e.Id IN (SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                            JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                            JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                            WHERE k1.Person1Id = :personId)
                   OR e.Id IN (SELECT k4.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                               JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                               JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                               JOIN {{schema}}.Person_knows_Person AS k4 ON k4.Person1Id = k3.Person2Id
                               WHERE k1.Person1Id = :personId))
              AND e.Id NOT IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = :personId)
              AND e.Id NOT IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                               JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                               WHERE k1.Person1Id = :personId)
              AND EXISTS (
                  SELECT ct.TagId FROM {{schema}}.Message_hasTag_Tag AS ct
                  JOIN {{schema}}.Tag AS ctt ON ctt.Id = ct.TagId
                  JOIN {{schema}}.TagClass AS tc ON tc.Id = ctt.TypeTagClassId
                  WHERE ct.MessageId = m.Id AND tc.Name = :tagClass)
            GROUP BY e.Id, t.Name
            ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
            """;

    public static Query ldbcBi10(EntityManager em, int personId, String country, String tagClass) {
        Query query = em.createNativeQuery(SQL);
        query.setParameter("personId", personId);
        query.setParameter("country", country);
        query.setParameter("tagClass", tagClass);
        return query;
    }
}
```

FILE: LdbcBi10.sql | SqlQuery
```sql
SELECT TOP (100) e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
FROM {{schema}}.Person AS e
JOIN {{schema}}.Place AS ci ON ci.Id = e.LocationCityId
JOIN {{schema}}.Place AS co ON co.Id = ci.PartOfPlaceId
JOIN {{schema}}.Message AS m ON m.CreatorPersonId = e.Id
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
WHERE co.Name = :country
  AND e.Id <> :personId
  AND (e.Id IN (SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                WHERE k1.Person1Id = :personId)
       OR e.Id IN (SELECT k4.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                   JOIN {{schema}}.Person_knows_Person AS k4 ON k4.Person1Id = k3.Person2Id
                   WHERE k1.Person1Id = :personId))
  AND e.Id NOT IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = :personId)
  AND e.Id NOT IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   WHERE k1.Person1Id = :personId)
  AND EXISTS (
      SELECT ct.TagId FROM {{schema}}.Message_hasTag_Tag AS ct
      JOIN {{schema}}.Tag AS ctt ON ctt.Id = ct.TagId
      JOIN {{schema}}.TagClass AS tc ON tc.Id = ctt.TypeTagClassId
      WHERE ct.MessageId = m.Id AND tc.Name = :tagClass)
GROUP BY e.Id, t.Name
ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
```

REPORT:

```json
{
  "model": "Qwen3.8",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the instruction gives 'package Shop;' as the shape but adds 'the namespace of the input where it has one'; the input namespace is LdbcSnb, so every file uses 'package LdbcSnb;'. The package is the same for the entities and for the query class.",
    "The query is translated as native SQL (em.createNativeQuery) rather than JPQL, because the source query mixes TOP (100), several aliases of the same table inside one subquery, correlated IN / NOT IN / EXISTS subqueries and an ORDER BY on a select-list alias; the native form keeps the row set, the column order and the column types (INT for MessageCount, NVARCHAR for TagName, BIGINT for ExpertCandidatePersonId) identical to the source. Consequently no LdbcBi10.jpql file is given: the query text of the translation is LdbcBi10.sql, supplied as the 'one more file' of role SqlQuery.",
    "The @Dapper parameters @personId, @country, @tagClass became the bound native parameters :personId, :country, :tagClass; the method signature is ldbcBi10(EntityManager em, int personId, String country, String tagClass) and returns jakarta.persistence.Query (a projection, so not a TypedQuery).",
    "TOP (100) is kept in the SQL text instead of using query.setMaxResults(100), so the limiting is exactly the source one; setMaxResults is not called because the method must not change more than the parameters.",
    "The native query is created without a result class, so each row comes back as an Object[] whose elements are, in order, ExpertCandidatePersonId, TagName, MessageCount, as the caller expects.",
    "The two tables with composite keys (Message_hasTag_Tag, Person_knows_Person) need a key class for @IdClass; since one public class per file is required, Message_hasTag_TagId.java and Person_knows_PersonId.java are added as extra JavaEntity files. They are not new tables, only key classes.",
    "Every mapped field name, getter and setter keeps the PascalCase spelling of the C# input (Id, CreationDate, Person1Id, ...), as rule 5 asks; Java allows such identifiers and EclipseLink with field access uses them as attribute names.",
    "Type mapping chosen: BIGINT -> Long, INT -> Integer, NVARCHAR/VARCHAR -> String with the declared length, DATE -> java.time.LocalDate (C# DateOnly), DATETIME2(3) -> java.time.LocalDateTime (C# DateTime). Nullable columns use the wrapper/String types.",
    "{{schema}} is written verbatim both in @Table(schema = \"{{schema}}\") and in the SQL text; it is assumed to be replaced by a single schema name usable as schema.table.",
    "No associations (@ManyToOne, @OneToMany, ...) are mapped: the input classes carry no navigation properties, only foreign-key columns, and the query does all joins itself. Nothing is created, altered or dropped by the mapping.",
    "It is assumed the caller obtains the rows with getResultList() on the returned Query and reads the Object[] positions; the entity manager runs the read outside a transaction, which EclipseLink permits for RESOURCE_LOCAL read queries."
  ]
}
```