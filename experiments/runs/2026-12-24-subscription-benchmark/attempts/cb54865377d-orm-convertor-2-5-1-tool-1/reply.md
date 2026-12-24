FILE: FINANCIALMARKET.java | JavaEntity
```java
package Fiben;

public class FINANCIALMARKET {

    private Long FINANCIALMARKETID;

    private String HASNAME;

    public Long getFINANCIALMARKETID() {
        return FINANCIALMARKETID;
    }

    public void setFINANCIALMARKETID(Long value) {
        this.FINANCIALMARKETID = value;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String value) {
        this.HASNAME = value;
    }
}
```

FILE: FINANCIALMARKET.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.FINANCIALMARKETMapper">
    <resultMap id="FINANCIALMARKET" type="Fiben.FINANCIALMARKET" autoMapping="false">
        <id column="FINANCIALMARKETID" property="FINANCIALMARKETID" jdbcType="BIGINT" />
        <result column="HASNAME" property="HASNAME" jdbcType="NVARCHAR" />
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

FILE: MONETARYAMOUNT.java | JavaEntity
```java
package Fiben;

public class MONETARYAMOUNT {

    private Long MONETARYAMOUNTID;

    private Long HASCURRENCY;

    private Double HASAMOUNT;

    public Long getMONETARYAMOUNTID() {
        return MONETARYAMOUNTID;
    }

    public void setMONETARYAMOUNTID(Long value) {
        this.MONETARYAMOUNTID = value;
    }

    public Long getHASCURRENCY() {
        return HASCURRENCY;
    }

    public void setHASCURRENCY(Long value) {
        this.HASCURRENCY = value;
    }

    public Double getHASAMOUNT() {
        return HASAMOUNT;
    }

    public void setHASAMOUNT(Double value) {
        this.HASAMOUNT = value;
    }
}
```

FILE: MONETARYAMOUNT.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.MONETARYAMOUNTMapper">
    <resultMap id="MONETARYAMOUNT" type="Fiben.MONETARYAMOUNT" autoMapping="false">
        <id column="MONETARYAMOUNTID" property="MONETARYAMOUNTID" jdbcType="BIGINT" />
        <result column="HASCURRENCY" property="HASCURRENCY" jdbcType="BIGINT" />
        <result column="HASAMOUNT" property="HASAMOUNT" jdbcType="DOUBLE" />
    </resultMap>
</mapper>
```

FILE: SECURITY.java | JavaEntity
```java
package Fiben;

public class SECURITY {

    private Long SECURITYID;

    private Long ISTRADEDON;

    private Long ISPROVIDEDBY;

    public Long getSECURITYID() {
        return SECURITYID;
    }

    public void setSECURITYID(Long value) {
        this.SECURITYID = value;
    }

    public Long getISTRADEDON() {
        return ISTRADEDON;
    }

    public void setISTRADEDON(Long value) {
        this.ISTRADEDON = value;
    }

    public Long getISPROVIDEDBY() {
        return ISPROVIDEDBY;
    }

    public void setISPROVIDEDBY(Long value) {
        this.ISPROVIDEDBY = value;
    }
}
```

FILE: SECURITY.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.SECURITYMapper">
    <resultMap id="SECURITY" type="Fiben.SECURITY" autoMapping="false">
        <id column="SECURITYID" property="SECURITYID" jdbcType="BIGINT" />
        <result column="ISTRADEDON" property="ISTRADEDON" jdbcType="BIGINT" />
        <result column="ISPROVIDEDBY" property="ISPROVIDEDBY" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: Fiben113Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben113Mapper {
List<Map<String, Object>> fiben113();
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben113Mapper">
    <select id="fiben113" resultType="map">
        SELECT oMonetaryAmount.HASAMOUNT AS oMonetaryAmount_hasAmount, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
        FROM {{schema}}.LISTEDSECURITY AS oListedSecurity
        INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
        WHERE oMonetaryAmount.HASAMOUNT &gt; (SELECT oInnerMonetaryAmount.HASAMOUNT AS oInnerMonetaryAmount_hasAmount FROM {{schema}}.LISTEDSECURITY AS oInnerListedSecurity INNER JOIN {{schema}}.MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID INNER JOIN {{schema}}.SECURITY oInnerSecurity ON oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID INNER JOIN {{schema}}.FINANCIALMARKET oInnerFinancialMarket ON oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE')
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
    "Supplied (FINANCIALMARKET.FINANCIALMARKETID): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALMARKET'.",
    "Supplied (FINANCIALMARKET.HASNAME): Database type VarChar supplied by the database catalog from '{{schema}}.FINANCIALMARKET'.",
    "Supplied (FINANCIALMARKET): Primary key (FINANCIALMARKETID) supplied by the database catalog from '{{schema}}.FINANCIALMARKET'.",
    "Supplied (LISTEDSECURITY.LISTEDSECURITYID): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLASTTRADEDVALUE): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY): Primary key (LISTEDSECURITYID) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (MONETARYAMOUNT.MONETARYAMOUNTID): Database type BigInt supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.HASCURRENCY): Database type BigInt supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.HASAMOUNT): Database type DoublePrecision supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT): Primary key (MONETARYAMOUNTID) supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (SECURITY.SECURITYID): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.ISTRADEDON): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.ISPROVIDEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY): Primary key (SECURITYID) supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Loss (FINANCIALMARKET.FINANCIALMARKETID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (LISTEDSECURITY.LISTEDSECURITYID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (MONETARYAMOUNT.MONETARYAMOUNTID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (SECURITY.SECURITYID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Convention (query Fiben113, unit Fiben113.sql, artifact JavaQuery): A row of the result may hold NULL in every column, and MyBatis hands such a row over as null in its place in the list unless the configuration sets returnInstanceForEmptyRow; the null element stands for the row of NULLs."
  ]
}
```
