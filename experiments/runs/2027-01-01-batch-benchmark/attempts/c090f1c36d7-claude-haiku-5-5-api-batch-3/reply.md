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
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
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
  "model": "Claude, large language model by Anthropic (exact version not known to the model itself)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input (HOLDING.cs and LISTEDSECURITY.cs declare namespace Fiben); the example name Shop was read as a placeholder for the input's namespace.",
    "The mapper name is Fiben98, taken from the file name Fiben98.sql, so the namespace is Fiben.Fiben98 and the interface is Fiben.Fiben98.",
    "The method name is fiben98, as given in the query-calling section; it takes no parameters because the source query has none.",
    "The query returns a projection, so resultType is map and the return type is List<Map<String, Object>>; the values arrive as Long for oHolding_ISHELDBY and Double for AggResult1.",
    "The alias oHOLDING in the join condition of the source was written as oHolding so that it matches the declared alias exactly; under the CI collation of the database both spellings resolve to the same alias, so the rows are the same.",
    "The {{schema}} placeholder is written in the SQL text as the source writes it, before each table name, with no brackets added.",
    "The SQL text is kept as in the source: TOP (1) with an ORDER BY on the aggregate and on the group key, which makes the single row deterministic.",
    "MyBatis omits a column whose value is NULL from a map result when callSettersOnNulls is false, so a group whose ISHELDBY is NULL yields a map without the key oHolding_ISHELDBY; the translation does not change this behaviour.",
    "Entity property types: long becomes long, long? becomes Long, double? becomes Double, string becomes String, and DateTime? becomes java.time.LocalDateTime, which matches DATETIME2. Property names are kept as in the input, with getters and setters named after them.",
    "The DOCTYPE of the mapper document names the MyBatis 3.0 mapper DTD, which the mybatis jar resolves locally, so no network access is needed for validation.",
    "The entity classes are not referenced by any query of the translation, but they are translated because they are input files."
  ]
}
```