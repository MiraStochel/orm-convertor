FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(schema = "{{schema}}", name = "Message")
public class Message {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", nullable = false)
    private String LocationIp = "";

    @Column(name = "BrowserUsed", nullable = false)
    private String BrowserUsed = "";

    @Column(name = "Content")
    private String Content;

    @Column(name = "ImageFile")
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
@Table(schema = "{{schema}}", name = "Message_hasTag_Tag")
@IdClass(Message_hasTag_TagId.class)
public class Message_hasTag_Tag {

    @Id
    @Column(name = "MessageId", nullable = false)
    private long MessageId;

    @Id
    @Column(name = "TagId", nullable = false)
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
import java.util.Objects;

public class Message_hasTag_TagId implements Serializable {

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
        return Objects.hash(MessageId, TagId);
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
@Table(schema = "{{schema}}", name = "Person")
public class Person {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "FirstName", nullable = false)
    private String FirstName = "";

    @Column(name = "LastName", nullable = false)
    private String LastName = "";

    @Column(name = "Gender", nullable = false)
    private String Gender = "";

    @Column(name = "Birthday", nullable = false)
    private LocalDate Birthday;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", nullable = false)
    private String LocationIp = "";

    @Column(name = "BrowserUsed", nullable = false)
    private String BrowserUsed = "";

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

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(schema = "{{schema}}", name = "Person_knows_Person")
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
        if (!(o instanceof Person_knows_PersonId other)) {
            return false;
        }
        return Person1Id == other.Person1Id && Person2Id == other.Person2Id;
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

@Entity
@Table(schema = "{{schema}}", name = "Place")
public class Place {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false)
    private String Name = "";

    @Column(name = "Url", nullable = false)
    private String Url = "";

    @Column(name = "Type", nullable = false)
    private String Type = "";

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
@Table(schema = "{{schema}}", name = "Tag")
public class Tag {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false)
    private String Name = "";

    @Column(name = "Url", nullable = false)
    private String Url = "";

    @Column(name = "TypeTagClassId", nullable = false)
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
@Table(schema = "{{schema}}", name = "TagClass")
public class TagClass {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false)
    private String Name = "";

    @Column(name = "Url", nullable = false)
    private String Url = "";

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

    public static final String SQL = """
        SELECT TOP (100) e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
        FROM {{schema}}.Person AS e
        JOIN {{schema}}.Place AS ci ON ci.Id = e.LocationCityId
        JOIN {{schema}}.Place AS co ON co.Id = ci.PartOfPlaceId
        JOIN {{schema}}.Message AS m ON m.CreatorPersonId = e.Id
        JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
        JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
        WHERE co.Name = ?
          AND e.Id <> ?
          AND (e.Id IN (SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                        JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                        JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                        WHERE k1.Person1Id = ?)
               OR e.Id IN (SELECT k4.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                           JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                           JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                           JOIN {{schema}}.Person_knows_Person AS k4 ON k4.Person1Id = k3.Person2Id
                           WHERE k1.Person1Id = ?))
          AND e.Id NOT IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = ?)
          AND e.Id NOT IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                           JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                           WHERE k1.Person1Id = ?)
          AND EXISTS (
              SELECT ct.TagId FROM {{schema}}.Message_hasTag_Tag AS ct
              JOIN {{schema}}.Tag AS ctt ON ctt.Id = ct.TagId
              JOIN {{schema}}.TagClass AS tc ON tc.Id = ctt.TypeTagClassId
              WHERE ct.MessageId = m.Id AND tc.Name = ?)
        GROUP BY e.Id, t.Name
        ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
        """;

    public static Query ldbcBi10(EntityManager em, long personId, String country, String tagClass) {
        Query query = em.createNativeQuery(SQL);
        query.setParameter(1, country);
        for (int i = 2; i <= 6; i++) {
            query.setParameter(i, personId);
        }
        query.setParameter(7, tagClass);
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
WHERE co.Name = ?
  AND e.Id <> ?
  AND (e.Id IN (SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                WHERE k1.Person1Id = ?)
       OR e.Id IN (SELECT k4.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   JOIN {{schema}}.Person_knows_Person AS k3 ON k3.Person1Id = k2.Person2Id
                   JOIN {{schema}}.Person_knows_Person AS k4 ON k4.Person1Id = k3.Person2Id
                   WHERE k1.Person1Id = ?))
  AND e.Id NOT IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = ?)
  AND e.Id NOT IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1
                   JOIN {{schema}}.Person_knows_Person AS k2 ON k2.Person1Id = k1.Person2Id
                   WHERE k1.Person1Id = ?)
  AND EXISTS (
      SELECT ct.TagId FROM {{schema}}.Message_hasTag_Tag AS ct
      JOIN {{schema}}.Tag AS ctt ON ctt.Id = ct.TagId
      JOIN {{schema}}.TagClass AS tc ON tc.Id = ctt.TypeTagClassId
      WHERE ct.MessageId = m.Id AND tc.Name = ?)
GROUP BY e.Id, t.Name
ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input has the namespace LdbcSnb, so all classes use package LdbcSnb instead of the example package Shop.",
    "Every table is mapped with @Table(schema = \"{{schema}}\", name = ...), and every column is mapped with an explicit @Column name equal to the SQL column name.",
    "Composite primary keys (Message_hasTag_Tag, Person_knows_Person) use @IdClass, with the id classes Message_hasTag_TagId and Person_knows_PersonId in their own files. Their fields match the id attributes by name and type.",
    "Foreign-key columns are mapped as plain basic attributes (for example CreatorPersonId, LocationCityId). No relationship associations are mapped, so the entity graph is not navigated.",
    "Property names are kept as in the C# input (Id, CreationDate, ...) as field names, with getters and setters named after them (getId, getCreationDate, ...), not Java-style lowerCamelCase fields.",
    "Nullable SQL columns map to nullable Java types (Long for BIGINT NULL, String without nullable=false). Non-null string properties are initialised to \"\" as in the C# input.",
    "DateOnly maps to java.time.LocalDate and DateTime maps to java.time.LocalDateTime; the DATETIME2(3) and DATE columns are read and written as-is.",
    "No JPA id generation is declared; the ids are supplied by the data.",
    "No length, precision or nullability constraints beyond the NOT NULL flags are declared, because the tables already exist and schema validation is off.",
    "The ldbcBi10 query is written as native SQL (em.createNativeQuery), not JPQL. JPQL has no TOP clause, and the ORDER BY on the aliases MessageCount and t.Name together with COUNT(DISTINCT) and the correlated EXISTS would have to be rewritten. The SQL is kept verbatim apart from the placeholders, so the same rows are returned.",
    "The native query uses positional '?' placeholders, because the parameters are bound by position in EclipseLink native queries. The order is: 1 = country; 2 to 6 = personId (five occurrences, in the order they appear in the text); 7 = tagClass. The method binds them in that order.",
    "The personId argument is typed as long, because Person.Id is BIGINT and the caller's 'integer' is taken to mean the 64-bit id.",
    "The method returns Query, not TypedQuery, because the query is native and returns a projection. Each row comes back as Object[] holding ExpertCandidatePersonId (Long), TagName (String) and MessageCount (Integer).",
    "TOP (100) is kept in the SQL text, so the row limit is applied by the database, and no setMaxResults call is needed.",
    "The SQL text is written twice (in the Java text block and in LdbcBi10.sql) with identical content. The SqlQuery file is the reference copy.",
    "No JpqlQuery file is produced, because no query is written in JPQL.",
    "The entity and query code uses only jakarta.persistence and java.* imports, which the EclipseLink class path provides."
  ]
}
```