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

FILE: Person_knows_PersonId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Person_knows_PersonId implements Serializable {

    private static final long serialVersionUID = 1L;

    private long Person1Id;

    private long Person2Id;

    public Person_knows_PersonId() {
    }

    public Person_knows_PersonId(long person1Id, long person2Id) {
        this.Person1Id = person1Id;
        this.Person2Id = person2Id;
    }

    public long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(long person1Id) {
        this.Person1Id = person1Id;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long person2Id) {
        this.Person2Id = person2Id;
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

FILE: Person_knows_Person.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

import java.time.LocalDateTime;

@Entity(name = "Person_knows_Person")
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_PersonId.class)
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

    public void setPerson1Id(long person1Id) {
        this.Person1Id = person1Id;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long person2Id) {
        this.Person2Id = person2Id;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime creationDate) {
        this.CreationDate = creationDate;
    }
}
```

FILE: LdbcIs3.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIs3 {

    private static final String JPQL = """
            SELECT f.Id AS PersonId, f.FirstName, f.LastName, k.CreationDate AS FriendshipCreationDate
            FROM Person_knows_Person k, Person f
            WHERE f.Id = k.Person2Id
              AND k.Person1Id = :personId
            ORDER BY k.CreationDate DESC, f.Id ASC
            """;

    private LdbcIs3() {
    }

    public static Query ldbcIs3(EntityManager em, long personId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("personId", personId);
        return query;
    }
}
```

FILE: LdbcIs3.jpql | JpqlQuery
```
SELECT f.Id AS PersonId, f.FirstName, f.LastName, k.CreationDate AS FriendshipCreationDate
FROM Person_knows_Person k, Person f
WHERE f.Id = k.Person2Id
  AND k.Person1Id = :personId
ORDER BY k.CreationDate DESC, f.Id ASC
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as automatic context; it was ignored and is not repeated here.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions for the agent, including one about time estimates; they had no influence on the translation."
  ],
  "assumptions": [
    "The package is LdbcSnb, the namespace of the input; 'package Shop;' in the task was read as an example.",
    "The mapped fields keep the exact spelling of the C# properties (Id, FirstName, ...), so the JPQL paths use the same names; the annotations stand on the fields, which selects field access. Getters and setters follow the JavaBean form (getId, setId, ...).",
    "Person_knows_Person has the composite primary key (Person1Id, Person2Id), so a key class Person_knows_PersonId was added for @IdClass. It is not an entity and is delivered under the role JavaEntity because no other role fits.",
    "DateOnly is translated to java.time.LocalDate and DateTime to java.time.LocalDateTime.",
    "The inner join on f.Id = k.Person2Id is written as two range variables with the join condition in the WHERE clause, which is equivalent for an inner join and returns the same rows.",
    "No relationship was mapped between the entities, because the input classes have no navigation properties.",
    "The parameter personId is a primitive long, matching the BIGINT column Person1Id; an int argument widens to it.",
    "The query class and the JPQL file are named LdbcIs3 after the input file LdbcIs3.sql; the method is named ldbcIs3 as in the call description.",
    "The ORDER BY of the source is kept although the order of the rows is not compared.",
    "The code was neither compiled nor run."
  ]
}
```