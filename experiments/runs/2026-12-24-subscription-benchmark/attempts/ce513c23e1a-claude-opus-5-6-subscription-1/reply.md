FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Message", schema = "{{schema}}")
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
    @Column(name = "Content", length = 2000)
    private String Content;

    @Column(name = "ImageFile", length = 256)
    private String ImageFile;

    @Column(name = "Length", nullable = false)
    private int Length;

    @Column(name = "CreatorPersonId", nullable = false)
    private long CreatorPersonId;

    @Column(name = "LocationCountryId", nullable = false)
    private long LocationCountryId;

    @Column(name = "ParentMessageId")
    private Long ParentMessageId;

    @Column(name = "RootPostId", nullable = false)
    private long RootPostId;

    @Column(name = "ContainerForumId", nullable = false)
    private long ContainerForumId;

    @Column(name = "RootPostLanguage", length = 40)
    private String RootPostLanguage;

    public Message() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long value) {
        this.Id = value;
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

    public String getContent() {
        return Content;
    }

    public void setContent(String value) {
        this.Content = value;
    }

    public String getImageFile() {
        return ImageFile;
    }

    public void setImageFile(String value) {
        this.ImageFile = value;
    }

    public int getLength() {
        return Length;
    }

    public void setLength(int value) {
        this.Length = value;
    }

    public long getCreatorPersonId() {
        return CreatorPersonId;
    }

    public void setCreatorPersonId(long value) {
        this.CreatorPersonId = value;
    }

    public long getLocationCountryId() {
        return LocationCountryId;
    }

    public void setLocationCountryId(long value) {
        this.LocationCountryId = value;
    }

    public Long getParentMessageId() {
        return ParentMessageId;
    }

    public void setParentMessageId(Long value) {
        this.ParentMessageId = value;
    }

    public long getRootPostId() {
        return RootPostId;
    }

    public void setRootPostId(long value) {
        this.RootPostId = value;
    }

    public long getContainerForumId() {
        return ContainerForumId;
    }

    public void setContainerForumId(long value) {
        this.ContainerForumId = value;
    }

    public String getRootPostLanguage() {
        return RootPostLanguage;
    }

    public void setRootPostLanguage(String value) {
        this.RootPostLanguage = value;
    }
}
```

FILE: Message_hasTag_TagId.java | JavaEntity
```java
package LdbcSnb;

import java.io.Serializable;
import java.util.Objects;

public class Message_hasTag_TagId implements Serializable {

    private static final long serialVersionUID = 1L;

    private long MessageId;

    private long TagId;

    public Message_hasTag_TagId() {
    }

    public Message_hasTag_TagId(long messageId, long tagId) {
        this.MessageId = messageId;
        this.TagId = tagId;
    }

    public long getMessageId() {
        return MessageId;
    }

    public void setMessageId(long value) {
        this.MessageId = value;
    }

    public long getTagId() {
        return TagId;
    }

    public void setTagId(long value) {
        this.TagId = value;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof Message_hasTag_TagId)) {
            return false;
        }
        Message_hasTag_TagId other = (Message_hasTag_TagId) o;
        return MessageId == other.MessageId && TagId == other.TagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(MessageId, TagId);
    }
}
```

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "Message_hasTag_Tag", schema = "{{schema}}")
@IdClass(Message_hasTag_TagId.class)
public class Message_hasTag_Tag {

    @Id
    @Column(name = "MessageId", nullable = false)
    private long MessageId;

    @Id
    @Column(name = "TagId", nullable = false)
    private long TagId;

    public Message_hasTag_Tag() {
    }

    public long getMessageId() {
        return MessageId;
    }

    public void setMessageId(long value) {
        this.MessageId = value;
    }

    public long getTagId() {
        return TagId;
    }

    public void setTagId(long value) {
        this.TagId = value;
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

    public void setPerson1Id(long value) {
        this.Person1Id = value;
    }

    public long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(long value) {
        this.Person2Id = value;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof Person_knows_PersonId)) {
            return false;
        }
        Person_knows_PersonId other = (Person_knows_PersonId) o;
        return Person1Id == other.Person1Id && Person2Id == other.Person2Id;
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

@Entity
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

FILE: Tag.java | JavaEntity
```java
package LdbcSnb;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @Column(name = "Id", nullable = false)
    private long Id;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 256)
    private String Name = "";

    @Nationalized
    @Column(name = "Url", nullable = false, length = 256)
    private String Url = "";

    @Column(name = "TypeTagClassId", nullable = false)
    private long TypeTagClassId;

    public Tag() {
    }

    public long getId() {
        return Id;
    }

    public void setId(long value) {
        this.Id = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String value) {
        this.Url = value;
    }

    public long getTypeTagClassId() {
        return TypeTagClassId;
    }

    public void setTypeTagClassId(long value) {
        this.TypeTagClassId = value;
    }
}
```

FILE: LdbcIc6.java | JavaQuery
```java
package LdbcSnb;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class LdbcIc6 {

    public static Query ldbcIc6(EntityManager em, long personId, String tagName) {
        String jpql = """
                select ot.Name as OtherTagName, count(distinct m.Id) as PostCount
                from Message m
                join Message_hasTag_Tag mt on mt.MessageId = m.Id
                join Tag t on t.Id = mt.TagId
                join Message_hasTag_Tag mo on mo.MessageId = m.Id
                join Tag ot on ot.Id = mo.TagId
                where t.Name = :tagName
                  and ot.Id <> t.Id
                  and m.ParentMessageId is null
                  and m.CreatorPersonId <> :personId
                  and (m.CreatorPersonId in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)
                       or m.CreatorPersonId in (select k2.Person2Id from Person_knows_Person k1
                                                join Person_knows_Person k2 on k2.Person1Id = k1.Person2Id
                                                where k1.Person1Id = :personId))
                group by ot.Name
                order by PostCount desc, ot.Name asc
                limit 10
                """;
        return em.createQuery(jpql)
                .setParameter("personId", personId)
                .setParameter("tagName", tagName);
    }
}
```

FILE: LdbcIc6.jpql | JpqlQuery
```jpql
select ot.Name as OtherTagName, count(distinct m.Id) as PostCount
from Message m
join Message_hasTag_Tag mt on mt.MessageId = m.Id
join Tag t on t.Id = mt.TagId
join Message_hasTag_Tag mo on mo.MessageId = m.Id
join Tag ot on ot.Id = mo.TagId
where t.Name = :tagName
  and ot.Id <> t.Id
  and m.ParentMessageId is null
  and m.CreatorPersonId <> :personId
  and (m.CreatorPersonId in (select k1.Person2Id from Person_knows_Person k1 where k1.Person1Id = :personId)
       or m.CreatorPersonId in (select k2.Person2Id from Person_knows_Person k1
                                join Person_knows_Person k2 on k2.Person1Id = k1.Person2Id
                                where k1.Person1Id = :personId))
group by ot.Name
order by PostCount desc, ot.Name asc
limit 10
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Agent SDK / Claude Code) supplied a system prompt with general instructions, including a note on writing speed for time estimates and notes on handling downloaded files; not used for the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, model name, knowledge cutoff, current date); only the model name was used, for this report.",
    "The interface supplied the user's email address as automatic context; ignored."
  ],
  "assumptions": [
    "The namespace LdbcSnb is kept unchanged as the Java package name.",
    "The property names keep the PascalCase spelling of the input as Java field names. The annotations stand on the fields, so Hibernate uses field access and the attribute names in the query are Id, Name, MessageId and so on.",
    "The composite primary keys of Message_hasTag_Tag and Person_knows_Person are mapped with @IdClass. The two key classes Message_hasTag_TagId and Person_knows_PersonId are additions, delivered as separate files of role JavaEntity although they are not entities themselves.",
    "The foreign keys are mapped as plain scalar columns, as in the input, without associations; the query joins the entities with explicit on conditions.",
    "DATETIME2(3) / DateTime is mapped to java.time.LocalDateTime; nullable long? becomes Long, and non-nullable long and int stay primitive.",
    "NVARCHAR columns are marked with the Hibernate annotation @Nationalized; VARCHAR columns are plain strings.",
    "TOP (10) is written as the HQL clause 'limit 10', a Hibernate extension of JPQL, so that the .jpql text alone carries the row limit; setMaxResults is not called.",
    "PostCount is returned as Long, because count in Hibernate yields Long while COUNT in T-SQL yields INT; the values are the same.",
    "personId is declared as long, matching the BIGINT columns it is compared with; an int argument widens to it.",
    "The query class is named LdbcIc6 after the source file, its method ldbcIc6 after the call description, and the JPQL file LdbcIc6.jpql after the source file.",
    "The code was neither compiled nor run."
  ]
}
```