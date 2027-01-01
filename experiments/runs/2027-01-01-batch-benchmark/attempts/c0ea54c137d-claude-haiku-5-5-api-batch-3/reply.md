FILE: LISTEDSECURITY.java | JavaEntity
```java
package Fiben;

import java.time.LocalDateTime;

public class LISTEDSECURITY {
    private long LISTEDSECURITYID;
    private Long HASLASTTRADEDVALUE;
    private LocalDateTime HASLISTINGDATE;
    private String HASTICKERSYMBOL;
    private String HASLEGALNAME;

    public long getLISTEDSECURITYID() {
        return LISTEDSECURITYID;
    }

    public void setLISTEDSECURITYID(long LISTEDSECURITYID) {
        this.LISTEDSECURITYID = LISTEDSECURITYID;
    }

    public Long getHASLASTTRADEDVALUE() {
        return HASLASTTRADEDVALUE;
    }

    public void setHASLASTTRADEDVALUE(Long HASLASTTRADEDVALUE) {
        this.HASLASTTRADEDVALUE = HASLASTTRADEDVALUE;
    }

    public LocalDateTime getHASLISTINGDATE() {
        return HASLISTINGDATE;
    }

    public void setHASLISTINGDATE(LocalDateTime HASLISTINGDATE) {
        this.HASLISTINGDATE = HASLISTINGDATE;
    }

    public String getHASTICKERSYMBOL() {
        return HASTICKERSYMBOL;
    }

    public void setHASTICKERSYMBOL(String HASTICKERSYMBOL) {
        this.HASTICKERSYMBOL = HASTICKERSYMBOL;
    }

    public String getHASLEGALNAME() {
        return HASLEGALNAME;
    }

    public void setHASLEGALNAME(String HASLEGALNAME) {
        this.HASLEGALNAME = HASLEGALNAME;
    }
}
```

FILE: MONETARYAMOUNT.java | JavaEntity
```java
package Fiben;

public class MONETARYAMOUNT {
    private long MONETARYAMOUNTID;
    private Long HASCURRENCY;
    private Double HASAMOUNT;

    public long getMONETARYAMOUNTID() {
        return MONETARYAMOUNTID;
    }

    public void setMONETARYAMOUNTID(long MONETARYAMOUNTID) {
        this.MONETARYAMOUNTID = MONETARYAMOUNTID;
    }

    public Long getHASCURRENCY() {
        return HASCURRENCY;
    }

    public void setHASCURRENCY(Long HASCURRENCY) {
        this.HASCURRENCY = HASCURRENCY;
    }

    public Double getHASAMOUNT() {
        return HASAMOUNT;
    }

    public void setHASAMOUNT(Double HASAMOUNT) {
        this.HASAMOUNT = HASAMOUNT;
    }
}
```

FILE: Fiben148.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben148">
  <select id="fiben148" resultType="map">
SELECT MIN(oMonetaryAmount.HASAMOUNT) AS AggResult1, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_HASTICKERSYMBOL
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
GROUP BY oListedSecurity.HASTICKERSYMBOL
HAVING MIN(oMonetaryAmount.HASAMOUNT) = (
    SELECT MIN(oInnerMonetaryAmount.HASAMOUNT)
    FROM {{schema}}.LISTEDSECURITY oInnerListedSecurity
    INNER JOIN {{schema}}.MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE=oInnerMonetaryAmount.MONETARYAMOUNTID
)
  </select>
</mapper>
```

FILE: Fiben148.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben148 {
    List<Map<String, Object>> fiben148();
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not verified by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input classes; the example name Shop in the brief was treated as a placeholder.",
    "The mapper name Fiben148 comes from the file name Fiben148.sql; the method name fiben148 comes from the call description. The mapper namespace is Fiben.Fiben148.",
    "The query has no parameters, so the interface method takes no arguments and no org.apache.ibatis.annotations.Param import is needed.",
    "The result is declared with resultType=\"map\" and the method returns List<Map<String, Object>>; MyBatis keys each map by the column labels AggResult1 and oListedSecurity_HASTICKERSYMBOL.",
    "The schema placeholder {{schema}} is written in front of every table name in the SQL text, as the input writes it, and is left for replacement before compilation.",
    "The SQL text is kept as written, including the HAVING clause with its uncorrelated subquery; it contains no '<', '>' or '&' characters, so it needs no XML escaping.",
    "The DOCTYPE is the standard MyBatis 3 mapper DTD public identifier, which MyBatis resolves from its own class path without network access.",
    "The entity classes are translated although the query does not use them. DATETIME2 maps to java.time.LocalDateTime, NVARCHAR to String, BIGINT to long or Long for nullable columns, FLOAT to Double for nullable columns.",
    "Nullable columns are declared with boxed types (Long, Double, LocalDateTime) so that NULL values are representable.",
    "No mapper configuration, connection string or type handler is supplied, as the brief requires."
  ]
}
```