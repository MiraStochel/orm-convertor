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

FILE: Fiben113Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben113Mapper">
    <select id="fiben113" resultType="map"><![CDATA[
SELECT oMonetaryAmount.HASAMOUNT AS oMonetaryAmount_hasAmount, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT > (
    SELECT oInnerMonetaryAmount.HASAMOUNT AS oInnerMonetaryAmount_hasAmount
    FROM {{schema}}.LISTEDSECURITY oInnerListedSecurity
    INNER JOIN {{schema}}.MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE=oInnerMonetaryAmount.MONETARYAMOUNTID
    INNER JOIN {{schema}}.SECURITY oInnerSecurity ON oInnerListedSecurity.LISTEDSECURITYID=oInnerSecurity.SECURITYID
    INNER JOIN {{schema}}.FINANCIALMARKET oInnerFinancialMarket ON oInnerSecurity.ISTRADEDON=oInnerFinancialMarket.FINANCIALMARKETID
    WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'
)
    ]]></select>
</mapper>
```

FILE: Fiben113Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben113Mapper {

    List<Map<String, Object>> fiben113();
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached an account context block containing the user's email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model identity); only the model identity was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "The package of all Java files is 'Fiben', the namespace of the input, rather than the 'Shop' placeholder of the task text.",
    "The mapper is named 'Fiben113Mapper' (files Fiben113Mapper.java and Fiben113Mapper.xml, namespace Fiben.Fiben113Mapper) and its single method is 'fiben113', after the query name the caller uses.",
    "The query has no parameters, so the method takes none and the interface does not import org.apache.ibatis.annotations.Param.",
    "The method returns List<Map<String, Object>>; with resultType=\"map\" the keys are the column labels exactly as written in the SQL aliases (oMonetaryAmount_hasAmount, oListedSecurity_hasTickerSymbol, oListedSecurity_hasLegalName).",
    "With the default callSettersOnNulls=false, a column that is NULL in a row is absent from that row's map; the caller reading the key gets null, which matches the NULL of the source row.",
    "The SQL text is kept as in the input and wrapped in CDATA because of the '>' operator; '{{schema}}' is written unbracketed as the input writes it.",
    "The scalar subquery is kept unchanged; as in the source, the statement fails with a SQL Server error if the subquery returns more than one row.",
    "C# types are mapped as: long -> long, long? -> Long, double? -> Double, string? -> String, DateTime? -> java.time.LocalDateTime.",
    "Property names are kept in upper case as in the input, with getters and setters of the form getHASNAME/setHASNAME.",
    "The mapper document declares the MyBatis 3 mapper DTD, which MyBatis resolves from its own jar without network access."
  ]
}
```