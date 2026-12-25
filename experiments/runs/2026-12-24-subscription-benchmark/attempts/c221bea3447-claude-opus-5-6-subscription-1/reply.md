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

    public void setId(long id) {
        this.Id = id;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.CreationDate = creationDate;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String locationIp) {
        this.LocationIp = locationIp;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String browserUsed) {
        this.BrowserUsed = browserUsed;
    }

    public String getContent() {
        return Content;
    }

    public void setContent(String content) {
        this.Content = content;
    }

    public String getImageFile() {
        return ImageFile;
    }

    public void setImageFile(String imageFile) {
        this.ImageFile = imageFile;
    }

    public int getLength() {
        return Length;
    }

    public void setLength(int length) {
        this.Length = length;
    }

    public long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long creatorPersonId) {
        this.CreatorPersonId = creatorPersonId;
    }

    public long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(long locationCountryId) {
        this.LocationCountryId = locationCountryId;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long parentMessageId) {
        this.ParentMessageId = parentMessageId;
    }

    public long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(long rootPostId) {
        this.RootPostId = rootPostId;
    }

    public long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(long containerForumId) {
        this.ContainerForumId = containerForumId;
    }

    public String getRootPostLanguage() {
        return RootPostLanguage;
    }

    public void setRootPostLanguage(String rootPostLanguage) {
        this.RootPostLanguage = rootPostLanguage;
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

    public void setId(long id) {
        this.Id = id;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String firstName) {
        this.FirstName = firstName;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String lastName) {
        this.LastName = lastName;
    }

    public String getGender() {
        return Gender;
    }

    public void setGender(String gender) {
        this.Gender = gender;
    }

    public LocalDate getBirthday() {
        return Birthday;
    }

    public void setBirthday(LocalDate birthday) {
        this.Birthday = birthday;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.CreationDate = creationDate;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String locationIp) {
        this.LocationIp = locationIp;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String browserUsed) {
        this.BrowserUsed = browserUsed;
    }

    public long getLocationCityId() {
        return LocationCityId;
    }

    public void setLocationCityId(long locationCityId) {
        this.LocationCityId = locationCityId;
    }
}
```

FILE: LdbcIs2.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIs2 {

    private static final String JPQL = """
            SELECT m.Id AS MessageId, COALESCE(m.Content, m.ImageFile) AS MessageContent,
                   m.CreationDate AS MessageCreationDate, r.Id AS OriginalPostId,
                   a.Id AS OriginalPostAuthorId, a.FirstName AS OriginalPostAuthorFirstName,
                   a.LastName AS OriginalPostAuthorLastName
            FROM Message m, Message r, Person a
            WHERE r.Id = m.RootPostId
              AND a.Id = r.CreatorPersonId
              AND m.CreatorPersonId = :personId
            ORDER BY m.CreationDate DESC, m.Id DESC
            """;

    private LdbcIs2() {
    }

    public static Query ldbcIs2(EntityManager em, long personId) {
        return em.createQuery(JPQL)
                .setParameter("personId", personId)
                .setMaxResults(10);
    }
}
```

FILE: LdbcIs2.jpql | JpqlQuery
```jpql
SELECT m.Id AS MessageId, COALESCE(m.Content, m.ImageFile) AS MessageContent,
       m.CreationDate AS MessageCreationDate, r.Id AS OriginalPostId,
       a.Id AS OriginalPostAuthorId, a.FirstName AS OriginalPostAuthorFirstName,
       a.LastName AS OriginalPostAuthorLastName
FROM Message m, Message r, Person a
WHERE r.Id = m.RootPostId
  AND a.Id = r.CreatorPersonId
  AND m.CreatorPersonId = :personId
ORDER BY m.CreationDate DESC, m.Id DESC
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a context entry with the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied a system prompt with agent identity and general instructions, environment details (working directory, platform, shell, OS version), the model name and the current date; only the model name was used, for this report."
  ],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, instead of the example name Shop.",
    "Java fields keep the PascalCase property names of the input, because EclipseLink does not require another spelling; the annotations are on the fields, so access is by field and the JPQL paths use the same names (m.Id, m.CreationDate).",
    "The query class and its JPQL file are named after the source file (LdbcIs2); the method is ldbcIs2, as the caller's list names it.",
    "TOP (10) has no JPQL equivalent and is expressed with setMaxResults(10) in the Java method, so the .jpql file alone does not carry the row limit.",
    "The two inner joins are written as range variables with their join conditions in the WHERE clause, which is equivalent for inner joins and does not depend on how EclipseLink orders ON clauses between unrelated entities. No relationship attributes were added, as the input classes have none.",
    "DateTime (DATETIME2(3)) is mapped to java.time.LocalDateTime and DateOnly (DATE) to java.time.LocalDate; long? is mapped to java.lang.Long, and non-nullable numbers to Java primitives.",
    "The non-nullable date fields have no initializer and are null in a newly created object, whereas the .NET properties default to the minimum date; this does not affect rows that are read.",
    "personId is declared as a primitive long to match the BIGINT column; int, Integer and Long arguments are accepted as well.",
    "The code was not compiled or run."
  ]
}
```