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
    private Long Id;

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

    public Long getId() {
        return Id;
    }

    public void setId(Long Id) {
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

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_PersonKey.class)
public class Person_knows_Person {

    @Id
    @Column(name = "Person1Id", nullable = false)
    private Long Person1Id;

    @Id
    @Column(name = "Person2Id", nullable = false)
    private Long Person2Id;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    public Long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(Long Person1Id) {
        this.Person1Id = Person1Id;
    }

    public Long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(Long Person2Id) {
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
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Person_knows_PersonKey implements Serializable {

    private Long Person1Id;

    private Long Person2Id;

    public Person_knows_PersonKey() {
    }

    public Long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(Long Person1Id) {
        this.Person1Id = Person1Id;
    }

    public Long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(Long Person2Id) {
        this.Person2Id = Person2Id;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof Person_knows_PersonKey)) {
            return false;
        }
        Person_knows_PersonKey other = (Person_knows_PersonKey) o;
        return Objects.equals(Person1Id, other.Person1Id)
                && Objects.equals(Person2Id, other.Person2Id);
    }

    @Override
    public int hashCode() {
        return Objects.hash(Person1Id, Person2Id);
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
        String jpql = "SELECT f.Id, f.FirstName, f.LastName, k.CreationDate "
                + "FROM Person_knows_Person k, Person f "
                + "WHERE f.Id = k.Person2Id AND k.Person1Id = :personId "
                + "ORDER BY k.CreationDate DESC, f.Id ASC";
        Query query = em.createQuery(jpql);
        query.setParameter("personId", personId);
        return query;
    }
}
```

FILE: ldbcIs3.jpql | JpqlQuery
```text
SELECT f.Id, f.FirstName, f.LastName, k.CreationDate FROM Person_knows_Person k, Person f WHERE f.Id = k.Person2Id AND k.Person1Id = :personId ORDER BY k.CreationDate DESC, f.Id ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic), Claude Opus 4",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, not the example name Shop.",
    "The schema placeholder {{schema}} is written unchanged in every @Table annotation.",
    "Person maps to table Person, with property names kept in PascalCase as field names and column names equal to the SQL column names.",
    "Birthday maps to java.time.LocalDate (DATE) and CreationDate to java.time.LocalDateTime (DATETIME2(3)); EclipseLink 5.0.0 supports these types natively.",
    "LocationCityId and the other non-key numeric columns are primitive long; the key columns are Long wrappers, as @IdClass requires.",
    "Person_knows_Person uses a composite key via @IdClass(Person_knows_PersonKey.class); the key class is a separate public JavaEntity file.",
    "No relationship mappings (@ManyToOne) are added; the foreign keys are only represented by the scalar columns, since the task maps tables and does not ask for navigation.",
    "The query is a theta-style join in JPQL (FROM Person_knows_Person k, Person f WHERE f.Id = k.Person2Id) instead of a JOIN ... ON, to avoid relying on entity join syntax.",
    "JPQL does not support AS aliases in the select clause, so the select lists the four fields in the order of the source and each row is an Object[] in that order; the aliases PersonId and FriendshipCreationDate are therefore not present in the result.",
    "The parameter personId is declared as long, which accepts an integer argument from the caller.",
    "The JPQL file is named ldbcIs3.jpql, after the method name, as the role template MethodName.jpql asks.",
    "The JPQL text is also held as a string constant inside the Java query class; the query is not read from the .jpql file at run time.",
    "The query method returns jakarta.persistence.Query, because it returns a projection, and does not execute it.",
    "ORDER BY k.CreationDate DESC, f.Id ASC is kept; both sort keys are in the select list, so the ordering is well defined in JPQL.",
    "The column length attributes (80, 10, 40) follow the NVARCHAR and VARCHAR sizes of the SQL table; the nullable flags follow the NOT NULL constraints."
  ]
}
```