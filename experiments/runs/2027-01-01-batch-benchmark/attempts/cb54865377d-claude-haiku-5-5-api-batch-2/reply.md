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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben113">
  <select id="fiben113" resultType="map">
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
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, so the mapper namespace is Fiben.Fiben113 and the interface is Fiben.Fiben113.",
    "The entity classes are translated as plain Java beans: C# long maps to long, long? to Long, double? to Double, string to String, and DateTime? to java.time.LocalDateTime.",
    "The query fiben113 has no parameters, so its interface method takes none and it has no @Param annotations.",
    "The query returns a projection, so its rows are List<Map<String, Object>> with resultType=\"map\"; MyBatis keys the maps by the column labels, which are the three aliases.",
    "The SQL text is kept as in the input, with every table qualified by {{schema}} and no brackets added; the placeholder is assumed to be a plain identifier after replacement.",
    "The scalar subquery is kept unchanged, so if the ticker 'ADBE' matches more than one row, SQL Server raises the same error as the source does; the translation does not change this behaviour.",
    "The mapper document declares the MyBatis 3.0 mapper DTD by its public identifier, which MyBatis resolves from its own jar without network access.",
    "The SQL is written as plain text in the mapper element; it contains no MyBatis dynamic tags and no #{} or ${} placeholders, because the query takes no parameters.",
    "The entity classes are not referenced by any mapper, since the only query returns a projection; they are translated because every input file must be translated."
  ]
}
```