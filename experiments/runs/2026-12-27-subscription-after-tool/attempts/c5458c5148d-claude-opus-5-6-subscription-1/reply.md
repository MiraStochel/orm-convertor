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
    private Long Id;

    @Column(name = "FirstName", length = 80, nullable = false, columnDefinition = "nvarchar(80)")
    private String FirstName = "";

    @Column(name = "LastName", length = 80, nullable = false, columnDefinition = "nvarchar(80)")
    private String LastName = "";

    @Column(name = "Gender", length = 10, nullable = false)
    private String Gender = "";

    @Column(name = "Birthday", nullable = false)
    private LocalDate Birthday;

    @Column(name = "CreationDate", secondPrecision = 3, nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", length = 40, nullable = false)
    private String LocationIp = "";

    @Column(name = "BrowserUsed", length = 40, nullable = false)
    private String BrowserUsed = "";

    @Column(name = "LocationCityId", nullable = false)
    private long LocationCityId;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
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
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_Person.Person_knows_PersonId.class)
public class Person_knows_Person {

    @Id
    @Column(name = "Person1Id")
    private Long Person1Id;

    @Id
    @Column(name = "Person2Id")
    private Long Person2Id;

    @Column(name = "CreationDate", secondPrecision = 3, nullable = false)
    private LocalDateTime CreationDate;

    public static class Person_knows_PersonId implements Serializable {
        private Long Person1Id;
        private Long Person2Id;

        public Person_knows_PersonId() {
        }

        public Person_knows_PersonId(Long Person1Id, Long Person2Id) {
            this.Person1Id = Person1Id;
            this.Person2Id = Person2Id;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Person_knows_PersonId other
                && Objects.equals(Person1Id, other.Person1Id)
                && Objects.equals(Person2Id, other.Person2Id);
        }

        @Override
        public int hashCode() {
            return Objects.hash(Person1Id, Person2Id);
        }
    }

    public Long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(Long value) {
        this.Person1Id = value;
    }

    public Long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(Long value) {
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

FILE: LdbcIc13Query.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class LdbcIc13Query {
public static Query ldbcIc13(EntityManager em, long person1Id, long person2Id) {
    return em.createNativeQuery("""
        WITH Step AS (
            SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId, 1 AS Steps
            FROM {{schema}}.Person_knows_Person AS k
        
            UNION ALL
        
            SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, 0 AS Steps
            FROM {{schema}}.Person AS p
        ),
        L0 AS (
            SELECT p.Id AS PersonId, 0 AS Steps
            FROM {{schema}}.Person AS p
            WHERE p.Id = ?1
        ),
        L1 AS (
            SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
            FROM L0 AS l
            INNER JOIN Step s ON s.FromPersonId = l.PersonId
            GROUP BY s.ToPersonId
        ),
        L2 AS (
            SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
            FROM L1 AS l
            INNER JOIN Step s ON s.FromPersonId = l.PersonId
            GROUP BY s.ToPersonId
        ),
        L3 AS (
            SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
            FROM L2 AS l
            INNER JOIN Step s ON s.FromPersonId = l.PersonId
            GROUP BY s.ToPersonId
        ),
        L4 AS (
            SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
            FROM L3 AS l
            INNER JOIN Step s ON s.FromPersonId = l.PersonId
            GROUP BY s.ToPersonId
        ),
        L5 AS (
            SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
            FROM L4 AS l
            INNER JOIN Step s ON s.FromPersonId = l.PersonId
            GROUP BY s.ToPersonId
        )
        SELECT COALESCE(l.Steps, -1) AS ShortestPathLength
        FROM {{schema}}.Person AS p
        LEFT JOIN L5 l ON l.PersonId = p.Id
        WHERE p.Id = ?2
        """)
        .setParameter(1, person1Id)
        .setParameter(2, person2Id);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
WITH Step AS (
    SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId, 1 AS Steps
    FROM {{schema}}.Person_knows_Person AS k

    UNION ALL

    SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, 0 AS Steps
    FROM {{schema}}.Person AS p
),
L0 AS (
    SELECT p.Id AS PersonId, 0 AS Steps
    FROM {{schema}}.Person AS p
    WHERE p.Id = @person1Id
),
L1 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L0 AS l
    INNER JOIN Step s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId
),
L2 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L1 AS l
    INNER JOIN Step s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId
),
L3 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L2 AS l
    INNER JOIN Step s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId
),
L4 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L3 AS l
    INNER JOIN Step s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId
),
L5 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L4 AS l
    INNER JOIN Step s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId
)
SELECT COALESCE(l.Steps, -1) AS ShortestPathLength
FROM {{schema}}.Person AS p
LEFT JOIN L5 l ON l.PersonId = p.Id
WHERE p.Id = @person2Id
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Person): Table name 'Person' supplied by the database catalog.",
    "Supplied (Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Length 80 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Length 80 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Length 10 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Database type Date supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Length 40 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Length 40 supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person): Primary key (Id) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person_knows_Person): Table name 'Person_knows_Person' supplied by the database catalog.",
    "Supplied (Person_knows_Person): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Person_knows_Person.Person1Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person1Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person): Primary key (Person1Id, Person2Id) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person1 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (Person_knows_Person): The catalog states the foreign key FK_Person_knows_Person_Person2 towards 'Person', but the entity has no navigation property of that type; the relation is not generated.",
    "Supplied (Person_knows_Person): The whole primary key of '{{schema}}.Person_knows_Person' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Convention (Person_knows_Person, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'Person_knows_PersonId' by convention (decision 077).",
    "Fallback (query LdbcIc13, unit LdbcIc13.sql, artifact JavaQuery): The query reads the intermediate results 'Step', 'L0', 'L1', 'L2', 'L3', 'L4', 'L5' as sources of rows - common table expressions or derived tables - which the query language of EclipseLink cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect."
  ]
}
```
