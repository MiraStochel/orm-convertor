FILE: HOLDING.java | JavaEntity
```java
package Fiben;

public class HOLDING {

    private long HOLDINGID;

    private Long ISHELDBY;

    private Long REFERSTO;

    private String HASDESCRIPTION;

    private Double HASCOUNT;

    public long getHOLDINGID() {
        return HOLDINGID;
    }

    public void setHOLDINGID(long HOLDINGID) {
        this.HOLDINGID = HOLDINGID;
    }

    public Long getISHELDBY() {
        return ISHELDBY;
    }

    public void setISHELDBY(Long ISHELDBY) {
        this.ISHELDBY = ISHELDBY;
    }

    public Long getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(Long REFERSTO) {
        this.REFERSTO = REFERSTO;
    }

    public String getHASDESCRIPTION() {
        return HASDESCRIPTION;
    }

    public void setHASDESCRIPTION(String HASDESCRIPTION) {
        this.HASDESCRIPTION = HASDESCRIPTION;
    }

    public Double getHASCOUNT() {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double HASCOUNT) {
        this.HASCOUNT = HASCOUNT;
    }
}
```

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

FILE: Fiben98Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben98Mapper">
  <select id="fiben98" resultType="map">
    SELECT TOP (1) oHolding.ISHELDBY AS oHolding_ISHELDBY, SUM(oHolding.HASCOUNT * oListedSecurity.HASLASTTRADEDVALUE) AS AggResult1
    FROM {{schema}}.HOLDING oHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
    GROUP BY oHolding.ISHELDBY
    ORDER BY SUM(oHolding.HASCOUNT * oListedSecurity.HASLASTTRADEDVALUE), oHolding.ISHELDBY
  </select>
</mapper>
```

FILE: Fiben98Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben98Mapper {

    List<Map<String, Object>> fiben98();
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context note holding the user's account email address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "The package of all Java files is Fiben, the namespace of the input, not the Shop of the example in the task text.",
    "The mapper interface and its mapper document are named Fiben98Mapper (namespace Fiben.Fiben98Mapper), and the single method is named fiben98 after the query.",
    "The method takes no parameter because the source query has none, and it returns List<Map<String, Object>> because the query is a projection with resultType=\"map\".",
    "The map keys are the column labels exactly as the SQL writes them: oHolding_ISHELDBY and AggResult1.",
    "With callSettersOnNulls = false, a NULL column value is left out of the row map, so reading that key gives null; this is taken as equal to the NULL of the source.",
    "oHolding_ISHELDBY (BIGINT) comes back as java.lang.Long and AggResult1 (FLOAT) as java.lang.Double through the default JDBC driver mapping.",
    "The SQL text is kept as in the input, with {{schema}} as the schema of both tables; only the alias spelling oHOLDING in the join condition was written as oHolding, which is the same under the case-insensitive database collation.",
    "The .NET DateTime? of HASLISTINGDATE (DATETIME2(6)) is mapped to java.time.LocalDateTime; nullable value types are mapped to the wrapper types Long and Double, and the non-nullable keys to the primitive long.",
    "The entity property names keep the upper-case spelling of the input, with getters and setters named get/set plus the unchanged name (for example getHOLDINGID).",
    "The mapper DOCTYPE uses the public id -//mybatis.org//DTD Mapper 3.0//EN, which MyBatis resolves offline from its own jar."
  ]
}
```