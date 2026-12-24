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
    private long Id;

    @Column(name = "CreationDate")
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp")
    private String LocationIp = "";

    @Column(name = "BrowserUsed")
    private String BrowserUsed = "";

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

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@IdClass(Message_hasTag_TagId.class)
@Table(name = "Message_hasTag_Tag", schema = "{{schema}}")
public class Message_hasTag_Tag {

    @Id
    @Column(name = "MessageId")
    private long MessageId;

    @Id
    @Column(name = "TagId")
    private long TagId;

    public Message_hasTag_Tag() {
    }

    public long getMessageId() {
        return this.MessageId;
    }

    public void setMessageId(long value) {
        this.MessageId = value;
    }

    public long getTagId() {
        return this.TagId;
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

public class Message_hasTag_TagId implements Serializable {

    private long MessageId;

    private long TagId;

    public Message_hasTag_TagId() {
    }

    public Message_hasTag_TagId(long messageId, long tagId) {
        this.MessageId = messageId;
        this.TagId = tagId;
    }

    public long getMessageId() {
        return this.MessageId;
    }

    public void setMessageId(long value) {
        this.MessageId = value;
    }

    public long getTagId() {
        return this.TagId;
    }

    public void setTagId(long value) {
        this.TagId = value;
    }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof Message_hasTag_TagId)) {
            return false;
        }
        Message_hasTag_TagId that = (Message_hasTag_TagId) other;
        return this.MessageId == that.MessageId && this.TagId == that.TagId;
    }

    @Override
    public int hashCode() {
        return 31 * Long.hashCode(this.MessageId) + Long.hashCode(this.TagId);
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
    private long Id;

    @Column(name = "FirstName")
    private String FirstName = "";

    @Column(name = "LastName")
    private String LastName = "";

    @Column(name = "Gender")
    private String Gender = "";

    @Column(name = "Birthday")
    private LocalDate Birthday;

    @Column(name = "CreationDate")
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp")
    private String LocationIp = "";

    @Column(name = "BrowserUsed")
    private String BrowserUsed = "";

    @Column(name = "LocationCityId")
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
import java.time.LocalDateTime;

@Entity
@IdClass(Person_knows_PersonId.class)
@Table(name = "Person_knows_Person", schema = "{{schema}}")
public class Person_knows_Person {

    @Id
    @Column(name = "Person1Id")
    private long Person1Id;

    @Id
    @Column(name = "Person2Id")
    private long Person2Id;

    @Column(name = "CreationDate")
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

FILE: Person_knows_PersonId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;

public class Person_knows_PersonId implements Serializable {

    private long Person1Id;

    private long Person2Id;

    public Person_knows_PersonId() {
    }

    public Person_knows_PersonId(long person1Id, long person2Id) {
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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof Person_knows_PersonId)) {
            return false;
        }
        Person_knows_PersonId that = (Person_knows_PersonId) other;
        return this.Person1Id == that.Person1Id && this.Person2Id == that.Person2Id;
    }

    @Override
    public int hashCode() {
        return 31 * Long.hashCode(this.Person1Id) + Long.hashCode(this.Person2Id);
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
    private String Name = "";

    @Column(name = "Url")
    private String Url = "";

    @Column(name = "Type")
    private String Type = "";

    @Column(name = "PartOfPlaceId")
    private Long PartOfPlaceId;

    public Place() {
    }

    public long getId() {
        return this.Id;
    }

    public void setId(long value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrl() {
        return this.Url;
    }

    public void setUrl(String value) {
        this.Url = value;
    }

    public String getType() {
        return this.Type;
    }

    public void setType(String value) {
        this.Type = value;
    }

    public Long getPartOfPlaceId() {
        return this.PartOfPlaceId;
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
    private long Id;

    @Column(name = "Name")
    private String Name = "";

    @Column(name = "Url")
    private String Url = "";

    @Column(name = "TypeTagClassId")
    private long TypeTagClassId;

    public Tag() {
    }

    public long getId() {
        return this.Id;
    }

    public void setId(long value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrl() {
        return this.Url;
    }

    public void setUrl(String value) {
        this.Url = value;
    }

    public long getTypeTagClassId() {
        return this.TypeTagClassId;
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
    private long Id;

    @Column(name = "Name")
    private String Name = "";

    @Column(name = "Url")
    private String Url = "";

    @Column(name = "SubclassOfTagClassId")
    private Long SubclassOfTagClassId;

    public TagClass() {
    }

    public long getId() {
        return this.Id;
    }

    public void setId(long value) {
        this.Id = value;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrl() {
        return this.Url;
    }

    public void setUrl(String value) {
        this.Url = value;
    }

    public Long getSubclassOfTagClassId() {
        return this.SubclassOfTagClassId;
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
            SELECT e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
            FROM Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
            WHERE ci.Id = e.LocationCityId
              AND co.Id = ci.PartOfPlaceId
              AND m.CreatorPersonId = e.Id
              AND mt.MessageId = m.Id
              AND t.Id = mt.TagId
              AND co.Name = :country
              AND e.Id <> :personId
              AND (e.Id IN (SELECT a3.Person2Id FROM Person_knows_Person a1, Person_knows_Person a2, Person_knows_Person a3
                            WHERE a2.Person1Id = a1.Person2Id
                              AND a3.Person1Id = a2.Person2Id
                              AND a1.Person1Id = :personId)
                   OR e.Id IN (SELECT b4.Person2Id FROM Person_knows_Person b1, Person_knows_Person b2, Person_knows_Person b3, Person_knows_Person b4
                               WHERE b2.Person1Id = b1.Person2Id
                                 AND b3.Person1Id = b2.Person2Id
                                 AND b4.Person1Id = b3.Person2Id
                                 AND b1.Person1Id = :personId))
              AND e.Id NOT IN (SELECT c1.Person2Id FROM Person_knows_Person c1 WHERE c1.Person1Id = :personId)
              AND e.Id NOT IN (SELECT d2.Person2Id FROM Person_knows_Person d1, Person_knows_Person d2
                               WHERE d2.Person1Id = d1.Person2Id
                                 AND d1.Person1Id = :personId)
              AND EXISTS (SELECT ct.TagId FROM Message_hasTag_Tag ct, Tag ctt, TagClass tc
                          WHERE ctt.Id = ct.TagId
                            AND tc.Id = ctt.TypeTagClassId
                            AND ct.MessageId = m.Id
                            AND tc.Name = :tagClass)
            GROUP BY e.Id, t.Name
            ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
            """;

    public static Query ldbcBi10(EntityManager em, long personId, String country, String tagClass) {
        Query query = em.createQuery(JPQL);
        query.setParameter("personId", Long.valueOf(personId));
        query.setParameter("country", country);
        query.setParameter("tagClass", tagClass);
        query.setMaxResults(100);
        return query;
    }
}
```

FILE: LdbcBi10.jpql | JpqlQuery
```
SELECT e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
FROM Person e, Place ci, Place co, Message m, Message_hasTag_Tag mt, Tag t
WHERE ci.Id = e.LocationCityId
  AND co.Id = ci.PartOfPlaceId
  AND m.CreatorPersonId = e.Id
  AND mt.MessageId = m.Id
  AND t.Id = mt.TagId
  AND co.Name = :country
  AND e.Id <> :personId
  AND (e.Id IN (SELECT a3.Person2Id FROM Person_knows_Person a1, Person_knows_Person a2, Person_knows_Person a3
                WHERE a2.Person1Id = a1.Person2Id
                  AND a3.Person1Id = a2.Person2Id
                  AND a1.Person1Id = :personId)
       OR e.Id IN (SELECT b4.Person2Id FROM Person_knows_Person b1, Person_knows_Person b2, Person_knows_Person b3, Person_knows_Person b4
                   WHERE b2.Person1Id = b1.Person2Id
                     AND b3.Person1Id = b2.Person2Id
                     AND b4.Person1Id = b3.Person2Id
                     AND b1.Person1Id = :personId))
  AND e.Id NOT IN (SELECT c1.Person2Id FROM Person_knows_Person c1 WHERE c1.Person1Id = :personId)
  AND e.Id NOT IN (SELECT d2.Person2Id FROM Person_knows_Person d1, Person_knows_Person d2
                   WHERE d2.Person1Id = d1.Person2Id
                     AND d1.Person1Id = :personId)
  AND EXISTS (SELECT ct.TagId FROM Message_hasTag_Tag ct, Tag ctt, TagClass tc
              WHERE ctt.Id = ct.TagId
                AND tc.Id = ctt.TypeTagClassId
                AND ct.MessageId = m.Id
                AND tc.Name = :tagClass)
GROUP BY e.Id, t.Name
ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that holds the user's email address; ignored, not used in the translation and not repeated here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report.",
    "A system instruction naming the agent identity (a Claude agent built on Anthropic's Claude Agent SDK); not used in the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EclipseLink and Jakarta Persistence only.",
    "The package is LdbcSnb, the namespace of the input, not the example name Shop.",
    "Entities use field access with the fields spelled exactly as the C# properties (Id, Name, Person1Id, ...), so the JPQL paths keep the source names; getters and setters are getX/setX.",
    "Non-nullable BIGINT/INT columns map to long/int, nullable BIGINT to Long, DATETIME2(3) to java.time.LocalDateTime, DATE to java.time.LocalDate, and all character columns to String.",
    "The two tables with composite primary keys use @IdClass; the id classes Message_hasTag_TagId and Person_knows_PersonId are extra files of role JavaEntity that are plain serializable classes, not entities.",
    "The query is written as JPQL, not native SQL. The entities have no relationship mappings, so the inner joins of the source are comma-separated FROM entries with the join conditions in WHERE, which is equivalent for inner joins.",
    "Aliases inside the subqueries were renamed (a1..a3, b1..b4, c1, d1..d2) so that no identification variable repeats within the JPQL statement; the result aliases ExpertCandidatePersonId, TagName and MessageCount are kept.",
    "TOP (100) is expressed as setMaxResults(100) on the returned Query. The ORDER BY (MessageCount DESC, t.Name ASC, e.Id ASC) is total over the grouped rows, so the same 100 rows are selected whether EclipseLink emits OFFSET/FETCH or a JDBC row limit.",
    "EclipseLink replaces the select list of the EXISTS subquery with a constant, which does not change the result.",
    "The method parameter personId is declared as long so that an int, long, Integer or Long argument is accepted; country and tagClass are String and are bound as Unicode parameters like Dapper's nvarchar parameters.",
    "COUNT(DISTINCT m.Id) comes back as a Long from JPQL, whereas the T-SQL source yields an INT; the numeric value is the same and the caller is assumed to compare it numerically.",
    "Identifiers are emitted unquoted; none of the table or column names is a T-SQL reserved word, and the real schema name that replaces {{schema}} is assumed to be a regular identifier, as the unquoted source SQL already requires."
  ]
}
```