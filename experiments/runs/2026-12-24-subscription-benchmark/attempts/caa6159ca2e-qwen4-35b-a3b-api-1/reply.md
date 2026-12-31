FILE: Person.java | JavaEntity

```java
package Shop;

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

FILE: Person_knows_PersonPK.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * Composite primary key of {@code Person_knows_Person} ({@code Person1Id}, {@code Person2Id}).
 * Plain JPA identifier class (used with {@code @IdClass}); it is not itself a mapped class.
 */
public class Person_knows_PersonPK implements Serializable {

    private static final long serialVersionUID = 1L;

    private long Person1Id;

    private long Person2Id;

    public Person_knows_PersonPK() {
    }

    public Person_knows_PersonPK(long Person1Id, long Person2Id) {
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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof Person_knows_PersonPK)) {
            return false;
        }
        Person_knows_PersonPK o = (Person_knows_PersonPK) other;
        return this.Person1Id == o.Person1Id && this.Person2Id == o.Person2Id;
    }

    @Override
    public int hashCode() {
        return Objects.hash(Person1Id, Person2Id);
    }
}
```

FILE: Person_knows_Person.java | JavaEntity

```java
package Shop;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_PersonPK.class)
public class Person_knows_Person {

    @Id
    @Column(name = "Person1Id")
    private long Person1Id;

    @Id
    @Column(name = "Person2Id")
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

FILE: LdbcIs3.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIs3 {

    private static final String JPQL =
        "SELECT p.Id, p.FirstName, p.LastName, k.CreationDate "
        + "FROM Person_knows_Person k, Person p "
        + "WHERE p.Id = k.Person2Id AND k.Person1Id = :personId "
        + "ORDER BY k.CreationDate DESC, p.Id ASC";

    public static Query ldbcIs3(EntityManager em, long personId) {
        Query query = em.createQuery(JPQL);
        query.setParameter("personId", personId);
        return query;
    }
}
```

FILE: LdbcIs3.jpql | JpqlQuery

```jpql
SELECT p.Id, p.FirstName, p.LastName, k.CreationDate FROM Person_knows_Person k, Person p WHERE p.Id = k.Person2Id AND k.Person1Id = :personId ORDER BY k.CreationDate DESC, p.Id ASC
```

REPORT:

```json
{
  "model": "Claude Opus 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input has a C# namespace (LdbcSnb) but the required package is Shop, so every file uses package Shop;.",
    "The placeholder {{schema}} is written literally in @Table(schema = ...) and will be substituted before compilation, as instructed.",
    "CLR DateOnly is mapped to java.time.LocalDate and CLR DateTime to java.time.LocalDateTime; EclipseLink's built-in java.time support reads/writes DATE and DATETIME2 columns.",
    "Property names are kept exactly as in the input (Id, FirstName, ..., Person1Id, Person2Id, CreationDate) as private fields with public getters/setters (getId/setId for Id, etc.); access is field access because @Id is on the field, which works with eclipselink.weaving=false.",
    "Person_knows_Person has the composite primary key (Person1Id, Person2Id), so Jakarta Persistence requires an identifier class: a separate top-level public class Person_knows_PersonPK.java holds it (implements Serializable, no-arg constructor, matching field names, equals/hashCode) and is referenced with @IdClass. It carries no JPA annotation, so it is not one of the @Entity/@Embeddable/@MappedSuperclass/@Converter classes the persistence unit is built from; it is kept in the same package and compiled with the entities. This adds one file beyond the input, which JPA requires.",
    "The input declares no navigation properties or associations, so the join is written as a JPQL theta-style join (two FROM range variables with the join predicate in the WHERE clause), which EclipseLink translates to the same inner join over {{schema}}.Person and {{schema}}.Person_knows_Person and returns the same rows; no @ManyToOne mappings were added.",
    "The query is a projection, so it returns the raw jakarta.persistence.Query from em.createQuery(jpql); rows come back as Object[] in the select order PersonId, FirstName, LastName, FriendshipCreationDate. The JPQL text is identical in LdbcIs3.java and LdbcIs3.jpql.",
    "The parameter personId is declared as long (the source column Person1Id is BIGINT); it is bound with setParameter, not concatenated.",
    "No native SQL was used, so no .sql file is supplied; no persistence.xml, DDL or session configuration is emitted.",
    "The row order is preserved (ORDER BY k.CreationDate DESC, p.Id ASC) although the caller states order is not compared."
  ]
}
```