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
  "model": "Claude (Anthropic large language model; exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, rather than the Shop example in the rules.",
    "The mapper namespace is Fiben.Fiben98 and the interface is Fiben.Fiben98, so the interface and its mapper document agree.",
    "The only query, Fiben98, takes no parameters, so its interface method has no arguments and no @Param annotations.",
    "The projection is returned as resultType=\"map\", so the method returns List<Map<String, Object>>, with keys equal to the column labels oHolding_ISHELDBY and AggResult1.",
    "Table references are written as [{{schema}}].[HOLDING] and [{{schema}}].[LISTEDSECURITY], with brackets around the schema and table names.",
    "The alias oHOLDING in the join condition is written as oHolding. The database collation is case-insensitive, so both spellings refer to the same alias and the query returns the same rows.",
    "The SQL has no trailing semicolon, because the T-SQL batch is sent through JDBC as a single statement.",
    "The SUM aggregate over FLOAT times BIGINT returns a float value, which the map holds as a Double. The ORDER BY is kept unchanged, so the same TOP (1) row is chosen.",
    "The entity classes use Java types that match the columns: long and Long for BIGINT, String for NVARCHAR, Double for FLOAT, and LocalDateTime for DATETIME2. No query maps to them, so they only exist as required output.",
    "The XML mapper uses the standard MyBatis 3.0 mapper DTD public identifier, which the MyBatis jar resolves locally for validation.",
    "No parameter is needed, and no dynamic SQL or ${} substitution is used."
  ]
}
```