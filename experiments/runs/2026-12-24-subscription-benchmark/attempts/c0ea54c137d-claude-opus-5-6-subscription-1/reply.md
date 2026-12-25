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

FILE: Fiben148Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben148Mapper">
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

FILE: Fiben148Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben148Mapper {

    List<Map<String, Object>> fiben148();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Interface-supplied system prompt stating that I am a Claude agent built on the Claude Agent SDK, with a note on writing speed for time estimates; not used for the translation",
    "Interface-supplied user e-mail address (value not repeated here); ignored",
    "Interface-supplied environment information (working directory, platform, shell, OS version, handling notes for downloaded files, model name and ID, knowledge cutoff, current date); ignored except for the model name and ID given in this report"
  ],
  "assumptions": [
    "The namespace Fiben of the input becomes the Java package Fiben, with its capitalisation kept.",
    "The mapper is named Fiben148Mapper after the source file Fiben148.sql, and its method is named fiben148 as in the call description.",
    "Property names keep the upper-case spelling of the input; the accessors are get/set followed by that name, which MyBatis resolves to the same upper-case property name.",
    "Non-nullable long maps to the primitive long, long? to Long, double? to Double, string? to String, and DateTime? (DATETIME2(6)) to java.time.LocalDateTime.",
    "With callSettersOnNulls = false, a row whose HASTICKERSYMBOL is NULL has no key oListedSecurity_HASTICKERSYMBOL in its map; the caller reading that key gets null, which is the value of the source query.",
    "The SQL text is unchanged apart from indentation, because it is already T-SQL, has no parameters and qualifies every table with the schema placeholder."
  ]
}
```