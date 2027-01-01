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

FILE: Fiben46.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben46">
  <select id="fiben46" resultType="map">
SELECT MIN(oMonetaryAmount.HASAMOUNT) AS AggResult1, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM [{{schema}}].[LISTEDSECURITY] oListedSecurity
INNER JOIN [{{schema}}].[MONETARYAMOUNT] oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
INNER JOIN [{{schema}}].[SECURITY] Security1 ON oListedSecurity.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN [{{schema}}].[FINANCIALMARKET] oFinancialMarket ON Security1.ISTRADEDON=oFinancialMarket.FINANCIALMARKETID
WHERE oFinancialMarket.HASNAME = 'NYSE'
GROUP BY oListedSecurity.HASLEGALNAME
  </select>
</mapper>
```

FILE: Fiben46.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben46 {
    List<Map<String, Object>> fiben46();
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, rather than the Shop example in the rules.",
    "Domain class properties keep the input names; fields, getters and setters use those names unchanged.",
    "Type mapping: long -> long, long? -> Long, string -> String, DateTime? -> LocalDateTime (DATETIME2 has no time zone), double? -> Double.",
    "Table names in the SQL text are written as [{{schema}}].[TABLE], with brackets, so that the placeholder works for any schema name.",
    "The query Fiben46.sql is translated to one select with id fiben46 (the name the caller uses), which has no parameters, so its interface method takes no arguments and needs no @Param import.",
    "resultType is the alias map, so each row is a HashMap whose keys are the column labels AggResult1 and oListedSecurity_hasLegalName; mapUnderscoreToCamelCase is false, so the keys are not changed.",
    "The literal 'NYSE' is kept as written in the source, not turned into a parameter; the column collation Latin1_General_100_BIN2 makes that comparison case-sensitive, as in the source.",
    "The SQL text is kept in the source form with only the table names qualified; no rewrite of the joins, aliases or grouping was made.",
    "The mapper document uses the public DTD identifier of MyBatis 3 mapper documents, which MyBatis resolves locally without network access.",
    "The interface returns List<Map<String, Object>>, which is the TRow type of the projection."
  ]
}
```