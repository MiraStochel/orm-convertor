FILE: HOLDING.java | JavaEntity

```java
package Shop;

public class HOLDING {

    private Long HOLDINGID;

    private Long ISHELDBY;

    private Long REFERSTO;

    private String HASDESCRIPTION;

    private Double HASCOUNT;

    public Long getHOLDINGID() {
        return HOLDINGID;
    }

    public void setHOLDINGID(Long HOLDINGID) {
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
package Shop;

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

    public void setLISTEDSECURITYID(Long LISTEDSECURITYID) {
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

FILE: Fiben98Mapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben98Mapper {

    List<Map<String, Object>> fiben98();
}
```

FILE: Fiben98Mapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben98Mapper">

  <select id="fiben98" resultType="map">
    SELECT TOP (1) oHolding.ISHELDBY AS oHolding_ISHELDBY, SUM(oHolding.HASCOUNT * oListedSecurity.HASLASTTRADEDVALUE) AS AggResult1
    FROM {{schema}}.HOLDING oHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHOLDING.REFERSTO = oListedSecurity.LISTEDSECURITYID
    GROUP BY oHolding.ISHELDBY
    ORDER BY SUM(oHolding.HASCOUNT * oListedSecurity.HASLASTTRADEDVALUE), oHolding.ISHELDBY
  </select>

</mapper>
```

REPORT:

```json
{
  "model": "Qwen (Qwen3 series assistant model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the form spec states literally 'package Shop;' for the entities and for the mapper interfaces, so Shop is used even though the input namespace is Fiben; all files share it.",
    "Mapper name: Fiben98.sql has no type name in it, so the mapper interface and its document are named after the query, Fiben98Mapper, with namespace Shop.Fiben98Mapper and select id fiben98, as the caller's query name 'fiben98' requires.",
    "fiben98 has no parameters in the source query, so the mapper method takes no argument and no @Param is used.",
    "resultType=\"map\" (the built-in HashMap alias) is used so that each row is a map whose keys are the column labels returned by SQL Server, i.e. oHolding_ISHELDBY and AggResult1; no mapUnderscoreToCamelCase or column relabelling is applied, and the T-SQL text, aliases, TOP (1), GROUP BY and ORDER BY are kept exactly as written.",
    "Every table reference is qualified with {{schema}} ({{schema}}.HOLDING, {{schema}}.LISTEDSECURITY); no table is created, altered or dropped.",
    "Domain classes: C# long / long? are mapped to java.lang.Long, double? to java.lang.Double, string? to java.lang.String and DATETIME2(6) to java.time.LocalDateTime; wrapper types are used for all columns so that null values are representable even for the NOT NULL key columns. Getters and setters keep the input property names (e.g. getHOLDINGID/setHOLDINGID).",
    "The two entity classes are not referenced by any statement in the input, so they carry no annotations and are not used as a resultType; only fiben98 exists as a mapped query.",
    "The mapper document declares the MyBatis 3 mapper DTD (resolved from the MyBatis class path, so validation works offline) and no mybatis-config, type handler, type alias or database id is registered anywhere."
  ]
}
```