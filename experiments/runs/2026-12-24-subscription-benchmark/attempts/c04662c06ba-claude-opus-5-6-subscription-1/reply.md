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
    private String LocationIp = "";

    @Column(name = "BrowserUsed", nullable = false, length = 40)
    private String BrowserUsed = "";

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

    public void setId(long value) {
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

@Entity
@Table(name = "Message_hasTag_Tag", schema = "{{schema}}")
@IdClass(Message_hasTag_TagId.class)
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

    public void setMessageId(long value) {
        this.MessageId = value;
    }

    public long getTagId() {
        return TagId;
    }

    public void setTagId(long value) {
        this.TagId = value;
    }
}
```

FILE: Message_hasTag_TagId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Message_hasTag_TagId implements Serializable {

    private static final long serialVersionUID = 1L;

    private long MessageId;

    private long TagId;

    public Message_hasTag_TagId() {
    }

    public Message_hasTag_TagId(long messageId, long tagId) {
        this.MessageId = messageId;
        this.TagId = tagId;
    }

    public long getMessageId() {
        return MessageId;
    }

    public void setMessageId(long value) {
        this.MessageId = value;
    }

    public long getTagId() {
        return TagId;
    }

    public void setTagId(long value) {
        this.TagId = value;
    }

    @Override
    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof Message_hasTag_TagId)) {
            return false;
        }
        Message_hasTag_TagId other = (Message_hasTag_TagId) obj;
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
    private String FirstName = "";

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

    public void setId(long value) {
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

    public void setPerson1Id(long value) {
        this.Person1Id = value;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long value) {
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

    public void setPerson1Id(long value) {
        this.Person1Id = value;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long value) {
        this.Person2Id = value;
    }

    @Override
    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof Person_knows_PersonId)) {
            return false;
        }
        Person_knows_PersonId other = (Person_knows_PersonId) obj;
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
@Table(name = "Place", schema = "{{schema}}")
public class Place {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name = "";

    @Column(name = "Url", nullable = false, length = 256)
    private String Url = "";

    @Column(name = "Type", nullable = false, length = 12)
    private String Type = "";

    @Column(name = "PartOfPlaceId")
    private Long PartOfPlaceId;

    public Place() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long value) {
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
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name = "";

    @Column(name = "Url", nullable = false, length = 256)
    private String Url = "";

    @Column(name = "TypeTagClassId", nullable = false)
    private long TypeTagClassId;

    public Tag() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long value) {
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
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "Name", nullable = false, length = 256)
    private String Name = "";

    @Column(name = "Url", nullable = false, length = 256)
    private String Url = "";

    @Column(name = "SubclassOfTagClassId")
    private Long SubclassOfTagClassId;

    public TagClass() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long value) {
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

FILE: LdbcBi10.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcBi10 {

    private static final String JPQL = """
            SELECT e.Id, t.Name, COUNT(DISTINCT m.Id)
            FROM Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
            WHERE ci.Id = e.LocationCityId
              AND co.Id = ci.PartOfPlaceId
              AND m.CreatorPersonId = e.Id
              AND mt.MessageId = m.Id
              AND t.Id = mt.TagId
              AND co.Name = :country
              AND e.Id <> :personId
              AND (e.Id IN (SELECT k3.Person2Id
                            FROM Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3
                            WHERE k2.Person1Id = k1.Person2Id
                              AND k3.Person1Id = k2.Person2Id
                              AND k1.Person1Id = :personId)
                   OR e.Id IN (SELECT k4.Person2Id
                               FROM Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3, Person_knows_Person k4
                               WHERE k2.Person1Id = k1.Person2Id
                                 AND k3.Person1Id = k2.Person2Id
                                 AND k4.Person1Id = k3.Person2Id
                                 AND k1.Person1Id = :personId))
              AND e.Id NOT IN (SELECT k1.Person2Id
                               FROM Person_knows_Person k1
                               WHERE k1.Person1Id = :personId)
              AND e.Id NOT IN (SELECT k2.Person2Id
                               FROM Person_knows_Person k1, Person_knows_Person k2
                               WHERE k2.Person1Id = k1.Person2Id
                                 AND k1.Person1Id = :personId)
              AND EXISTS (SELECT ct.TagId
                          FROM Message_hasTag_Tag ct, Tag ctt, TagClass tc
                          WHERE ctt.Id = ct.TagId
                            AND tc.Id = ctt.TypeTagClassId
                            AND ct.MessageId = m.Id
                            AND tc.Name = :tagClass)
            GROUP BY e.Id, t.Name
            ORDER BY COUNT(DISTINCT m.Id) DESC, t.Name ASC, e.Id ASC
            """;

    private LdbcBi10() {
    }

    public static Query ldbcBi10(EntityManager em, long personId, String country, String tagClass) {
        return em.createQuery(JPQL)
                .setParameter("personId", personId)
                .setParameter("country", country)
                .setParameter("tagClass", tagClass)
                .setMaxResults(100);
    }
}
```

FILE: LdbcBi10.jpql | JpqlQuery
```jpql
SELECT e.Id, t.Name, COUNT(DISTINCT m.Id)
FROM Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
WHERE ci.Id = e.LocationCityId
  AND co.Id = ci.PartOfPlaceId
  AND m.CreatorPersonId = e.Id
  AND mt.MessageId = m.Id
  AND t.Id = mt.TagId
  AND co.Name = :country
  AND e.Id <> :personId
  AND (e.Id IN (SELECT k3.Person2Id
                FROM Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3
                WHERE k2.Person1Id = k1.Person2Id
                  AND k3.Person1Id = k2.Person2Id
                  AND k1.Person1Id = :personId)
       OR e.Id IN (SELECT k4.Person2Id
                   FROM Person_knows_Person k1, Person_knows_Person k2, Person_knows_Person k3, Person_knows_Person k4
                   WHERE k2.Person1Id = k1.Person2Id
                     AND k3.Person1Id = k2.Person2Id
                     AND k4.Person1Id = k3.Person2Id
                     AND k1.Person1Id = :personId))
  AND e.Id NOT IN (SELECT k1.Person2Id
                   FROM Person_knows_Person k1
                   WHERE k1.Person1Id = :personId)
  AND e.Id NOT IN (SELECT k2.Person2Id
                   FROM Person_knows_Person k1, Person_knows_Person k2
                   WHERE k2.Person1Id = k1.Person2Id
                     AND k1.Person1Id = :personId)
  AND EXISTS (SELECT ct.TagId
              FROM Message_hasTag_Tag ct, Tag ctt, TagClass tc
              WHERE ctt.Id = ct.TagId
                AND tc.Id = ctt.TypeTagClassId
                AND ct.MessageId = m.Id
                AND tc.Name = :tagClass)
GROUP BY e.Id, t.Name
ORDER BY COUNT(DISTINCT m.Id) DESC, t.Name ASC, e.Id ASC
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Interface-supplied system prompt and environment details (agent identity, working directory, operating system, shell, current date, model name, general handling instructions, a note on output speed); not used for the translation",
    "Interface-supplied user account context (the user's email address); ignored and not used"
  ],
  "assumptions": [
    "The code was not compiled or run; it is written from knowledge of EclipseLink and Jakarta Persistence.",
    "The Java package is LdbcSnb, the namespace of the input.",
    "The mapped fields keep the exact spelling of the C# properties (Id, CreatorPersonId, ...). Field access is used, so the JPQL attribute names have the same spelling, with conventional getters and setters (getId, setId).",
    "Message_hasTag_Tag and Person_knows_Person have composite primary keys, so each has an additional @IdClass type (Message_hasTag_TagId, Person_knows_PersonId). These are in files of their own with the role JavaEntity, although they are not entities, because no other role fits.",
    "DateTime is mapped to java.time.LocalDateTime and DateOnly to java.time.LocalDate; nullable long is mapped to Long and non-nullable long to primitive long.",
    "Foreign keys are mapped as plain scalar columns, as in the input, without relationship attributes.",
    "The inner joins of the source are written as several range variables in FROM with the join conditions in WHERE, which is equivalent for inner joins.",
    "TOP (100) has no counterpart in the JPQL text used here and is applied with setMaxResults(100) in the Java method; the .jpql file alone therefore does not contain the row limit.",
    "The ordering by the alias MessageCount is written as ordering by COUNT(DISTINCT m.Id), which is the same expression. The ordering is total over the groups up to equal tag names of different tags, which GROUP BY merges, so the 100 rows chosen are deterministic.",
    "The projection has no aliases in the JPQL; its positions are ExpertCandidatePersonId (Long), TagName (String), MessageCount (Long).",
    "personId is declared as long because the compared columns are BIGINT; an int argument is widened by the Java compiler."
  ]
}
```