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
    private long Id;

    @Column(name = "FirstName", nullable = false)
    private String FirstName;

    @Column(name = "LastName", nullable = false)
    private String LastName;

    @Column(name = "Gender", nullable = false)
    private String Gender;

    @Column(name = "Birthday", nullable = false)
    private LocalDate Birthday;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", nullable = false)
    private String LocationIp;

    @Column(name = "BrowserUsed", nullable = false)
    private String BrowserUsed;

    @Column(name = "LocationCityId", nullable = false)
    private long LocationCityId;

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

FILE: LdbcIs1.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIs1 {

    public static Query ldbcIs1(EntityManager em, long personId) {
        String jpql = "SELECT p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, p.LocationCityId, p.Gender, p.CreationDate FROM Person p WHERE p.Id = :personId";
        return em.createQuery(jpql).setParameter("personId", personId);
    }
}
```

FILE: ldbcIs1.jpql | JpqlQuery
```text
SELECT p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, p.LocationCityId, p.Gender, p.CreationDate FROM Person p WHERE p.Id = :personId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input Person.cs, not the example name Shop.",
    "The schema placeholder {{schema}} is written in the @Table annotation of Person.",
    "Person is mapped as entity name Person (default) onto table Person in {{schema}}; Id is assigned by the caller, so there is no @GeneratedValue.",
    "Field names equal the input property names (Id, FirstName, ...); getters and setters follow them as getX/setX.",
    "DateOnly Birthday maps to java.time.LocalDate (DATE); DateTime CreationDate maps to java.time.LocalDateTime (DATETIME2(3)).",
    "personId is declared as long because Person.Id is BIGINT; an int or Integer argument widens to it.",
    "The query method is ldbcIs1, so its JPQL file is ldbcIs1.jpql; the class is LdbcIs1 in LdbcIs1.java.",
    "The AS CityId alias is omitted from the JPQL select clause; the rows are Object[] in the select order, so the alias does not affect the result.",
    "The JPQL string is inlined in the Java method as a local string and also given as the text-only .jpql file.",
    "The method returns a Query that is not executed, as required for a projection query.",
    "No native SQL is used, so no SqlQuery file is written."
  ]
}
```