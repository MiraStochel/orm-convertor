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

    public void setId(long value) {
        this.Id = value;
    }

    public String getFirstName() {
        return FirstName;
    }

    public void setFirstName(String value) {
        this.FirstName = value;
    }

    public String getLastName() {
        return LastName;
    }

    public void setLastName(String value) {
        this.LastName = value;
    }

    public String getGender() {
        return Gender;
    }

    public void setGender(String value) {
        this.Gender = value;
    }

    public LocalDate getBirthday() {
        return Birthday;
    }

    public void setBirthday(LocalDate value) {
        this.Birthday = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public String getLocationIp() {
        return LocationIp;
    }

    public void setLocationIp(String value) {
        this.LocationIp = value;
    }

    public String getBrowserUsed() {
        return BrowserUsed;
    }

    public void setBrowserUsed(String value) {
        this.BrowserUsed = value;
    }

    public long getLocationCityId() {
        return LocationCityId;
    }

    public void setLocationCityId(long value) {
        this.LocationCityId = value;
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

    public void setPerson1Id(long value) {
        this.Person1Id = value;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long value) {
        this.Person2Id = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }
}
```

FILE: Person_knows_PersonKey.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Person_knows_PersonKey implements Serializable {

    public long Person1Id;

    public long Person2Id;

    public Person_knows_PersonKey() {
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
        String jpql = "SELECT f.Id, f.FirstName, f.LastName, k.CreationDate FROM Person_knows_Person k JOIN Person f ON f.Id = k.Person2Id WHERE k.Person1Id = :personId ORDER BY k.CreationDate DESC, f.Id ASC";
        return em.createQuery(jpql).setParameter("personId", personId);
    }
}
```

FILE: ldbcIs3.jpql | JpqlQuery
```text
SELECT f.Id, f.FirstName, f.LastName, k.CreationDate FROM Person_knows_Person k JOIN Person f ON f.Id = k.Person2Id WHERE k.Person1Id = :personId ORDER BY k.CreationDate DESC, f.Id ASC
```

REPORT:
```json
{
  "model": "Claude, Anthropic (specific version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is LdbcSnb, taken from the namespace of the input C# files.",
    "The personId parameter is declared as long, not int, because the key column is BIGINT; a caller passing an int or Integer still binds correctly.",
    "The source query is translated to JPQL, so no SqlQuery file is needed; the JPQL is written inline in the Java method and repeated in ldbcIs3.jpql.",
    "The JPQL text has no AS aliases in the select list, because JPQL projections are identified by position and the caller reads rows by position.",
    "The join uses the JPA 2.1 entity join form with an ON condition, since the two entities have no mapped relationship.",
    "Person_knows_Person uses @IdClass with the key class Person_knows_PersonKey. The key class uses public fields named exactly like the entity's id attributes, as the JPA IdClass rules require.",
    "Person_knows_PersonKey is not annotated and is not listed in the persistence unit; EclipseLink loads it through the @IdClass reference.",
    "No relationships (@ManyToOne or @OneToMany) are mapped, because the input has no navigation properties and the query does not need them.",
    "Entity names default to the unqualified class names, Person and Person_knows_Person, which the JPQL uses.",
    "Property names keep the input's capitalization (Id, FirstName, Person1Id, and so on); the getters and setters follow the Java getter/setter naming pattern.",
    "DateOnly maps to java.time.LocalDate (DATE), and DateTime maps to java.time.LocalDateTime (DATETIME2(3)), which EclipseLink 5.0 with Jakarta Persistence 3.2 supports directly.",
    "Id columns are not generated (no @GeneratedValue), because the table definition has no identity and the input writes ids itself.",
    "The length attributes on @Column only document the SQL Server column sizes; they have no effect on the queries.",
    "The entity files use {{schema}} in the @Table annotations, as the instructions require; no other schema is written."
  ]
}
```