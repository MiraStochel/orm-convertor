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

FILE: Fiben113.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben113">
  <select id="fiben113" resultType="map">
SELECT oMonetaryAmount.HASAMOUNT AS oMonetaryAmount_hasAmount, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM [{{schema}}].[LISTEDSECURITY] oListedSecurity
INNER JOIN [{{schema}}].[MONETARYAMOUNT] oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT > (
    SELECT oInnerMonetaryAmount.HASAMOUNT AS oInnerMonetaryAmount_hasAmount
    FROM [{{schema}}].[LISTEDSECURITY] oInnerListedSecurity
    INNER JOIN [{{schema}}].[MONETARYAMOUNT] oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE=oInnerMonetaryAmount.MONETARYAMOUNTID
    INNER JOIN [{{schema}}].[SECURITY] oInnerSecurity ON oInnerListedSecurity.LISTEDSECURITYID=oInnerSecurity.SECURITYID
    INNER JOIN [{{schema}}].[FINANCIALMARKET] oInnerFinancialMarket ON oInnerSecurity.ISTRADEDON=oInnerFinancialMarket.FINANCIALMARKETID
    WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'
)
  </select>
</mapper>
```

FILE: Fiben113.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben113 {

    List<Map<String, Object>> fiben113();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, taken from the input namespace, because the input has one; the example in the rules is not used literally.",
    "The query file Fiben113.sql gives the mapper name Fiben113, the method name fiben113 and the namespace Fiben.Fiben113; the interface is Fiben113.java in package Fiben.",
    "The query has no parameters, so the interface method takes no arguments and needs no @Param import.",
    "The result is a projection, so it uses resultType=\"map\" and the method returns List<Map<String, Object>>; the domain classes are translated but not used by this query.",
    "Under the fixed configuration (callSettersOnNulls=false) MyBatis omits keys whose column value is NULL from the map; a caller reading by key gets null, which matches a NULL value in the Dapper row.",
    "Column labels are the aliases oMonetaryAmount_hasAmount, oListedSecurity_hasTickerSymbol and oListedSecurity_hasLegalName; SQL Server returns them with their case, and MyBatis takes the label from the result set metadata.",
    "Every table reference is written as [{{schema}}].[TABLE] with brackets; the placeholder is kept as it is, and the bracketed form is assumed to be valid for the real schema name.",
    "The SQL text is copied verbatim, with no parameters, so the same statement runs on SQL Server in both translations; the scalar subquery behaves the same way in both (an error if it returns more than one row).",
    "The '>' character is left unescaped in the XML text, which is legal XML character data.",
    "The DOCTYPE is the standard MyBatis 3.0 mapper public identifier, which MyBatis resolves from its own bundled DTD, so no network access is needed.",
    "Nullable columns map to boxed Java types (Long, Double, String) and DATETIME2 to LocalDateTime in the entity classes; the entity classes carry no annotations, as required."
  ]
}
```