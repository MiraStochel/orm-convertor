FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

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

FILE: Person.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDate;
import java.time.LocalDateTime;

@Entity(name = "Person")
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

FILE: LdbcIs2.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIs2 {

    private static final String JPQL =
            "SELECT m.Id, COALESCE(m.Content, m.ImageFile), m.CreationDate, r.Id, a.Id, a.FirstName, a.LastName "
            + "FROM Message m, Message r, Person a "
            + "WHERE r.Id = m.RootPostId AND a.Id = r.CreatorPersonId AND m.CreatorPersonId = :personId "
            + "ORDER BY m.CreationDate DESC, m.Id DESC";

    public static Query ldbcIs2(EntityManager em, long personId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("personId", Long.valueOf(personId));
        query.setMaxResults(10);
        return query;
    }
}
```

FILE: LdbcIs2.jpql | JpqlQuery
```
SELECT m.Id, COALESCE(m.Content, m.ImageFile), m.CreationDate, r.Id, a.Id, a.FirstName, a.LastName FROM Message m, Message r, Person a WHERE r.Id = m.RootPostId AND a.Id = r.CreatorPersonId AND m.CreatorPersonId = :personId ORDER BY m.CreationDate DESC, m.Id DESC
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface containing the user's email address - ignored, not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name) - ignored except for the model name reported above."
  ],
  "assumptions": [
    "The package of all files is LdbcSnb, the namespace of the input, instead of the placeholder package Shop.",
    "The query class is named LdbcIs2 after the source file LdbcIs2.sql, and its static method is named ldbcIs2 as the caller names the query.",
    "Entities use field access with fields spelled exactly like the C# properties (Id, CreationDate, ...), so the JPQL attribute names equal the input property names; getters and setters are getX/setX.",
    "TOP (10) is translated as query.setMaxResults(10) on the returned, not yet executed Query, because JPQL has no row-limit clause; the .jpql file therefore holds the query text without the limit.",
    "The inner joins are written as a JPQL cross product with the join conditions in the WHERE clause (FROM Message m, Message r, Person a WHERE ...), which returns the same rows as the inner joins of the source and avoids relying on EclipseLink's ON extension for unrelated entities.",
    "The ordering m.CreationDate DESC, m.Id DESC is kept so that the limit selects the same 10 rows as the source; Id is the primary key, so the order is total.",
    "The foreign-key columns (CreatorPersonId, RootPostId, ParentMessageId, ...) are mapped as basic attributes like in the input, not as relationships.",
    "DATETIME2(3) is mapped to java.time.LocalDateTime, DATE to java.time.LocalDate, BIGINT NOT NULL to long, BIGINT NULL to Long, INT to int, VARCHAR/NVARCHAR to String; the projection therefore returns MessageId, OriginalPostId and OriginalPostAuthorId as Long, MessageCreationDate as LocalDateTime and the remaining fields as String.",
    "The parameter personId is declared as long, so that the caller can pass an int or a long; it is bound as a BIGINT.",
    "Column and table names are written unquoted with the exact case of the DDL; none of them is a reserved word in T-SQL.",
    "No tool was used, nothing was searched and nothing was run; the code was not compiled or executed."
  ]
}
```