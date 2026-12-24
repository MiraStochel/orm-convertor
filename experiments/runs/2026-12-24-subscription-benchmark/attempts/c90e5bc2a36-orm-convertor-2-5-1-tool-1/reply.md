FILE: Forum.java | JavaEntity
```java
package LdbcSnb;

import java.time.LocalDateTime;

public class Forum {

    private Long Id;

    private String Title = "";

    private LocalDateTime CreationDate;

    private Long ModeratorPersonId;

    public Long getId() {
        return Id;
    }

    public void setId(Long value) {
        this.Id = value;
    }

    public String getTitle() {
        return Title;
    }

    public void setTitle(String value) {
        this.Title = value;
    }

    public LocalDateTime getCreationDate() {
        return CreationDate;
    }

    public void setCreationDate(LocalDateTime value) {
        this.CreationDate = value;
    }

    public Long getModeratorPersonId() {
        return ModeratorPersonId;
    }

    public void setModeratorPersonId(Long value) {
        this.ModeratorPersonId = value;
    }
}
```

FILE: Forum.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.ForumMapper">
    <resultMap id="Forum" type="LdbcSnb.Forum" autoMapping="false">
        <id column="Id" property="Id" jdbcType="BIGINT" />
        <result column="Title" property="Title" jdbcType="NVARCHAR" />
        <result column="CreationDate" property="CreationDate" jdbcType="TIMESTAMP" />
        <result column="ModeratorPersonId" property="ModeratorPersonId" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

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

FILE: LdbcBi3Mapper.java | JavaQuery
```java
package LdbcSnb;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface LdbcBi3Mapper {
List<Map<String, Object>> ldbcBi3(@Param("country") String country, @Param("tagClass") String tagClass);
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="LdbcSnb.LdbcBi3Mapper">
    <select id="ldbcBi3" resultType="map">
        SELECT TOP (20) f.Id AS ForumId, f.Title AS ForumTitle, f.CreationDate AS ForumCreationDate, f.ModeratorPersonId AS PersonId, COUNT(DISTINCT m.Id) AS MessageCount
        FROM {{schema}}.Place AS co
        INNER JOIN {{schema}}.Place ci ON ci.PartOfPlaceId = co.Id
        INNER JOIN {{schema}}.Person p ON p.LocationCityId = ci.Id
        INNER JOIN {{schema}}.Forum f ON f.ModeratorPersonId = p.Id
        INNER JOIN {{schema}}.Message m ON m.ContainerForumId = f.Id
        INNER JOIN {{schema}}.Message_hasTag_Tag mt ON mt.MessageId = m.Id
        INNER JOIN {{schema}}.Tag t ON t.Id = mt.TagId
        INNER JOIN {{schema}}.TagClass tc ON tc.Id = t.TypeTagClassId
        WHERE co.Name = #{country} AND tc.Name = #{tagClass}
        GROUP BY f.Id, f.Title, f.CreationDate, f.ModeratorPersonId
        ORDER BY MessageCount DESC, f.Id ASC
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
    "Supplied (Forum.Id): Database type BigInt supplied by the database catalog from '{{schema}}.Forum'.",
    "Supplied (Forum.Title): Database type VarChar supplied by the database catalog from '{{schema}}.Forum'.",
    "Supplied (Forum.CreationDate): Database type Timestamp supplied by the database catalog from '{{schema}}.Forum'.",
    "Supplied (Forum.ModeratorPersonId): Database type BigInt supplied by the database catalog from '{{schema}}.Forum'.",
    "Supplied (Forum): Primary key (Id) supplied by the database catalog from '{{schema}}.Forum'.",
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
    "Loss (Forum.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Message.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Message_hasTag_Tag.MessageId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Message_hasTag_Tag.TagId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Person.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Place.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (Tag.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (TagClass.Id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output."
  ]
}
```
