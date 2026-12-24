FILE: Person.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDate;
import java.time.LocalDateTime;

@Entity(name = "Person")
@Access(AccessType.FIELD)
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
        return this.Id;
    }

    public void setId(long Id) {
        this.Id = Id;
    }

    public String getFirstName() {
        return this.FirstName;
    }

    public void setFirstName(String FirstName) {
        this.FirstName = FirstName;
    }

    public String getLastName() {
        return this.LastName;
    }

    public void setLastName(String LastName) {
        this.LastName = LastName;
    }

    public String getGender() {
        return this.Gender;
    }

    public void setGender(String Gender) {
        this.Gender = Gender;
    }

    public LocalDate getBirthday() {
        return this.Birthday;
    }

    public void setBirthday(LocalDate Birthday) {
        this.Birthday = Birthday;
    }

    public LocalDateTime getCreationDate() {
        return this.CreationDate;
    }

    public void setCreationDate(LocalDateTime CreationDate) {
        this.CreationDate = CreationDate;
    }

    public String getLocationIp() {
        return this.LocationIp;
    }

    public void setLocationIp(String LocationIp) {
        this.LocationIp = LocationIp;
    }

    public String getBrowserUsed() {
        return this.BrowserUsed;
    }

    public void setBrowserUsed(String BrowserUsed) {
        this.BrowserUsed = BrowserUsed;
    }

    public long getLocationCityId() {
        return this.LocationCityId;
    }

    public void setLocationCityId(long LocationCityId) {
        this.LocationCityId = LocationCityId;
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
        String jpql = "SELECT p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, "
                + "p.LocationCityId AS CityId, p.Gender, p.CreationDate "
                + "FROM Person p "
                + "WHERE p.Id = :personId";
        Query query = em.createQuery(jpql);
        query.setParameter("personId", personId);
        return query;
    }
}
```

FILE: LdbcIs1.jpql | JpqlQuery
```jpql
SELECT p.FirstName, p.LastName, p.Birthday, p.LocationIp, p.BrowserUsed, p.LocationCityId AS CityId, p.Gender, p.CreationDate FROM Person p WHERE p.Id = :personId
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached an account context containing the user's email address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date) and general instructions on handling files and tools; it was ignored for the translation.",
    "The interface supplied the model name and ID, used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "The package of all Java files is LdbcSnb, the namespace of the input, following the rule 'the namespace of the input where it has one'.",
    "The entity uses field access (@Access(AccessType.FIELD), annotations on fields), and the fields keep the exact C# property names (Id, FirstName, ...), so the JPQL attribute names are spelled as in the input; getters and setters are getX/setX.",
    "Every column name is given explicitly in @Column with the spelling of the table definition, so EclipseLink's default upper-casing of column names does not apply.",
    "C# long is mapped to Java long, string to String, DateOnly (DATE) to java.time.LocalDate, and DateTime (DATETIME2(3)) to java.time.LocalDateTime; the projection therefore returns Long, String, LocalDate and LocalDateTime values.",
    "The parameter personId is declared as long, since Person.Id is BIGINT; an int or Integer argument of the caller widens to it.",
    "The query class is named LdbcIs1 after the source file and its method is ldbcIs1, as the task names the query.",
    "The SQL alias 'AS CityId' is kept as a JPQL result variable on p.LocationCityId; it does not change the position or the value of the sixth element of the Object[] row.",
    "The query is written as JPQL returning jakarta.persistence.Query (a projection of eight scalar fields); no native SQL is used, so there is no SqlQuery file.",
    "nullable and length in @Column are informational only, since the caller generates and validates no schema."
  ]
}
```