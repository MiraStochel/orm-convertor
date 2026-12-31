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

    public Person() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long value) {
        Id = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        LastName = value;
    }

    public String getGender() {
        return Gender;
    }

    public void setGender(String value) {
        Gender = value;
    }

    public LocalDate getBirthday() {
        return Birthday;
    }

    public void setBirthday(LocalDate value) {
        Birthday = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        CreationDate = value;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String value) {
        LocationIp = value;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String value) {
        BrowserUsed = value;
    }

    public long getLocationCityId() {
        return LocationCityId;
    }

    public void setLocationCityId(long value) {
        LocationCityId = value;
    }
}
```

FILE: LdbcIs1.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIs1 {

    public static Query ldbcIs1(EntityManager em, long personId) {
        Query query = em.createQuery(
            "SELECT p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, " +
            "p.LocationCityId, p.Gender, p.CreationDate " +
            "FROM Person p " +
            "WHERE p.Id = :personId"
        );
        query.setParameter("personId", personId);
        return query;
    }
}
```

FILE: LdbcIs1.jpql | JpqlQuery
```
SELECT p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, p.LocationCityId, p.Gender, p.CreationDate FROM Person p WHERE p.Id = :personId
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Used the input C# namespace LdbcSnb as the Java package, interpreting the shown package Shop as an illustrative placeholder where the input supplies a namespace.",
    "Mapped C# DateOnly to java.time.LocalDate and C# DateTime to java.time.LocalDateTime so that SQL Server DATE and DATETIME2 values remain timezone-neutral.",
    "Mapped the C# long properties and the SQL BIGINT identifier to Java primitive long; the query parameter is also long, which accepts an int argument by widening.",
    "Translated the query as JPQL over the mapped Person entity; the SQL alias CityId was omitted because the projection order, rather than the alias, defines the returned Object[] fields.",
    "Named the JPQL file LdbcIs1.jpql after the capitalized query name and class, consistent with the input query file name."
  ]
}
```