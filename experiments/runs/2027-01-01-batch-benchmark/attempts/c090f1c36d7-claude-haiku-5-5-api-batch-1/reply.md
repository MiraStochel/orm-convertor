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

FILE: Fiben98.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben98">

  <select id="fiben98" resultType="map">
    SELECT TOP (1) oHolding.ISHELDBY AS oHolding_ISHELDBY, SUM(oHolding.HASCOUNT * oListedSecurity.HASLASTTRADEDVALUE) AS AggResult1
    FROM {{schema}}.HOLDING oHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHOLDING.REFERSTO = oListedSecurity.LISTEDSECURITYID
    GROUP BY oHolding.ISHELDBY
    ORDER BY SUM(oHolding.HASCOUNT * oListedSecurity.HASLASTTRADEDVALUE), oHolding.ISHELDBY
  </select>

</mapper>
```

FILE: Fiben98.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben98 {

    List<Map<String, Object>> fiben98();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, not the example name Shop, because the rules say the package is the input's namespace where it has one.",
    "The query file Fiben98.sql gives the mapper name Fiben98, the mapper namespace Fiben.Fiben98, and the statement id fiben98, which matches the method name.",
    "The query returns a projection, so the select uses resultType=\"map\" and the interface returns List<Map<String, Object>>; the rows are keyed by the column labels oHolding_ISHELDBY and AggResult1.",
    "The alias oHOLDING in the join condition is kept exactly as in the source. Under the CI collation of the database it refers to the alias oHolding, so the query is unchanged in effect.",
    "Every table reference is written as {{schema}}.TABLE, unquoted, as the source SQL writes them; the placeholder is left for the caller to replace.",
    "The query has no parameters, so the interface method takes no arguments and no @Param annotation is needed.",
    "The domain classes HOLDING and LISTEDSECURITY use Java types that match the column types: long/Long for BIGINT, Double for FLOAT, String for NVARCHAR, and java.time.LocalDateTime for DATETIME2(6). They are not used by the query itself.",
    "The mapper DTD is the standard MyBatis 3.0 mapper DTD; MyBatis resolves its public identifier from its own bundled copy, so no network access is needed."
  ]
}
```