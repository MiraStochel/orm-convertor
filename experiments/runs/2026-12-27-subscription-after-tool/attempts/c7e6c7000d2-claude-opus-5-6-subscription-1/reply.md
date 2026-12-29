FILE: FINANCIALSERVICEACCOUNT.java | JavaEntity
```java
package Fiben;

import java.time.LocalDateTime;

public class FINANCIALSERVICEACCOUNT {

    private Long FINANCIALSERVICEACCOUNTID;

    private Long ISOWNEDBY;

    private Long ISMANAGEDBY;

    private Integer HASACCOUNTNUMBER;

    private LocalDateTime HASSTARTDATE;

    public Long getFINANCIALSERVICEACCOUNTID() {
        return FINANCIALSERVICEACCOUNTID;
    }

    public void setFINANCIALSERVICEACCOUNTID(Long value) {
        this.FINANCIALSERVICEACCOUNTID = value;
    }

    public Long getISOWNEDBY() {
        return ISOWNEDBY;
    }

    public void setISOWNEDBY(Long value) {
        this.ISOWNEDBY = value;
    }

    public Long getISMANAGEDBY() {
        return ISMANAGEDBY;
    }

    public void setISMANAGEDBY(Long value) {
        this.ISMANAGEDBY = value;
    }

    public Integer getHASACCOUNTNUMBER() {
        return HASACCOUNTNUMBER;
    }

    public void setHASACCOUNTNUMBER(Integer value) {
        this.HASACCOUNTNUMBER = value;
    }

    public LocalDateTime getHASSTARTDATE() {
        return HASSTARTDATE;
    }

    public void setHASSTARTDATE(LocalDateTime value) {
        this.HASSTARTDATE = value;
    }
}
```

FILE: FINANCIALSERVICEACCOUNT.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.FINANCIALSERVICEACCOUNTMapper">
    <resultMap id="FINANCIALSERVICEACCOUNT" type="Fiben.FINANCIALSERVICEACCOUNT" autoMapping="false">
        <id column="FINANCIALSERVICEACCOUNTID" property="FINANCIALSERVICEACCOUNTID" jdbcType="BIGINT" />
        <result column="ISOWNEDBY" property="ISOWNEDBY" jdbcType="BIGINT" />
        <result column="ISMANAGEDBY" property="ISMANAGEDBY" jdbcType="BIGINT" />
        <result column="HASACCOUNTNUMBER" property="HASACCOUNTNUMBER" jdbcType="INTEGER" />
        <result column="HASSTARTDATE" property="HASSTARTDATE" jdbcType="TIMESTAMP" />
    </resultMap>
</mapper>
```

FILE: HOLDING.java | JavaEntity
```java
package Fiben;

public class HOLDING {

    private Long HOLDINGID;

    private Long ISHELDBY;

    private Long REFERSTO;

    private String HASDESCRIPTION;

    private Double HASCOUNT;

    public Long getHOLDINGID() {
        return HOLDINGID;
    }

    public void setHOLDINGID(Long value) {
        this.HOLDINGID = value;
    }

    public Long getISHELDBY() {
        return ISHELDBY;
    }

    public void setISHELDBY(Long value) {
        this.ISHELDBY = value;
    }

    public Long getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(Long value) {
        this.REFERSTO = value;
    }

    public String getHASDESCRIPTION() {
        return HASDESCRIPTION;
    }

    public void setHASDESCRIPTION(String value) {
        this.HASDESCRIPTION = value;
    }

    public Double getHASCOUNT() {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double value) {
        this.HASCOUNT = value;
    }
}
```

FILE: HOLDING.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.HOLDINGMapper">
    <resultMap id="HOLDING" type="Fiben.HOLDING" autoMapping="false">
        <id column="HOLDINGID" property="HOLDINGID" jdbcType="BIGINT" />
        <result column="ISHELDBY" property="ISHELDBY" jdbcType="BIGINT" />
        <result column="REFERSTO" property="REFERSTO" jdbcType="BIGINT" />
        <result column="HASDESCRIPTION" property="HASDESCRIPTION" jdbcType="NVARCHAR" />
        <result column="HASCOUNT" property="HASCOUNT" jdbcType="DOUBLE" />
    </resultMap>
</mapper>
```

FILE: LISTEDSECURITY.java | JavaEntity
```java
package Fiben;

import java.time.LocalDateTime;

public class LISTEDSECURITY {

    private Long LISTEDSECURITYID;

    private Long HASLASTTRADEDVALUE;

    private LocalDateTime HASLISTINGDATE;

    private String HASTICKERSYMBOL;

    private String HASLEGALNAME;

    public Long getLISTEDSECURITYID() {
        return LISTEDSECURITYID;
    }

    public void setLISTEDSECURITYID(Long value) {
        this.LISTEDSECURITYID = value;
    }

    public Long getHASLASTTRADEDVALUE() {
        return HASLASTTRADEDVALUE;
    }

    public void setHASLASTTRADEDVALUE(Long value) {
        this.HASLASTTRADEDVALUE = value;
    }

    public LocalDateTime getHASLISTINGDATE() {
        return HASLISTINGDATE;
    }

    public void setHASLISTINGDATE(LocalDateTime value) {
        this.HASLISTINGDATE = value;
    }

    public String getHASTICKERSYMBOL() {
        return HASTICKERSYMBOL;
    }

    public void setHASTICKERSYMBOL(String value) {
        this.HASTICKERSYMBOL = value;
    }

    public String getHASLEGALNAME() {
        return HASLEGALNAME;
    }

    public void setHASLEGALNAME(String value) {
        this.HASLEGALNAME = value;
    }
}
```

FILE: LISTEDSECURITY.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.LISTEDSECURITYMapper">
    <resultMap id="LISTEDSECURITY" type="Fiben.LISTEDSECURITY" autoMapping="false">
        <id column="LISTEDSECURITYID" property="LISTEDSECURITYID" jdbcType="BIGINT" />
        <result column="HASLASTTRADEDVALUE" property="HASLASTTRADEDVALUE" jdbcType="BIGINT" />
        <result column="HASLISTINGDATE" property="HASLISTINGDATE" jdbcType="TIMESTAMP" />
        <result column="HASTICKERSYMBOL" property="HASTICKERSYMBOL" jdbcType="NVARCHAR" />
        <result column="HASLEGALNAME" property="HASLEGALNAME" jdbcType="NVARCHAR" />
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

FILE: Fiben211Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben211Mapper {
List<Map<String, Object>> fiben211();
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben211Mapper">
    <select id="fiben211" resultType="map">
        SELECT SUM(oHolding.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
        FROM {{schema}}.HOLDING AS oHolding
        INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
        INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
        INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISMANAGEDBY = oPerson.PERSONID
        WHERE oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
        GROUP BY oPerson.HASPERSONNAME
        HAVING SUM(oHolding.HASCOUNT) &gt; (SELECT SUM(oInnerHolding.HASCOUNT) FROM {{schema}}.HOLDING AS oInnerHolding INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerHolding.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerHolding.ISHELDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISMANAGEDBY = oInnerPerson.PERSONID WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT' AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME)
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
    "Supplied (FINANCIALSERVICEACCOUNT.FINANCIALSERVICEACCOUNTID): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.ISOWNEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.ISMANAGEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASACCOUNTNUMBER): Database type Integer supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT.HASSTARTDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (FINANCIALSERVICEACCOUNT): Primary key (FINANCIALSERVICEACCOUNTID) supplied by the database catalog from '{{schema}}.FINANCIALSERVICEACCOUNT'.",
    "Supplied (HOLDING.HOLDINGID): Database type BigInt supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.ISHELDBY): Database type BigInt supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.REFERSTO): Database type BigInt supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASDESCRIPTION): Database type VarChar supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING.HASCOUNT): Database type DoublePrecision supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (HOLDING): Primary key (HOLDINGID) supplied by the database catalog from '{{schema}}.HOLDING'.",
    "Supplied (LISTEDSECURITY.LISTEDSECURITYID): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLASTTRADEDVALUE): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY): Primary key (LISTEDSECURITYID) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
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
    "Loss (FINANCIALSERVICEACCOUNT.FINANCIALSERVICEACCOUNTID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (HOLDING.HOLDINGID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (LISTEDSECURITY.LISTEDSECURITYID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (PERSON.PERSONID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Convention (query Fiben211, unit Fiben211.sql, artifact JavaQuery): A row of the result may hold NULL in every column, and MyBatis hands such a row over as null in its place in the list unless the configuration sets returnInstanceForEmptyRow; the null element stands for the row of NULLs."
  ]
}
```
