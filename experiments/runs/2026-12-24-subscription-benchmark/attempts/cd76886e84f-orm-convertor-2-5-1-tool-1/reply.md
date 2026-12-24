FILE: Message.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Message {

    private Long Id;

    private LocalDateTime CreationDate;

    private String LocationIp = "";

    private String BrowserUsed = "";

    private String Content;

    private String ImageFile;

    private int Length;

    private long CreatorPersonId;

    private long LocationCountryId;

    private Long ParentMessageId;

    private long RootPostId;

    private long ContainerForumId;

    private String RootPostLanguage;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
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

FILE: Message.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.MessageMapper">
    <resultMap id="Message" type="LdbcSnb.Message" autoMapping="false">
        <id column="Id" property="Id" jdbcType="BIGINT" />
        <result column="CreationDate" property="CreationDate" jdbcType="TIMESTAMP" />
        <result column="LocationIp" property="LocationIp" jdbcType="VARCHAR" />
        <result column="BrowserUsed" property="BrowserUsed" jdbcType="VARCHAR" />
        <result column="Content" property="Content" jdbcType="NVARCHAR" />
        <result column="ImageFile" property="ImageFile" jdbcType="VARCHAR" />
        <result column="Length" property="Length" jdbcType="INTEGER" />
        <result column="CreatorPersonId" property="CreatorPersonId" jdbcType="BIGINT" />
        <result column="LocationCountryId" property="LocationCountryId" jdbcType="BIGINT" />
        <result column="ParentMessageId" property="ParentMessageId" jdbcType="BIGINT" />
        <result column="RootPostId" property="RootPostId" jdbcType="BIGINT" />
        <result column="ContainerForumId" property="ContainerForumId" jdbcType="BIGINT" />
        <result column="RootPostLanguage" property="RootPostLanguage" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: Message_hasTag_Tag.java | JavaEntity
```java
package LdbcSnb;

public class Message_hasTag_Tag {

    private Long MessageId;

    private Long TagId;

    public Long getMessageId() {
        return MessageId;
    }

    public void setMessageId(Long value) {
        this.MessageId = value;
    }

    public Long getTagId() {
        return TagId;
    }

    public void setTagId(Long value) {
        this.TagId = value;
    }
}
```

FILE: Message_hasTag_Tag.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.Message_hasTag_TagMapper">
    <resultMap id="Message_hasTag_Tag" type="LdbcSnb.Message_hasTag_Tag" autoMapping="false">
        <id column="MessageId" property="MessageId" jdbcType="BIGINT" />
        <id column="TagId" property="TagId" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: Person.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDate;
import java.time.LocalDateTime;

public class Person {

    private Long Id;

    private String FirstName = "";

    private String LastName = "";

    private String Gender = "";

    private LocalDate Birthday;

    private LocalDateTime CreationDate;

    private String LocationIp = "";

    private String BrowserUsed = "";

    private long LocationCityId;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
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

FILE: Person.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.PersonMapper">
    <resultMap id="Person" type="LdbcSnb.Person" autoMapping="false">
        <id column="Id" property="Id" jdbcType="BIGINT" />
        <result column="FirstName" property="FirstName" jdbcType="NVARCHAR" />
        <result column="LastName" property="LastName" jdbcType="NVARCHAR" />
        <result column="Gender" property="Gender" jdbcType="VARCHAR" />
        <result column="Birthday" property="Birthday" jdbcType="DATE" />
        <result column="CreationDate" property="CreationDate" jdbcType="TIMESTAMP" />
        <result column="LocationIp" property="LocationIp" jdbcType="VARCHAR" />
        <result column="BrowserUsed" property="BrowserUsed" jdbcType="VARCHAR" />
        <result column="LocationCityId" property="LocationCityId" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: Person_knows_Person.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Person_knows_Person {

    private Long Person1Id;

    private Long Person2Id;

    private LocalDateTime CreationDate;

    public Long getPerson1Id() {
        return Person1Id;
    }

    public void setPerson1Id(Long value) {
        this.Person1Id = value;
    }

    public Long getPerson2Id() {
        return Person2Id;
    }

    public void setPerson2Id(Long value) {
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

FILE: Person_knows_Person.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.Person_knows_PersonMapper">
    <resultMap id="Person_knows_Person" type="LdbcSnb.Person_knows_Person" autoMapping="false">
        <id column="Person1Id" property="Person1Id" jdbcType="BIGINT" />
        <id column="Person2Id" property="Person2Id" jdbcType="BIGINT" />
        <result column="CreationDate" property="CreationDate" jdbcType="TIMESTAMP" />
    </resultMap>
</mapper>
```

FILE: Place.java | JavaEntity
```java
package LdbcSnb;

public class Place {

    private Long Id;

    private String Name = "";

    private String Url = "";

    private String Type = "";

    private Long PartOfPlaceId;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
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

    public String getType() {
        return Type;
    }

    public void setType(String value) {
        this.Type = value;
    }

    public Long getPartOfPlaceId() {
        return PartOfPlaceId;
    }

    public void setPartOfPlaceId(Long value) {
        this.PartOfPlaceId = value;
    }
}
```

FILE: Place.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.PlaceMapper">
    <resultMap id="Place" type="LdbcSnb.Place" autoMapping="false">
        <id column="Id" property="Id" jdbcType="BIGINT" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="Url" property="Url" jdbcType="NVARCHAR" />
        <result column="Type" property="Type" jdbcType="VARCHAR" />
        <result column="PartOfPlaceId" property="PartOfPlaceId" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: Tag.java | JavaEntity
```java
package LdbcSnb;

public class Tag {

    private Long Id;

    private String Name = "";

    private String Url = "";

    private long TypeTagClassId;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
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

FILE: Tag.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.TagMapper">
    <resultMap id="Tag" type="LdbcSnb.Tag" autoMapping="false">
        <id column="Id" property="Id" jdbcType="BIGINT" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="Url" property="Url" jdbcType="NVARCHAR" />
        <result column="TypeTagClassId" property="TypeTagClassId" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: TagClass.java | JavaEntity
```java
package LdbcSnb;

public class TagClass {

    private Long Id;

    private String Name = "";

    private String Url = "";

    private Long SubclassOfTagClassId;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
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

    public Long getSubclassOfTagClassId() {
        return SubclassOfTagClassId;
    }

    public void setSubclassOfTagClassId(Long value) {
        this.SubclassOfTagClassId = value;
    }
}
```

FILE: TagClass.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.TagClassMapper">
    <resultMap id="TagClass" type="LdbcSnb.TagClass" autoMapping="false">
        <id column="Id" property="Id" jdbcType="BIGINT" />
        <result column="Name" property="Name" jdbcType="NVARCHAR" />
        <result column="Url" property="Url" jdbcType="NVARCHAR" />
        <result column="SubclassOfTagClassId" property="SubclassOfTagClassId" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: LdbcBi10Mapper.java | JavaQuery
```java
package LdbcSnb;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface LdbcBi10Mapper {
List<Map<String, Object>> ldbcBi10(@Param("country") String country, @Param("personId") long personId, @Param("tagClass") String tagClass);
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcBi10Mapper">
    <select id="ldbcBi10" resultType="map">
        SELECT TOP (100) e.Id AS ExpertCandidatePersonId, t.Name AS TagName, COUNT(DISTINCT m.Id) AS MessageCount
        FROM {{schema}}.Person AS e
        INNER JOIN {{schema}}.Place ci ON ci.Id = e.LocationCityId
        INNER JOIN {{schema}}.Place co ON co.Id = ci.PartOfPlaceId
        INNER JOIN {{schema}}.Message m ON m.CreatorPersonId = e.Id
        INNER JOIN {{schema}}.Message_hasTag_Tag mt ON mt.MessageId = m.Id
        INNER JOIN {{schema}}.Tag t ON t.Id = mt.TagId
        WHERE co.Name = #{country} AND e.Id &lt;&gt; #{personId} AND (e.Id IN (SELECT k3.Person2Id FROM {{schema}}.Person_knows_Person AS k1 INNER JOIN {{schema}}.Person_knows_Person k2 ON k2.Person1Id = k1.Person2Id INNER JOIN {{schema}}.Person_knows_Person k3 ON k3.Person1Id = k2.Person2Id WHERE k1.Person1Id = #{personId}) OR e.Id IN (SELECT k4.Person2Id FROM {{schema}}.Person_knows_Person AS k1 INNER JOIN {{schema}}.Person_knows_Person k2 ON k2.Person1Id = k1.Person2Id INNER JOIN {{schema}}.Person_knows_Person k3 ON k3.Person1Id = k2.Person2Id INNER JOIN {{schema}}.Person_knows_Person k4 ON k4.Person1Id = k3.Person2Id WHERE k1.Person1Id = #{personId})) AND NOT (e.Id IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = #{personId})) AND NOT (e.Id IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k1 INNER JOIN {{schema}}.Person_knows_Person k2 ON k2.Person1Id = k1.Person2Id WHERE k1.Person1Id = #{personId})) AND EXISTS (SELECT ct.TagId FROM {{schema}}.Message_hasTag_Tag AS ct INNER JOIN {{schema}}.Tag ctt ON ctt.Id = ct.TagId INNER JOIN {{schema}}.TagClass tc ON tc.Id = ctt.TypeTagClassId WHERE ct.MessageId = m.Id AND tc.Name = #{tagClass})
        GROUP BY e.Id, t.Name
        ORDER BY MessageCount DESC, t.Name ASC, e.Id ASC
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (Message.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Content): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ImageFile): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.Length): Database type Integer supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.CreatorPersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.LocationCountryId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ParentMessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.ContainerForumId): Database type BigInt supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message.RootPostLanguage): Database type VarChar supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message): Primary key (Id) supplied by the database catalog from '{{schema}}.Message'.",
    "Supplied (Message_hasTag_Tag.MessageId): Database type BigInt supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag.TagId): Database type BigInt supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Message_hasTag_Tag): Primary key (MessageId, TagId) supplied by the database catalog from '{{schema}}.Message_hasTag_Tag'.",
    "Supplied (Person.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.FirstName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LastName): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Gender): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.Birthday): Database type Date supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationIp): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.BrowserUsed): Database type VarChar supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person.LocationCityId): Database type BigInt supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person): Primary key (Id) supplied by the database catalog from '{{schema}}.Person'.",
    "Supplied (Person_knows_Person.Person1Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.Person2Id): Database type BigInt supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Person_knows_Person): Primary key (Person1Id, Person2Id) supplied by the database catalog from '{{schema}}.Person_knows_Person'.",
    "Supplied (Place.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Url): Database type VarChar supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.Type): Database type VarChar supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place.PartOfPlaceId): Database type BigInt supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Place): Primary key (Id) supplied by the database catalog from '{{schema}}.Place'.",
    "Supplied (Tag.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.Url): Database type VarChar supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag.TypeTagClassId): Database type BigInt supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (Tag): Primary key (Id) supplied by the database catalog from '{{schema}}.Tag'.",
    "Supplied (TagClass.Id): Database type BigInt supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Name): Database type VarChar supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.Url): Database type VarChar supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass.SubclassOfTagClassId): Database type BigInt supplied by the database catalog from '{{schema}}.TagClass'.",
    "Supplied (TagClass): Primary key (Id) supplied by the database catalog from '{{schema}}.TagClass'.",
    "Loss (Message.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Message_hasTag_Tag.MessageId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Message_hasTag_Tag.TagId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Person.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Person_knows_Person.Person1Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Person_knows_Person.Person2Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Place.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (TagClass.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output."
  ]
}
```
