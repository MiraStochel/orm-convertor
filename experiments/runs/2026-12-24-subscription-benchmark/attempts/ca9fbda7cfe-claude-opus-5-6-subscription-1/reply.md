FILE: FINANCIALMARKET.java | JavaEntity
```java
package Fiben;

public class FINANCIALMARKET {

    private long FINANCIALMARKETID;

    private String HASNAME;

    public long getFINANCIALMARKETID() {
        return FINANCIALMARKETID;
    }

    public void setFINANCIALMARKETID(long FINANCIALMARKETID) {
        this.FINANCIALMARKETID = FINANCIALMARKETID;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String HASNAME) {
        this.HASNAME = HASNAME;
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

FILE: SECURITY.java | JavaEntity
```java
package Fiben;

public class SECURITY {

    private long SECURITYID;

    private Long ISTRADEDON;

    private Long ISPROVIDEDBY;

    public long getSECURITYID() {
        return SECURITYID;
    }

    public void setSECURITYID(long SECURITYID) {
        this.SECURITYID = SECURITYID;
    }

    public Long getISTRADEDON() {
        return ISTRADEDON;
    }

    public void setISTRADEDON(Long ISTRADEDON) {
        this.ISTRADEDON = ISTRADEDON;
    }

    public Long getISPROVIDEDBY() {
        return ISPROVIDEDBY;
    }

    public void setISPROVIDEDBY(Long ISPROVIDEDBY) {
        this.ISPROVIDEDBY = ISPROVIDEDBY;
    }
}
```

FILE: Fiben46Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben46Mapper">
    <select id="fiben46" resultType="map">
SELECT MIN(oMonetaryAmount.HASAMOUNT) AS AggResult1, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
INNER JOIN {{schema}}.SECURITY Security1 ON oListedSecurity.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN {{schema}}.FINANCIALMARKET oFinancialMarket ON Security1.ISTRADEDON=oFinancialMarket.FINANCIALMARKETID
WHERE oFinancialMarket.HASNAME = 'NYSE'
GROUP BY oListedSecurity.HASLEGALNAME
    </select>
</mapper>
```

FILE: Fiben46Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben46Mapper {

    List<Map<String, Object>> fiben46();
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Agent SDK / Claude Code) supplied the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name) with general handling instructions; only the model name was used, for this report.",
    "The interface supplied a system instruction about time estimates; it had no bearing on the translation."
  ],
  "assumptions": [
    "The package is Fiben, the namespace of the input, with its capital letter kept.",
    "The query file Fiben46.sql becomes the mapper Fiben.Fiben46Mapper with the method fiben46, the name the caller uses.",
    "Class and property names keep the upper-case spelling of the input. The accessors are get/set followed by the unchanged name, which MyBatis resolves to the same upper-case property name.",
    "Non-nullable long becomes the primitive long; long? becomes Long, double? becomes Double, string? becomes String and DateTime? becomes java.time.LocalDateTime.",
    "The SQL text is unchanged; it already names the schema placeholder on every table and has no parameters, so the mapper method has none.",
    "With callSettersOnNulls = false, a column that is NULL has no key in the row map; the caller is assumed to read it with Map.get, which returns null.",
    "With returnInstanceForEmptyRow = false, MyBatis returns a null list element for a row whose columns are all NULL. This could occur only for the group with a NULL HASLEGALNAME whose HASAMOUNT values are all NULL; the caller is assumed to treat such an element as a row of nulls. No extra column was added, so that the projection stays that of the source.",
    "The code was not compiled or run."
  ]
}
```