FILE: Person.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDate;
import java.time.LocalDateTime;

@Entity
@Table(name = "{{schema}}.Person")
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "{{schema}}.Person_knows_Person")
@IdClass(Person_knows_PersonKey.class)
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

FILE: Person_knows_PersonKey.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class Person_knows_PersonKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private long Person1Id;

    private long Person2Id;

    public Person_knows_PersonKey() {
    }

    public Person_knows_PersonKey(long Person1Id, long Person2Id) {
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
        if (!(other instanceof Person_knows_PersonKey)) {
            return false;
        }
        Person_knows_PersonKey otherKey = (Person_knows_PersonKey) other;
        return this.Person1Id == otherKey.Person1Id && this.Person2Id == otherKey.Person2Id;
    }

    @Override
    public int hashCode() {
        return Objects.hash(Person1Id, Person2Id);
    }
}
```

FILE: LdbcIc13.java | JavaQuery

```java
package Shop;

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
                WHERE p.Id = :person1Id),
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
            WHERE p.Id = :person2Id
            """;

    public static Query ldbcIc13(EntityManager em, long person1Id, long person2Id) {
        Query query = em.createNativeQuery(SQL);
        query.setParameter("person1Id", person1Id);
        query.setParameter("person2Id", person2Id);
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
    WHERE p.Id = :person1Id),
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
WHERE p.Id = :person2Id
```

REPORT:

```json
{
  "model": "Anthropic Claude (the model behind this interface; the exact version string was not disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is written as native T-SQL (em.createNativeQuery) because the source uses a T-SQL WITH common table expression with several chained levels plus MIN aggregation, which JPQL cannot express; the SQL text is kept byte-for-byte identical to the source except that the T-SQL parameters @person1Id/@person2Id become JPA named parameters :person1Id/:person2Id, which EclipseLink binds as JDBC parameter markers.",
    "The query method parameters are declared as long even though the description says 'an integer'; a Java int argument widens implicitly to long, so the signature accepts both int and long arguments, and the columns Person.Id / Person_knows_Person.Person1Id / Person2Id are BIGINT.",
    "The method returns jakarta.persistence.Query (not TypedQuery) because the query is a single-column projection obtained from a native SQL statement.",
    "For a native query with exactly one selected column, JPA/EclipseLink hands back the scalar value of that column for each row rather than a one-element Object[]; no JPA construct can force a one-element Object[], so ShortestPathLength comes back as that single value (an Integer, since COALESCE/MIN over int columns is int).",
    "DateOnly is mapped to java.time.LocalDate and DateTime to java.time.LocalDateTime; neither column is touched by the query.",
    "The composite primary key of Person_knows_Person is mapped with @IdClass; the key class Person_knows_PersonKey needs its own file (one public class per file) and is labelled with the only Java role offered, JavaEntity, although it carries no JPA entity annotation and is therefore not registered as an entity by the persistence unit builder.",
    "The schema placeholder is written unquoted ({{schema}}.Person, {{schema}}.Person_knows_Person) exactly as in the input, assuming the substituted schema name is a plain SQL Server identifier.",
    "Field and property names keep the input's PascalCase spelling (Id, FirstName, ..., Person1Id, ...); Java getters/setters follow the usual getFirstName/setFirstName form.",
    "Column lengths and nullability are stated for fidelity only; the caller performs no schema generation or validation."
  ]
}
```