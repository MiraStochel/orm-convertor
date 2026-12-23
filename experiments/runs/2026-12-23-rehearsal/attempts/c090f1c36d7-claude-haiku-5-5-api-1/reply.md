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
    FROM [{{schema}}].[HOLDING] oHolding
    INNER JOIN [{{schema}}].[LISTEDSECURITY] oListedSecurity ON oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID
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
  "model": "Claude, a large language model by Anthropic (exact version not stated here)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, because the rule says to use the input's namespace where it has one; the example text in the rules shows Shop, which I read as an illustration only.",
    "The entity classes use the input's property names unchanged, with Java types long, Long, Double, String and LocalDateTime (for DATETIME2) and no annotations.",
    "Each entity class is in its own file and has getters and setters; they are not used by the single query, which returns a projection.",
    "The query returns a projection, so resultType is map and the mapper method returns List<Map<String, Object>>; TRow is Map<String, Object>.",
    "The query takes no parameters, so the mapper method has no arguments and no @Param annotation is used.",
    "The table references use the placeholder inside brackets, [{{schema}}].[HOLDING] and [{{schema}}].[LISTEDSECURITY], which is the same name once the placeholder is replaced.",
    "The source joins on oHOLDING.REFERSTO while the alias is oHolding. The database collation is case-insensitive, so both spellings resolve to the same alias; I wrote oHolding in both places, which does not change the result.",
    "The SQL is kept as the source wrote it otherwise: TOP (1), the aggregate in the select list, and the same GROUP BY and ORDER BY, so the same single row is returned.",
    "The column labels oHolding_ISHELDBY and AggResult1 are kept exactly, because MyBatis map results key on the column labels.",
    "The mapper document uses the MyBatis 3.0 mapper DTD public identifier, which MyBatis resolves from its own jar with validation on, so no network access is needed.",
    "The statement id fiben98 and the namespace Fiben.Fiben98 match the method and the interface, which is named Fiben98 in the file Fiben98.java.",
    "No mybatis-config.xml, connection string or other configuration is produced, as the rules require."
  ]
}
```