FILE: ADDRESS.java | JavaEntity
```java
package Fiben;

public class ADDRESS {

    private Long ADDRESSID;

    private Long ISINDEXTO;

    private Long POSTALADDRESS;

    private Long VIRTUALADDRESS;

    public Long getADDRESSID() {
        return ADDRESSID;
    }

    public void setADDRESSID(Long value) {
        this.ADDRESSID = value;
    }

    public Long getISINDEXTO() {
        return ISINDEXTO;
    }

    public void setISINDEXTO(Long value) {
        this.ISINDEXTO = value;
    }

    public Long getPOSTALADDRESS() {
        return POSTALADDRESS;
    }

    public void setPOSTALADDRESS(Long value) {
        this.POSTALADDRESS = value;
    }

    public Long getVIRTUALADDRESS() {
        return VIRTUALADDRESS;
    }

    public void setVIRTUALADDRESS(Long value) {
        this.VIRTUALADDRESS = value;
    }
}
```

FILE: ADDRESS.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.ADDRESSMapper">
    <resultMap id="ADDRESS" type="Fiben.ADDRESS" autoMapping="false">
        <id column="ADDRESSID" property="ADDRESSID" jdbcType="BIGINT" />
        <result column="ISINDEXTO" property="ISINDEXTO" jdbcType="BIGINT" />
        <result column="POSTALADDRESS" property="POSTALADDRESS" jdbcType="BIGINT" />
        <result column="VIRTUALADDRESS" property="VIRTUALADDRESS" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: AUTONOMOUSAGENT.java | JavaEntity
```java
package Fiben;

public class AUTONOMOUSAGENT {

    private Long AUTONOMOUSAGENTID;

    public Long getAUTONOMOUSAGENTID() {
        return AUTONOMOUSAGENTID;
    }

    public void setAUTONOMOUSAGENTID(Long value) {
        this.AUTONOMOUSAGENTID = value;
    }
}
```

FILE: AUTONOMOUSAGENT.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.AUTONOMOUSAGENTMapper">
    <resultMap id="AUTONOMOUSAGENT" type="Fiben.AUTONOMOUSAGENT" autoMapping="false">
        <id column="AUTONOMOUSAGENTID" property="AUTONOMOUSAGENTID" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: COUNTRY.java | JavaEntity
```java
package Fiben;

public class COUNTRY {

    private Long COUNTRYID;

    private String HASNAME;

    private String HASNUMERICCOUNTRYCODE;

    public Long getCOUNTRYID() {
        return COUNTRYID;
    }

    public void setCOUNTRYID(Long value) {
        this.COUNTRYID = value;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String value) {
        this.HASNAME = value;
    }

    public String getHASNUMERICCOUNTRYCODE() {
        return HASNUMERICCOUNTRYCODE;
    }

    public void setHASNUMERICCOUNTRYCODE(String value) {
        this.HASNUMERICCOUNTRYCODE = value;
    }
}
```

FILE: COUNTRY.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.COUNTRYMapper">
    <resultMap id="COUNTRY" type="Fiben.COUNTRY" autoMapping="false">
        <id column="COUNTRYID" property="COUNTRYID" jdbcType="BIGINT" />
        <result column="HASNAME" property="HASNAME" jdbcType="NVARCHAR" />
        <result column="HASNUMERICCOUNTRYCODE" property="HASNUMERICCOUNTRYCODE" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: PERSON.java | JavaEntity
```java
package Fiben;

import java.time.LocalDateTime;

public class PERSON {

    private Long PERSONID;

    private Long HASPLACEOFBIRTH;

    private Long HASCITIZENSHIP;

    private String HASGENDER;

    private LocalDateTime HASDATEOFBIRTH;

    private String HASPERSONNAME;

    private String HASLASTNAME;

    private String HASFIRSTNAME;

    private String HASMIDDLENAMEORINITIAL;

    public Long getPERSONID() {
        return PERSONID;
    }

    public void setPERSONID(Long value) {
        this.PERSONID = value;
    }

    public Long getHASPLACEOFBIRTH() {
        return HASPLACEOFBIRTH;
    }

    public void setHASPLACEOFBIRTH(Long value) {
        this.HASPLACEOFBIRTH = value;
    }

    public Long getHASCITIZENSHIP() {
        return HASCITIZENSHIP;
    }

    public void setHASCITIZENSHIP(Long value) {
        this.HASCITIZENSHIP = value;
    }

    public String getHASGENDER() {
        return HASGENDER;
    }

    public void setHASGENDER(String value) {
        this.HASGENDER = value;
    }

    public LocalDateTime getHASDATEOFBIRTH() {
        return HASDATEOFBIRTH;
    }

    public void setHASDATEOFBIRTH(LocalDateTime value) {
        this.HASDATEOFBIRTH = value;
    }

    public String getHASPERSONNAME() {
        return HASPERSONNAME;
    }

    public void setHASPERSONNAME(String value) {
        this.HASPERSONNAME = value;
    }

    public String getHASLASTNAME() {
        return HASLASTNAME;
    }

    public void setHASLASTNAME(String value) {
        this.HASLASTNAME = value;
    }

    public String getHASFIRSTNAME() {
        return HASFIRSTNAME;
    }

    public void setHASFIRSTNAME(String value) {
        this.HASFIRSTNAME = value;
    }

    public String getHASMIDDLENAMEORINITIAL() {
        return HASMIDDLENAMEORINITIAL;
    }

    public void setHASMIDDLENAMEORINITIAL(String value) {
        this.HASMIDDLENAMEORINITIAL = value;
    }
}
```

FILE: PERSON.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.PERSONMapper">
    <resultMap id="PERSON" type="Fiben.PERSON" autoMapping="false">
        <id column="PERSONID" property="PERSONID" jdbcType="BIGINT" />
        <result column="HASPLACEOFBIRTH" property="HASPLACEOFBIRTH" jdbcType="BIGINT" />
        <result column="HASCITIZENSHIP" property="HASCITIZENSHIP" jdbcType="BIGINT" />
        <result column="HASGENDER" property="HASGENDER" jdbcType="NVARCHAR" />
        <result column="HASDATEOFBIRTH" property="HASDATEOFBIRTH" jdbcType="TIMESTAMP" />
        <result column="HASPERSONNAME" property="HASPERSONNAME" jdbcType="NVARCHAR" />
        <result column="HASLASTNAME" property="HASLASTNAME" jdbcType="NVARCHAR" />
        <result column="HASFIRSTNAME" property="HASFIRSTNAME" jdbcType="NVARCHAR" />
        <result column="HASMIDDLENAMEORINITIAL" property="HASMIDDLENAMEORINITIAL" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: POSTALADDRESS.java | JavaEntity
```java
package Fiben;

public class POSTALADDRESS {

    private Long POSTALADDRESSID;

    private Long HASCOUNTRY;

    private String HASADDRESSLINE1;

    private String HASADDRESSLINE2;

    private String HASCITY;

    private String HASPOSTALCODE;

    private String HASSTATE;

    public Long getPOSTALADDRESSID() {
        return POSTALADDRESSID;
    }

    public void setPOSTALADDRESSID(Long value) {
        this.POSTALADDRESSID = value;
    }

    public Long getHASCOUNTRY() {
        return HASCOUNTRY;
    }

    public void setHASCOUNTRY(Long value) {
        this.HASCOUNTRY = value;
    }

    public String getHASADDRESSLINE1() {
        return HASADDRESSLINE1;
    }

    public void setHASADDRESSLINE1(String value) {
        this.HASADDRESSLINE1 = value;
    }

    public String getHASADDRESSLINE2() {
        return HASADDRESSLINE2;
    }

    public void setHASADDRESSLINE2(String value) {
        this.HASADDRESSLINE2 = value;
    }

    public String getHASCITY() {
        return HASCITY;
    }

    public void setHASCITY(String value) {
        this.HASCITY = value;
    }

    public String getHASPOSTALCODE() {
        return HASPOSTALCODE;
    }

    public void setHASPOSTALCODE(String value) {
        this.HASPOSTALCODE = value;
    }

    public String getHASSTATE() {
        return HASSTATE;
    }

    public void setHASSTATE(String value) {
        this.HASSTATE = value;
    }
}
```

FILE: POSTALADDRESS.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.POSTALADDRESSMapper">
    <resultMap id="POSTALADDRESS" type="Fiben.POSTALADDRESS" autoMapping="false">
        <id column="POSTALADDRESSID" property="POSTALADDRESSID" jdbcType="BIGINT" />
        <result column="HASCOUNTRY" property="HASCOUNTRY" jdbcType="BIGINT" />
        <result column="HASADDRESSLINE1" property="HASADDRESSLINE1" jdbcType="NVARCHAR" />
        <result column="HASADDRESSLINE2" property="HASADDRESSLINE2" jdbcType="NVARCHAR" />
        <result column="HASCITY" property="HASCITY" jdbcType="NVARCHAR" />
        <result column="HASPOSTALCODE" property="HASPOSTALCODE" jdbcType="NVARCHAR" />
        <result column="HASSTATE" property="HASSTATE" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: Fiben199Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben199Mapper {
List<Map<String, Object>> fiben199();
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben199Mapper">
    <select id="fiben199" resultType="map">
        SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oCountry.HASNUMERICCOUNTRYCODE AS oCountry_hasNumericCountryCode, oCountry.HASNAME AS oCountry_hasName
        FROM {{schema}}.PERSON AS oPerson
        INNER JOIN {{schema}}.COUNTRY oCountry ON oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
        WHERE NOT (oCountry.HASNAME IN (SELECT oInnerCountry.HASNAME AS oInnerCountry_hasName FROM {{schema}}.ADDRESS AS oInnerAddress INNER JOIN {{schema}}.POSTALADDRESS oInnerPostalAddress ON oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID INNER JOIN {{schema}}.AUTONOMOUSAGENT oInnerAutonomousAgent ON oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID INNER JOIN {{schema}}.COUNTRY oInnerCountry ON oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME))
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
    "Supplied (ADDRESS.ADDRESSID): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.ISINDEXTO): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.POSTALADDRESS): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.VIRTUALADDRESS): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS): Primary key (ADDRESSID) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (AUTONOMOUSAGENT.AUTONOMOUSAGENTID): Database type BigInt supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (AUTONOMOUSAGENT): Primary key (AUTONOMOUSAGENTID) supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (COUNTRY.COUNTRYID): Database type BigInt supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNAME): Database type VarChar supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNUMERICCOUNTRYCODE): Database type VarChar supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY): Primary key (COUNTRYID) supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (PERSON.PERSONID): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPLACEOFBIRTH): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASCITIZENSHIP): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Database type Timestamp supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON): Primary key (PERSONID) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (POSTALADDRESS.POSTALADDRESSID): Database type BigInt supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCOUNTRY): Database type BigInt supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE1): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE2): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCITY): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASPOSTALCODE): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASSTATE): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS): Primary key (POSTALADDRESSID) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Loss (ADDRESS.ADDRESSID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AUTONOMOUSAGENT.AUTONOMOUSAGENTID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (COUNTRY.COUNTRYID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PERSON.PERSONID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (POSTALADDRESS.POSTALADDRESSID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Convention (query Fiben199, unit Fiben199.sql, artifact JavaQuery): A row of the result may hold NULL in every column, and MyBatis hands such a row over as null in its place in the list unless the configuration sets returnInstanceForEmptyRow; the null element stands for the row of NULLs."
  ]
}
```
