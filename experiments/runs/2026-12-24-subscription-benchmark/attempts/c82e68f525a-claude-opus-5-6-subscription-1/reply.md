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

    public void setPerson1Id(long person1Id) {
        this.Person1Id = person1Id;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long person2Id) {
        this.Person2Id = person2Id;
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
        return Person1Id == that.Person1Id && Person2Id == that.Person2Id;
    }

    @Override
    public int hashCode() {
        return Objects.hash(Person1Id, Person2Id);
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

    public void setPerson1Id(long person1Id) {
        this.Person1Id = person1Id;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long person2Id) {
        this.Person2Id = person2Id;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.CreationDate = creationDate;
    }
}
```

FILE: LdbcIc13.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIc13 {

    private static final String SQL = """
            WITH Step AS (
                SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId, 1 AS Steps
                FROM {{schema}}.Person_knows_Person AS k
                UNION ALL
                SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, 0 AS Steps
                FROM {{schema}}.Person AS p),
            L0 AS (
                SELECT p.Id AS PersonId, 0 AS Steps
                FROM {{schema}}.Person AS p
                WHERE p.Id = ?1),
            L1 AS (
                SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
                FROM L0 AS l
                JOIN Step AS s ON s.FromPersonId = l.PersonId
                GROUP BY s.ToPersonId),
            L2 AS (
                SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
                FROM L1 AS l
                JOIN Step AS s ON s.FromPersonId = l.PersonId
                GROUP BY s.ToPersonId),
            L3 AS (
                SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
                FROM L2 AS l
                JOIN Step AS s ON s.FromPersonId = l.PersonId
                GROUP BY s.ToPersonId),
            L4 AS (
                SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
                FROM L3 AS l
                JOIN Step AS s ON s.FromPersonId = l.PersonId
                GROUP BY s.ToPersonId),
            L5 AS (
                SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
                FROM L4 AS l
                JOIN Step AS s ON s.FromPersonId = l.PersonId
                GROUP BY s.ToPersonId)
            SELECT COALESCE(l.Steps, -1) AS ShortestPathLength
            FROM {{schema}}.Person AS p
            LEFT JOIN L5 AS l ON l.PersonId = p.Id
            WHERE p.Id = ?2""";

    private LdbcIc13() {
    }

    public static Query ldbcIc13(EntityManager em, long person1Id, long person2Id) {
        Query query = em.createNativeQuery(SQL);
        query.setParameter(1, person1Id);
        query.setParameter(2, person2Id);
        return query;
    }
}
```

FILE: LdbcIc13.sql | SqlQuery
```sql
WITH Step AS (
    SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId, 1 AS Steps
    FROM {{schema}}.Person_knows_Person AS k
    UNION ALL
    SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, 0 AS Steps
    FROM {{schema}}.Person AS p),
L0 AS (
    SELECT p.Id AS PersonId, 0 AS Steps
    FROM {{schema}}.Person AS p
    WHERE p.Id = ?1),
L1 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L0 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L2 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L1 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L3 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L2 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L4 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L3 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L5 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L4 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId)
SELECT COALESCE(l.Steps, -1) AS ShortestPathLength
FROM {{schema}}.Person AS p
LEFT JOIN L5 AS l ON l.PersonId = p.Id
WHERE p.Id = ?2
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt with agent instructions and environment details (working directory, operating system, shell, model name, current date); not used for the translation, except the model name in this report.",
    "The interface supplied the user's email address as automatic context; ignored and not used."
  ],
  "assumptions": [
    "The query is written as native SQL because JPQL has no common table expressions; the T-SQL of the source is kept unchanged apart from the parameter markers. There is therefore no JpqlQuery file, only the SqlQuery file.",
    "The named parameters @person1Id and @person2Id became the positional parameters ?1 and ?2, since Jakarta Persistence defines only positional parameters for native queries; the Java method parameters keep the source names.",
    "The method parameters are of type long, matching the BIGINT columns; an int argument is widened.",
    "The query selects a single column. By default EclipseLink returns the bare value (an Integer) for each row of a single-column query rather than a one-element Object[], for JPQL and native SQL alike; the caller is assumed to accept that.",
    "The package is LdbcSnb, the namespace of the input, as the task asks, instead of the example package Shop.",
    "The entity fields keep the PascalCase property names of the input, with field access and conventional getters and setters.",
    "Person_knows_Person has the composite key (Person1Id, Person2Id) of its table, so an additional id class, Person_knows_PersonId, was added; it is not an entity and carries no mapping annotations.",
    "DateOnly is mapped to java.time.LocalDate and DateTime to java.time.LocalDateTime; these fields start as null in Java instead of the .NET default value.",
    "The code was not compiled or run."
  ]
}
```