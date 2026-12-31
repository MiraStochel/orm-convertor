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
    @Column(name = "Id")
    private long id;

    @Column(name = "FirstName")
    private String firstName;

    @Column(name = "LastName")
    private String lastName;

    @Column(name = "Gender")
    private String gender;

    @Column(name = "Birthday")
    private LocalDate birthday;

    @Column(name = "CreationDate")
    private LocalDateTime creationDate;

    @Column(name = "LocationIp")
    private String locationIp;

    @Column(name = "BrowserUsed")
    private String browserUsed;

    @Column(name = "LocationCityId")
    private long locationCityId;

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

FILE: ldbcIs1.java | JavaQuery

```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ldbcIs1 {

    public static Query ldbcIs1(EntityManager em, long personId) {
        String jpql = "SELECT p.firstName, p.lastName, p.birthday, p.locationIp, p.browserUsed, "
                + "p.locationCityId, p.gender, p.creationDate "
                + "FROM Person p WHERE p.id = :personId";
        Query query = em.createQuery(jpql);
        query.setParameter("personId", personId);
        return query;
    }
}
```

FILE: ldbcIs1.jpql | JpqlQuery

```
SELECT p.firstName, p.lastName, p.birthday, p.locationIp, p.browserUsed, p.locationCityId, p.gender, p.creationDate FROM Person p WHERE p.id = :personId
```

REPORT:

```json
{
  "model": "Anthropic Claude (Opus 4.x generation); the exact version identifier is not verifiable from inside this reply",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the prompt writes 'package Shop;' but adds 'the namespace of the input where it has one'; the input namespace is LdbcSnb, so every file uses 'package LdbcSnb;' and all files stay in that one package.",
    "Names: the source query is identified as 'ldbcIs1' (file LdbcIs1.sql), so the query file is ldbcIs1.java, its public class is ldbcIs1 (a public class must match its file name exactly) and the single public static method is ldbcIs1, matching the name the caller uses. The JPQL text file is ldbcIs1.jpql.",
    "Parameter type: the source parameter @personId compares against the BIGINT column Person.Id (C# long), so the method parameter is 'long personId'; an int or Integer argument from the caller is converted by widening or by unboxing plus widening, and a long/Long argument binds directly. The JPQL parameter keeps the source spelling ':personId'.",
    "Types: C# DateOnly maps to java.time.LocalDate (SQL DATE) and C# DateTime maps to java.time.LocalDateTime (SQL DATETIME2(3)); EclipseLink 5.0 maps these JSR-310 types natively, so no @Temporal is used. C# long maps to Java long (BIGINT), C# string maps to String.",
    "The query is a projection, so the method returns jakarta.persistence.Query built with em.createQuery(jpql) and each row comes back as an Object[] of the eight selected attributes in the source order (FirstName, LastName, Birthday, LocationIp, BrowserUsed, LocationCityId, Gender, CreationDate); the query is not executed by the method.",
    "The source alias 'p.LocationCityId AS CityId' is not repeated as a select alias in the JPQL: rows are read positionally, so the alias carries no information, and omitting it avoids relying on select-clause alias support in the JPQL parser.",
    "Schema: every table reference carries schema \"{{schema}}\" through @Table(name = \"Person\", schema = \"{{schema}}\"); JPQL names the entity by its entity name (the simple class name 'Person'), which EclipseLink resolves to {{schema}}.Person. Column names are written exactly as in the DDL, since eclipselink.jpa.uppercase-column-names is not set.",
    "Mapping is field-based (@Id on the field) with a getter and a setter for each of the eight mapped fields, an implicit public no-arg constructor, and no equals/hashCode/toString; the entity is only read by the translated query.",
    "No native SQL was needed, so no .sql file is produced; no persistence.xml, orm.xml, package-info, customizer or configuration of any kind is emitted, and nothing is created, altered or dropped against the database.",
    "No tool, web lookup, repository, file access or extra context (memory, saved user facts, custom instructions, project, attachment) was used; the translation relies solely on this message and on general knowledge of Dapper, JPA and EclipseLink."
  ]
}
```