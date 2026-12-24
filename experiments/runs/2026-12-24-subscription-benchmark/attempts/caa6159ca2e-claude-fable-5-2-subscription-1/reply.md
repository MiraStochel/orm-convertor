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
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity(name = "Person_knows_Person")
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_Person.Person_knows_PersonId.class)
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

    public static class Person_knows_PersonId implements Serializable {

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
            return 31 * Long.hashCode(Person1Id) + Long.hashCode(Person2Id);
        }
    }
}
```

FILE: LdbcIs3.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIs3 {

    public static Query ldbcIs3(EntityManager em, long personId) {
        String jpql = "SELECT f.Id AS PersonId, f.FirstName, f.LastName, k.CreationDate AS FriendshipCreationDate "
                + "FROM Person_knows_Person k, Person f "
                + "WHERE f.Id = k.Person2Id AND k.Person1Id = :personId "
                + "ORDER BY k.CreationDate DESC, f.Id ASC";
        Query query = em.createQuery(jpql);
        query.setParameter("personId", personId);
        return query;
    }
}
```

FILE: LdbcIs3.jpql | JpqlQuery
```
SELECT f.Id AS PersonId, f.FirstName, f.LastName, k.CreationDate AS FriendshipCreationDate FROM Person_knows_Person k, Person f WHERE f.Id = k.Person2Id AND k.Person1Id = :personId ORDER BY k.CreationDate DESC, f.Id ASC
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached automatically by the interface containing the user's email address; it was ignored and is not reproduced in the answer.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name, which is used in this report."
  ],
  "assumptions": [
    "The package of all Java files is LdbcSnb, the namespace of the input, following the rule that the package is the namespace of the input where it has one.",
    "The query class is named LdbcIs3 after the input file LdbcIs3.sql, and its static method is named ldbcIs3 as the caller names the query.",
    "The Java fields keep the exact property names of the input (Id, FirstName, Person1Id, ...) and use field access, so the JPQL attribute names equal the source names; getters and setters follow the getX/setX convention.",
    "The composite primary key of Person_knows_Person is mapped with @IdClass onto a public static nested class Person_knows_Person.Person_knows_PersonId, so that each file still holds a single top-level public class. The nested class deliberately has no serialVersionUID, so that it carries no fields other than the two key fields.",
    "BIGINT is mapped to long, DATE to java.time.LocalDate, DATETIME2(3) to java.time.LocalDateTime, and NVARCHAR/VARCHAR to String. The FriendshipCreationDate element of each Object[] row is therefore a java.time.LocalDateTime and PersonId a Long.",
    "The parameter personId is declared as long because the column Person1Id is BIGINT; an int argument widens to it implicitly.",
    "The inner join of the source is written in JPQL as a comma join with the join condition in the WHERE clause (f.Id = k.Person2Id), which returns the same rows as JOIN ... ON; no relationship mapping was added, because the input classes have none.",
    "The result aliases PersonId and FriendshipCreationDate are kept as JPQL result variables; the caller reads the rows by position as Object[].",
    "The ORDER BY of the source is kept (k.CreationDate DESC, f.Id ASC) although the order of the rows is not compared.",
    "Column and table names are written explicitly in @Column/@Table with the spelling of the DDL, and the schema is written as {{schema}} in every @Table annotation.",
    "No tool was used, nothing was searched, and no code was run; the translation was not compiled or executed."
  ]
}
```