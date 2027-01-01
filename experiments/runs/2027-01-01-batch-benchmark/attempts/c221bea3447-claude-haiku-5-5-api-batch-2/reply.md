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
    private long id;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime creationDate;

    @Column(name = "LocationIp", nullable = false)
    private String locationIp;

    @Column(name = "BrowserUsed", nullable = false)
    private String browserUsed;

    @Column(name = "Content")
    private String content;

    @Column(name = "ImageFile")
    private String imageFile;

    @Column(name = "Length", nullable = false)
    private int length;

    @Column(name = "CreatorPersonId", nullable = false)
    private long creatorPersonId;

    @Column(name = "LocationCountryId", nullable = false)
    private long locationCountryId;

    @Column(name = "ParentMessageId")
    private Long parentMessageId;

    @Column(name = "RootPostId", nullable = false)
    private long rootPostId;

    @Column(name = "ContainerForumId", nullable = false)
    private long containerForumId;

    @Column(name = "RootPostLanguage")
    private String rootPostLanguage;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public LocalDateTime getCreationDate() {
        return creationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.creationDate = creationDate;
    }

    public String getLocationIp() {
        return locationIp;
    }

    public void setLocationIp(String locationIp) {
        this.locationIp = locationIp;
    }

    public String getBrowserUsed() {
        return browserUsed;
    }

    public void setBrowserUsed(String browserUsed) {
        this.browserUsed = browserUsed;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public String getImageFile() {
        return imageFile;
    }

    public void setImageFile(String imageFile) {
        this.imageFile = imageFile;
    }

    public int getLength() {
        return length;
    }

    public void setLength(int length) {
        this.length = length;
    }

    public long getCreatorPersonId() {
        return creatorPersonId;
    }

    public void setCreatorPersonId(long creatorPersonId) {
        this.creatorPersonId = creatorPersonId;
    }

    public long getLocationCountryId() {
        return locationCountryId;
    }

    public void setLocationCountryId(long locationCountryId) {
        this.locationCountryId = locationCountryId;
    }

    public Long getParentMessageId() {
        return parentMessageId;
    }

    public void setParentMessageId(Long parentMessageId) {
        this.parentMessageId = parentMessageId;
    }

    public long getRootPostId() {
        return rootPostId;
    }

    public void setRootPostId(long rootPostId) {
        this.rootPostId = rootPostId;
    }

    public long getContainerForumId() {
        return containerForumId;
    }

    public void setContainerForumId(long containerForumId) {
        this.containerForumId = containerForumId;
    }

    public String getRootPostLanguage() {
        return rootPostLanguage;
    }

    public void setRootPostLanguage(String rootPostLanguage) {
        this.rootPostLanguage = rootPostLanguage;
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
    private long id;

    @Column(name = "FirstName", nullable = false)
    private String firstName;

    @Column(name = "LastName", nullable = false)
    private String lastName;

    @Column(name = "Gender", nullable = false)
    private String gender;

    @Column(name = "Birthday", nullable = false)
    private LocalDate birthday;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime creationDate;

    @Column(name = "LocationIp", nullable = false)
    private String locationIp;

    @Column(name = "BrowserUsed", nullable = false)
    private String browserUsed;

    @Column(name = "LocationCityId", nullable = false)
    private long locationCityId;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getGender() {
        return gender;
    }

    public void setGender(String gender) {
        this.gender = gender;
    }

    public LocalDate getBirthday() {
        return birthday;
    }

    public void setBirthday(LocalDate birthday) {
        this.birthday = birthday;
    }

    public LocalDateTime getCreationDate() {
        return creationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.creationDate = creationDate;
    }

    public String getLocationIp() {
        return locationIp;
    }

    public void setLocationIp(String locationIp) {
        this.locationIp = locationIp;
    }

    public String getBrowserUsed() {
        return browserUsed;
    }

    public void setBrowserUsed(String browserUsed) {
        this.browserUsed = browserUsed;
    }

    public long getLocationCityId() {
        return locationCityId;
    }

    public void setLocationCityId(long locationCityId) {
        this.locationCityId = locationCityId;
    }
}
```

FILE: LdbcIs2.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIs2 {

    public static Query ldbcIs2(EntityManager em, long personId) {
        String jpql = """
            SELECT m.id AS MessageId, COALESCE(m.content, m.imageFile) AS MessageContent,
                   m.creationDate AS MessageCreationDate, r.id AS OriginalPostId,
                   a.id AS OriginalPostAuthorId, a.firstName AS OriginalPostAuthorFirstName,
                   a.lastName AS OriginalPostAuthorLastName
            FROM Message m, Message r, Person a
            WHERE r.id = m.rootPostId AND a.id = r.creatorPersonId
              AND m.creatorPersonId = :personId
            ORDER BY m.creationDate DESC, m.id DESC
            """;
        Query query = em.createQuery(jpql);
        query.setParameter("personId", personId);
        query.setMaxResults(10);
        return query;
    }
}
```

FILE: ldbcIs2.jpql | JpqlQuery
```
SELECT m.id AS MessageId, COALESCE(m.content, m.imageFile) AS MessageContent, m.creationDate AS MessageCreationDate, r.id AS OriginalPostId, a.id AS OriginalPostAuthorId, a.firstName AS OriginalPostAuthorFirstName, a.lastName AS OriginalPostAuthorLastName FROM Message m, Message r, Person a WHERE r.id = m.rootPostId AND a.id = r.creatorPersonId AND m.creatorPersonId = :personId ORDER BY m.creationDate DESC, m.id DESC
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, not the Shop example in the rules.",
    "The table schema is the placeholder {{schema}} in every table annotation and in no SQL text, since the translation has no native SQL.",
    "Java fields are lowerCamelCase (id, creationDate, ...) with getters and setters named after the C# properties (getId, getCreationDate, ...); the mapped column names keep the database spelling from the CREATE TABLE statements.",
    "Field access is used (annotations on fields), so no @Access annotation is needed.",
    "Message.Id and Person.Id map to long, the BIGINT columns; the INT column Length maps to int; DATETIME2(3) maps to LocalDateTime, so no time zone conversion happens; DATE maps to LocalDate.",
    "Nullable columns (Content, ImageFile, ParentMessageId, RootPostLanguage) are mapped without nullable = false; ParentMessageId is a Long.",
    "Foreign-key columns (CreatorPersonId, LocationCountryId, ParentMessageId, RootPostId, ContainerForumId, LocationCityId) are mapped as plain basic columns, not as relationships, because the query needs only their values and the joins are written in JPQL.",
    "The source joins are written as theta-style joins in the FROM and WHERE clauses. For inner joins this gives the same rows as the ANSI JOIN of the source.",
    "The SQL TOP (10) is translated to query.setMaxResults(10) in Java, because JPQL has no TOP; the ORDER BY clause stays in the JPQL text, so the limit applies to the same ordered rows.",
    "The parameter personId is typed long in Java, to match the BIGINT column CreatorPersonId; the caller's integer argument widens to long.",
    "The ldbcIs2 method returns Query, because the query returns a projection; it is not run inside the method.",
    "The select-list aliases are written with AS as JPQL result variables; the rows are read by position, so the aliases do not affect the result.",
    "The JPQL file is named ldbcIs2.jpql after the method, as the rules name it MethodName.jpql; the Java class is LdbcIs2 to match the file name LdbcIs2.java.",
    "The JPQL text is duplicated as a Java text block in the query method, as the rules require the method to call em.createQuery(jpql).",
    "No native query is used, so no SqlQuery file is supplied."
  ]
}
```