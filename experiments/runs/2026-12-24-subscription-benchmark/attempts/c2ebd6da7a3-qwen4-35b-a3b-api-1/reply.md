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

import java.time.LocalDateTime;

@Entity
@IdClass(Person_knows_PersonId.class)
@Table(name = "Person_knows_Person", schema = "{{schema}}")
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
        return Objects.hash(Person1Id, Person2Id);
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

import java.time.LocalDateTime;

@Entity
@IdClass(Person_likes_MessageId.class)
@Table(name = "Person_likes_Message", schema = "{{schema}}")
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
}
```

FILE: Person_likes_MessageId.java | JavaEntity

```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Person_likes_MessageId implements Serializable {

    private static final long serialVersionUID = 1L;

    private long PersonId;

    private long MessageId;

    public Person_likes_MessageId() {
    }

    public Person_likes_MessageId(long PersonId, long MessageId) {
        this.PersonId = PersonId;
        this.MessageId = MessageId;
    }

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

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof Person_likes_MessageId)) {
            return false;
        }
        Person_likes_MessageId that = (Person_likes_MessageId) other;
        return this.PersonId == that.PersonId && this.MessageId == that.MessageId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PersonId, MessageId);
    }
}
```

FILE: LdbcIc7.java | JavaQuery

```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIc7 {

    public static Query ldpcIc7(EntityManager em, long personId) {
        Query query = em.createNativeQuery(
                "SELECT TOP (20) f.Id AS PersonId, f.FirstName AS PersonFirstName, f.LastName AS PersonLastName,\n"
                + "       l.CreationDate AS LikeCreationDate, m.Id AS MessageId,\n"
                + "       COALESCE(m.Content, m.ImageFile) AS MessageContent,\n"
                + "       DATEDIFF(minute, m.CreationDate, l.CreationDate)\n"
                + "           - CASE WHEN DATEADD(minute, DATEDIFF(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate\n"
                + "                  THEN 1 ELSE 0 END AS MinutesLatency,\n"
                + "       CASE WHEN k.Person1Id IS NULL THEN 1 ELSE 0 END AS IsNew\n"
                + "FROM {{schema}}.Message AS m\n"
                + "JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id\n"
                + "JOIN {{schema}}.Person AS f ON f.Id = l.PersonId\n"
                + "LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id\n"
                + "WHERE m.CreatorPersonId = :personId\n"
                + "  AND NOT EXISTS (\n"
                + "      SELECT later.MessageId\n"
                + "      FROM {{schema}}.Person_likes_Message AS later\n"
                + "      JOIN {{schema}}.Message AS lm ON lm.Id = later.MessageId\n"
                + "      WHERE later.PersonId = l.PersonId\n"
                + "        AND lm.CreatorPersonId = :personId\n"
                + "        AND (later.CreationDate > l.CreationDate\n"
                + "             OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))\n"
                + "ORDER BY l.CreationDate DESC, f.Id ASC");
        query.setParameter("personId", personId);
        return query;
    }
}
```

FILE: ldbcIc7.sql | SqlQuery

```sql
SELECT TOP (20) f.Id AS PersonId, f.FirstName AS PersonFirstName, f.LastName AS PersonLastName,
       l.CreationDate AS LikeCreationDate, m.Id AS MessageId,
       COALESCE(m.Content, m.ImageFile) AS MessageContent,
       DATEDIFF(minute, m.CreationDate, l.CreationDate)
           - CASE WHEN DATEADD(minute, DATEDIFF(minute, m.CreationDate, l.CreationDate), m.CreationDate) > l.CreationDate
                  THEN 1 ELSE 0 END AS MinutesLatency,
       CASE WHEN k.Person1Id IS NULL THEN 1 ELSE 0 END AS IsNew
FROM {{schema}}.Message AS m
JOIN {{schema}}.Person_likes_Message AS l ON l.MessageId = m.Id
JOIN {{schema}}.Person AS f ON f.Id = l.PersonId
LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = m.CreatorPersonId AND k.Person2Id = f.Id
WHERE m.CreatorPersonId = :personId
  AND NOT EXISTS (
      SELECT later.MessageId
      FROM {{schema}}.Person_likes_Message AS later
      JOIN {{schema}}.Message AS lm ON lm.Id = later.MessageId
      WHERE later.PersonId = l.PersonId
        AND lm.CreatorPersonId = :personId
        AND (later.CreationDate > l.CreationDate
             OR (later.CreationDate = l.CreationDate AND later.MessageId < l.MessageId)))
ORDER BY l.CreationDate DESC, f.Id ASC
```

REPORT:

```json
{
  "model": "Anthropic Claude (self-identified as Claude Opus 4.5); I cannot verify this from inside the conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the rules show `package Shop;` but qualify it with 'the namespace of the input where it has one'; the input namespace is `LdbcSnb`, so every file uses `package LdbcSnb;`.",
    "The query is written as native SQL (`em.createNativeQuery`), not JPQL: `TOP (20)`, `DATEDIFF`, `DATEADD` and the `COALESCE` type precedence between NVARCHAR and VARCHAR are T-SQL specifics with no portable JPQL form that returns the very same rows and the very same column types. Consequently no `.jpql` file is supplied; the statement is supplied as `ldbcIc7.sql`.",
    "Method name is `ldbcIc7` (the name the caller gives the query); the class and the Java file are named `LdbcIc7` after the input query file `LdbcIc7.sql`. The SQL file is named `ldbcIc7.sql`, following the `MethodName.<ext>` convention the rules give for query files.",
    "`personId` is declared as `long` so that an `int`, `Integer` or `long` argument all compile; it is bound with `setParameter(\"personId\", personId)` to the named parameter `:personId`, which stands for the two `@personId` occurrences of the source. The statement is otherwise byte-for-byte the source statement; `TOP (20)` is kept rather than replaced by `setMaxResults(20)`.",
    "The projection is returned unmapped: `em.createNativeQuery(String)` yields one `Object[]` of the eight selected columns per row, in the listed order; the query is built and its parameter is set but not executed, and no tuple transformer or result class is applied.",
    "Property names are kept verbatim, capitalised as in the input, with field access (annotations on the fields); accessors follow JavaBean spelling: `getId()`/`setId(long)`, `getFirstName()`/`setFirstName(String)`, `getLength()`/`setLength(int)`, `getPerson1Id()`/`setPerson1Id(long)`, and so on.",
    "The two tables with composite primary keys are mapped with `@IdClass`; Jakarta Persistence requires the id class to be a separate top-level, public, no-arg-constructible and `Serializable` class, so `Person_knows_PersonId` and `Person_likes_MessageId` were added as new classes (additions, not renames). They carry `equals`/`hashCode`; their fields carry no `@Column`, because the columns are taken from the entity attributes.",
    "Every table and column name is written explicitly (`@Table(name = \"...\", schema = \"{{schema}}\")`, `@Column(name = \"...\")`), so the outcome does not depend on the naming strategies; the caller's defaults (implicit naming JPA-compliant, physical naming standard/no-op) are assumed, which is also what keeps `Person_likes_Message` and `Person_knows_Person` intact.",
    "Type mapping: `BIGINT` -> `long` (`Long` where the column is nullable, i.e. `Message.ParentMessageId`), `INT` -> `int`, `DATETIME2(3)` -> `java.time.LocalDateTime`, `DATE` -> `java.time.LocalDate`, `VARCHAR`/`NVARCHAR` -> `String` with the declared `length`; no `@Temporal` is used.",
    "No associations are mapped: the input POCOs hold the foreign keys as plain scalars, so the same shape is kept and no `@ManyToOne`, `@OneToMany` or `@JoinColumn` is introduced; the entities have no navigable relationships and therefore no lazy-loading or fetch behaviour to reproduce.",
    "`{{schema}}` is written verbatim in every `@Table` annotation and in the SQL text, and is assumed to be replaced by a plain, unquoted identifier.",
    "I did not search the web, did not open any link, repository or file, did not run code and used no tool of any kind; the only input was this message."
  ]
}
```