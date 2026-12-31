FILE: FINANCIALMARKET.java | JavaEntity
```java
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper
  PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben113Mapper">
    <select id="fiben113" resultType="map">
        SELECT
            oMonetaryAmount.HASAMOUNT AS oMonetaryAmount_hasAmount,
            oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol,
            oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
        FROM {{schema}}.LISTEDSECURITY oListedSecurity
        INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount
            ON oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
        WHERE oMonetaryAmount.HASAMOUNT > (
            SELECT oInnerMonetaryAmount.HASAMOUNT AS oInnerMonetaryAmount_hasAmount
            FROM {{schema}}.LISTEDSECURITY oInnerListedSecurity
            INNER JOIN {{schema}}.MONETARYAMOUNT oInnerMonetaryAmount
                ON oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID
            INNER JOIN {{schema}}.SECURITY oInnerSecurity
                ON oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID
            INNER JOIN {{schema}}.FINANCIALMARKET oInnerFinancialMarket
                ON oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID
            WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'
        )
    </select>
</mapper>
```

FILE: Fiben113Mapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben113Mapper {
    List<Map<String, Object>> fiben113();
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapper interface is named Fiben113Mapper and its method is named fiben113, matching the query identifier used by the caller.",
    "The projection is exposed as List<Map<String, Object>>, with resultType=\"map\".",
    "Nullable C# DateTime is represented as java.time.LocalDateTime; nullable numeric value types are represented by their boxed Java wrapper types.",
    "Property names and corresponding field/accessor names retain the uppercase spelling used in the input."
  ]
}
```