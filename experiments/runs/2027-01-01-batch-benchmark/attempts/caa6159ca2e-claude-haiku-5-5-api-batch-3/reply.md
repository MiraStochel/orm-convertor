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
    private String FirstName = "";

    @Column(name = "LastName", nullable = false)
    private String LastName = "";

    @Column(name = "Gender", nullable = false)
    private String Gender = "";

    @Column(name = "Birthday", nullable = false)
    private LocalDate Birthday;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", nullable = false)
    private String LocationIp = "";

    @Column(name = "BrowserUsed", nullable = false)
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
}
```

FILE: Person_knows_PersonKey.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Person_knows_PersonKey implements Serializable {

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
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof Person_knows_PersonKey)) {
            return false;
        }
        Person_knows_PersonKey other = (Person_knows_PersonKey) o;
        return Person1Id == other.Person1Id && Person2Id == other.Person2Id;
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
        String jpql = "SELECT f.Id, f.FirstName, f.LastName, k.CreationDate FROM Person_knows_Person k, Person f WHERE f.Id = k.Person2Id AND k.Person1Id = :personId ORDER BY k.CreationDate DESC, f.Id ASC";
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
  "model": "Claude, Anthropic (exact version not disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input, not the Shop example in the rules.",
    "Property names are kept as in the input (Id, FirstName, ...), so fields, getters and setters use PascalCase names (getId, getFirstName, ...) and JPQL uses them verbatim.",
    "DateOnly maps to java.time.LocalDate (DATE); DateTime maps to java.time.LocalDateTime (DATETIME2(3)).",
    "Person_knows_Person has a composite key, mapped with @Id on Person1Id and Person2Id and @IdClass(Person_knows_PersonKey.class); the key class is a separate file, given role JavaEntity because it is a class of the model and not an entity.",
    "The foreign keys are mapped as plain basic attributes (Person1Id, Person2Id, LocationCityId); no relationships are mapped, so the join is a theta join written in JPQL (FROM ... , ... WHERE f.Id = k.Person2Id), which gives the same rows as the source JOIN.",
    "The parameter personId is typed long rather than int, because the column Person.Id and the input Person.Id are BIGINT/long.",
    "The Java file is named LdbcIs3.java (the class is named after the source file), and the JPQL file is named ldbcIs3.jpql after the method ldbcIs3, following the literal rule MethodName.jpql.",
    "The JPQL text is kept inline in the Java method, identical to ldbcIs3.jpql; the projection returns Object[] rows in the order PersonId, FirstName, LastName, FriendshipCreationDate.",
    "The ORDER BY clause is kept as in the source: CreationDate DESC, then Id ASC.",
    "Explicit @Column names are given for every mapped field, and nullability follows the NOT NULL constraints of the tables; no length or precision attributes are written, since only reading is needed.",
    "No native SQL is used, so no SqlQuery file is produced."
  ]
}
```