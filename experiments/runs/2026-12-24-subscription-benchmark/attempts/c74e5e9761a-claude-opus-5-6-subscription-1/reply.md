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

FILE: LdbcIs1.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIs1 {

    private static final String JPQL = """
            SELECT p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed,
                   p.LocationCityId AS CityId, p.Gender, p.CreationDate
            FROM Person p
            WHERE p.Id = :personId
            """;

    private LdbcIs1() {
    }

    public static Query ldbcIs1(EntityManager em, long personId) {
        return em.createQuery(JPQL)
                .setParameter("personId", personId);
    }
}
```

FILE: LdbcIs1.jpql | JpqlQuery
```
SELECT p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed,
       p.LocationCityId AS CityId, p.Gender, p.CreationDate
FROM Person p
WHERE p.Id = :personId
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address in a system reminder; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name) and general agent instructions; none of it was used for the translation, only the model name was used for this report."
  ],
  "assumptions": [
    "The Java package is LdbcSnb, the namespace of the input, with its spelling unchanged.",
    "The persistent attributes keep the exact C# property names (FirstName, LocationCityId, ...). The annotations stand on the fields, so EclipseLink uses field access and the JPQL refers to these names; getters and setters follow the usual getX/setX form.",
    "The query class and the JPQL file are named LdbcIs1 after the input file LdbcIs1.sql, and the static method is named ldbcIs1 as in the description of the call.",
    "The parameter personId is a Java long, because the column Person.Id is BIGINT.",
    "DateOnly is mapped to java.time.LocalDate and DateTime to java.time.LocalDateTime, matching the DATE and DATETIME2(3) columns, which carry no time zone.",
    "Birthday and CreationDate have no initial value in the Java entity, whereas the C# value types default to 0001-01-01; this does not affect the rows read.",
    "The query is expressed in JPQL and not as native SQL, so there is no SqlQuery file.",
    "The code was neither compiled nor run."
  ]
}
```