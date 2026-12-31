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
import java.time.LocalDateTime;

@Entity
@IdClass(Person_knows_PersonId.class)
@Table(name = "Person_knows_Person", schema = "{{schema}}")
public class Person_knows_Person {

    @Id
    @Column(name = "Person1Id", nullable = false)
    private long Person1Id;

    @Id
    @Column(name = "Person2Id", nullable = false)
    private long Person2Id;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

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

FILE: Person_knows_PersonId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Person_knows_PersonId implements Serializable {

    private static final long serialVersionUID = 1L;

    public long Person1Id;
    public long Person2Id;

    public Person_knows_PersonId() {
    }

    public Person_knows_PersonId(long Person1Id, long Person2Id) {
        this.Person1Id = Person1Id;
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
        return Person1Id == that.Person1Id && Person2Id == that.Person2Id;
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

    public static Query ldbcIs3(EntityManager em, int personId) {
        Query query = em.createQuery(
                "SELECT f.Id, f.FirstName, f.LastName, k.CreationDate " +
                "FROM Person_knows_Person k, Person f " +
                "WHERE f.Id = k.Person2Id AND k.Person1Id = :personId " +
                "ORDER BY k.CreationDate DESC, f.Id ASC");
        query.setParameter("personId", (long) personId);
        return query;
    }
}
```

FILE: ldbcIs3.jpql | JpqlQuery
```jpql
SELECT f.Id, f.FirstName, f.LastName, k.CreationDate FROM Person_knows_Person k, Person f WHERE f.Id = k.Person2Id AND k.Person1Id = :personId ORDER BY k.CreationDate DESC, f.Id ASC
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package is LdbcSnb, taken from the input namespace; the occurrence of Shop in the instructions was interpreted as illustrative.",
    "The query class is LdbcIs3, preserving the input query file name, while its static method is ldbcIs3 as specified by the caller.",
    "The personId argument is declared as int as specified by the caller and is bound as long to match the BIGINT key field.",
    "LocalDate and LocalDateTime are used for SQL DATE and DATETIME2 values respectively.",
    "A separate serializable IdClass named Person_knows_PersonId is used for the composite key so that the original Person1Id and Person2Id property names remain available in JPQL.",
    "The schema placeholder is written literally as {{schema}} in every table mapping.",
    "JPQL is used instead of native SQL; no SQL query file is needed."
  ]
}
```