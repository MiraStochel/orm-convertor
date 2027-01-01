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

    @Column(name = "FirstName", nullable = false, length = 80)
    private String firstName = "";

    @Column(name = "LastName", nullable = false, length = 80)
    private String lastName = "";

    @Column(name = "Gender", nullable = false, length = 10)
    private String gender = "";

    @Column(name = "Birthday", nullable = false)
    private LocalDate birthday;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime creationDate;

    @Column(name = "LocationIp", nullable = false, length = 40)
    private String locationIp = "";

    @Column(name = "BrowserUsed", nullable = false, length = 40)
    private String browserUsed = "";

    @Column(name = "LocationCityId", nullable = false)
    private long locationCityId;

    public Person() {
    }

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

FILE: LdbcIs1.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIs1 {

    private static final String JPQL =
            "SELECT p.firstName, p.lastName, p.birthday, p.locationIp, p.browserUsed, "
            + "p.locationCityId, p.gender, p.creationDate "
            + "FROM Person p WHERE p.id = :personId";

    public static Query ldbcIs1(EntityManager em, long personId) {
        return em.createQuery(JPQL).setParameter("personId", personId);
    }
}
```

FILE: ldbcIs1.jpql | JpqlQuery
```text
SELECT p.firstName, p.lastName, p.birthday, p.locationIp, p.browserUsed, p.locationCityId, p.gender, p.creationDate FROM Person p WHERE p.id = :personId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, taken from the namespace of the input (the example 'Shop' in the rules was not used).",
    "Person is mapped to the table {{schema}}.Person; the entity name is the default, Person, so JPQL uses it directly.",
    "Id and LocationCityId (BIGINT) are mapped to primitive long; the id is the primary key and is not generated.",
    "DateOnly Birthday maps to java.time.LocalDate (SQL DATE), and DateTime CreationDate maps to java.time.LocalDateTime (DATETIME2(3)); EclipseLink maps both without converters.",
    "Column lengths and nullability in the annotations mirror the table definition; they are informative only and do not change any query.",
    "The JPQL has no 'AS CityId' result alias, because the rows are compared by position in the Object[]; the column order matches the required order FirstName, LastName, Birthday, LocationIp, BrowserUsed, CityId, Gender, CreationDate.",
    "personId is declared as long, matching the BIGINT key of Person.",
    "The query method returns jakarta.persistence.Query (not TypedQuery) because it is a projection, and it returns the query with the parameter set, without running it.",
    "The JPQL text is kept inline in LdbcIs1.java as a constant, and the same text is also given in ldbcIs1.jpql; the file is named after the method, ldbcIs1, following the MethodName.jpql pattern.",
    "No native SQL query is written, so no SqlQuery file is included; the source .sql file is translated to JPQL."
  ]
}
```