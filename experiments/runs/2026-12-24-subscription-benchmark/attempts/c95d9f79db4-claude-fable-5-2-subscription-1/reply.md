FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Message")
@Table(name = "Message", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Message {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Column(name = "CreationDate", nullable = false)
    private LocalDateTime CreationDate;

    @Column(name = "LocationIp", nullable = false, length = 40)
    private String LocationIp = "";

    @Column(name = "BrowserUsed", nullable = false, length = 40)
    private String BrowserUsed = "";

    @Nationalized
    @Column(name = "Content", nullable = true, length = 2000)
    private String Content;

    @Column(name = "ImageFile", nullable = true, length = 256)
    private String ImageFile;

    @Column(name = "Length", nullable = false)
    private int Length;

    @Column(name = "CreatorPersonId", nullable = false)
    private long CreatorPersonId;

    @Column(name = "LocationCountryId", nullable = false)
    private long LocationCountryId;

    @Column(name = "ParentMessageId", nullable = true)
    private Long ParentMessageId;

    @Column(name = "RootPostId", nullable = false)
    private long RootPostId;

    @Column(name = "ContainerForumId", nullable = false)
    private long ContainerForumId;

    @Column(name = "RootPostLanguage", nullable = true, length = 40)
    private String RootPostLanguage;

    public Message() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long Id) {
        this.Id = Id;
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

    public String getContent() {
        return Content;
    }

    public void setContent(String Content) {
        this.Content = Content;
    }

    public String getImageFile() {
        return ImageFile;
    }

    public void setImageFile(String ImageFile) {
        this.ImageFile = ImageFile;
    }

    public int getLength() {
        return Length;
    }

    public void setLength(int Length) {
        this.Length = Length;
    }

    public long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long CreatorPersonId) {
        this.CreatorPersonId = CreatorPersonId;
    }

    public long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(long LocationCountryId) {
        this.LocationCountryId = LocationCountryId;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long ParentMessageId) {
        this.ParentMessageId = ParentMessageId;
    }

    public long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(long RootPostId) {
        this.RootPostId = RootPostId;
    }

    public long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(long ContainerForumId) {
        this.ContainerForumId = ContainerForumId;
    }

    public String getRootPostLanguage() {
        return RootPostLanguage;
    }

    public void setRootPostLanguage(String RootPostLanguage) {
        this.RootPostLanguage = RootPostLanguage;
    }
}
```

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
import org.hibernate.annotations.Nationalized;

@Entity(name = "Person")
@Table(name = "Person", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class Person {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Nationalized
    @Column(name = "FirstName", nullable = false, length = 80)
    private String FirstName = "";

    @Nationalized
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;

@Entity(name = "Person_knows_Person")
@Table(name = "Person_knows_Person", schema = "{{schema}}")
@IdClass(Person_knows_Person.Person_knows_PersonId.class)
@Access(AccessType.FIELD)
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

    public static class Person_knows_PersonId implements Serializable {

        private static final long serialVersionUID = 1L;

        private long Person1Id;

        private long Person2Id;

        public Person_knows_PersonId() {
        }

        public Person_knows_PersonId(long Person1Id, long Person2Id) {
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
            if (!(other instanceof Person_knows_PersonId)) {
                return false;
            }
            Person_knows_PersonId that = (Person_knows_PersonId) other;
            return Person1Id == that.Person1Id && Person2Id == that.Person2Id;
        }

        @Override
        public int hashCode() {
            return 31 * Long.hashCode(Person1Id) + Long.hashCode(Person2Id);
        }
    }
}
```

FILE: LdbcIc2.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class LdbcIc2 {

    public static Query ldbcIc2(EntityManager em, long personId, LocalDateTime maxDate) {
        String jpql =
                "select f.Id as PersonId, f.FirstName as PersonFirstName, f.LastName as PersonLastName, "
                + "m.Id as MessageId, coalesce(m.Content, m.ImageFile) as MessageContent, "
                + "m.CreationDate as MessageCreationDate "
                + "from Person_knows_Person k "
                + "join Person f on f.Id = k.Person2Id "
                + "join Message m on m.CreatorPersonId = f.Id "
                + "where k.Person1Id = :personId and m.CreationDate < :maxDate "
                + "order by m.CreationDate desc, m.Id asc "
                + "fetch first 20 rows only";
        Query query = em.createQuery(jpql);
        query.setParameter("personId", personId);
        query.setParameter("maxDate", maxDate);
        return query;
    }
}
```

FILE: LdbcIc2.jpql | JpqlQuery
```jpql
select f.Id as PersonId, f.FirstName as PersonFirstName, f.LastName as PersonLastName, m.Id as MessageId, coalesce(m.Content, m.ImageFile) as MessageContent, m.CreationDate as MessageCreationDate from Person_knows_Person k join Person f on f.Id = k.Person2Id join Message m on m.CreatorPersonId = f.Id where k.Person1Id = :personId and m.CreationDate < :maxDate order by m.CreationDate desc, m.Id asc fetch first 20 rows only
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder from the interface that supplied the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "An environment description from the interface (working directory, operating system, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The package of all classes is LdbcSnb, the namespace of the input.",
    "The entities use field access and the fields keep the C# property names with their capital first letters (Id, FirstName, ...), so the HQL attribute names equal the input names; getters and setters are getX/setX.",
    "The composite primary key of Person_knows_Person is mapped with @IdClass, and the id class is a public static nested class (Person_knows_Person.Person_knows_PersonId) so that no extra file is needed.",
    "The input has only scalar foreign key properties, so no associations are mapped; the query joins the entities with HQL entity joins (join ... on ...).",
    "DATETIME2(3) is mapped to java.time.LocalDateTime, DATE to java.time.LocalDate, BIGINT NOT NULL to long, BIGINT NULL to Long, INT to int.",
    "NVARCHAR columns carry org.hibernate.annotations.Nationalized; VARCHAR columns are plain String.",
    "The method signature is ldbcIc2(EntityManager em, long personId, java.time.LocalDateTime maxDate): the caller's 'integer' is taken as a value assignable to long and its 'date and time' as a LocalDateTime.",
    "TOP (20) is written as 'fetch first 20 rows only' in the query text (a Hibernate HQL extension accepted by em.createQuery) rather than setMaxResults, so that the .jpql file holds the whole query.",
    "The query is a projection returned as Object[] in the order PersonId, PersonFirstName, PersonLastName, MessageId, MessageContent, MessageCreationDate; the select aliases of the source are kept.",
    "Dapper by default sends a .NET DateTime parameter as SQL Server datetime (rounded to 1/300 s), while Hibernate sends a LocalDateTime as datetime2. The translation compares with the exact value; it is assumed that maxDate is a value datetime does not round (for example whole seconds) or that the source binds it as datetime2, so both queries return the same rows.",
    "{{schema}} is written as the schema attribute of every @Table annotation and is replaced before compilation.",
    "No native SQL is used, so there is no SqlQuery file."
  ]
}
```