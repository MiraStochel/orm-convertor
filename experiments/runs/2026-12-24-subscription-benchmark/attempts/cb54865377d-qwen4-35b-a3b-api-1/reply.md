FILE: FINANCIALMARKET.java | JavaEntity
```java
package Shop;

public class FINANCIALMARKET
{
    private long FINANCIALMARKETID;

    private String HASNAME;

    public long getFINANCIALMARKETID()
    {
        return FINANCIALMARKETID;
    }

    public void setFINANCIALMARKETID(long FINANCIALMARKETID)
    {
        this.FINANCIALMARKETID = FINANCIALMARKETID;
    }

    public String getHASNAME()
    {
        return HASNAME;
    }

    public void setHASNAME(String HASNAME)
    {
        this.HASNAME = HASNAME;
    }
}
```

FILE: LISTEDSECURITY.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class LISTEDSECURITY
{
    private long LISTEDSECURITYID;

    private Long HASLASTTRADEDVALUE;

    private LocalDateTime HASLISTINGDATE;

    private String HASTICKERSYMBOL;

    private String HASLEGALNAME;

    public long getLISTEDSECURITYID()
    {
        return LISTEDSECURITYID;
    }

    public void setLISTEDSECURITYID(long LISTEDSECURITYID)
    {
        this.LISTEDSECURITYID = LISTEDSECURITYID;
    }

    public Long getHASLASTTRADEDVALUE()
    {
        return HASLASTTRADEDVALUE;
    }

    public void setHASLASTTRADEDVALUE(Long HASLASTTRADEDVALUE)
    {
        this.HASLASTTRADEDVALUE = HASLASTTRADEDVALUE;
    }

    public LocalDateTime getHASLISTINGDATE()
    {
        return HASLISTINGDATE;
    }

    public void setHASLISTINGDATE(LocalDateTime HASLISTINGDATE)
    {
        this.HASLISTINGDATE = HASLISTINGDATE;
    }

    public String getHASTICKERSYMBOL()
    {
        return HASTICKERSYMBOL;
    }

    public void setHASTICKERSYMBOL(String HASTICKERSYMBOL)
    {
        this.HASTICKERSYMBOL = HASTICKERSYMBOL;
    }

    public String getHASLEGALNAME()
    {
        return HASLEGALNAME;
    }

    public void setHASLEGALNAME(String HASLEGALNAME)
    {
        this.HASLEGALNAME = HASLEGALNAME;
    }
}
```

FILE: MONETARYAMOUNT.java | JavaEntity
```java
package Shop;

public class MONETARYAMOUNT
{
    private long MONETARYAMOUNTID;

    private Long HASCURRENCY;

    private Double HASAMOUNT;

    public long getMONETARYAMOUNTID()
    {
        return MONETARYAMOUNTID;
    }

    public void setMONETARYAMOUNTID(long MONETARYAMOUNTID)
    {
        this.MONETARYAMOUNTID = MONETARYAMOUNTID;
    }

    public Long getHASCURRENCY()
    {
        return HASCURRENCY;
    }

    public void setHASCURRENCY(Long HASCURRENCY)
    {
        this.HASCURRENCY = HASCURRENCY;
    }

    public Double getHASAMOUNT()
    {
        return HASAMOUNT;
    }

    public void setHASAMOUNT(Double HASAMOUNT)
    {
        this.HASAMOUNT = HASAMOUNT;
    }
}
```

FILE: SECURITY.java | JavaEntity
```java
package Shop;

public class SECURITY
{
    private long SECURITYID;

    private Long ISTRADEDON;

    private Long ISPROVIDEDBY;

    public long getSECURITYID()
    {
        return SECURITYID;
    }

    public void setSECURITYID(long SECURITYID)
    {
        this.SECURITYID = SECURITYID;
    }

    public Long getISTRADEDON()
    {
        return ISTRADEDON;
    }

    public void setISTRADEDON(Long ISTRADEDON)
    {
        this.ISTRADEDON = ISTRADEDON;
    }

    public Long getISPROVIDEDBY()
    {
        return ISPROVIDEDBY;
    }

    public void setISPROVIDEDBY(Long ISPROVIDEDBY)
    {
        this.ISPROVIDEDBY = ISPROVIDEDBY;
    }
}
```

FILE: Fiben113.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
 "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben113">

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
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben113
{
    List<Map<String, Object>> fiben113();
}
```

REPORT:

```json
{
  "model": "claude opus 4.1 (claude-opus-4-1-20250805)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are placed in the package Shop, as the form of the answer requires, even though the input namespace is Fiben.",
    "The mapper interface and its document are named after the query file Fiben113.sql, giving namespace Shop.Fiben113 and the single method fiben113, which keeps the input query name.",
    "The query returns a projection, so resultType is \"map\" and the method returns List<Map<String, Object>>; the column labels are kept exactly as the input aliases them so the map keys are oMonetaryAmount_hasAmount, oListedSecurity_hasTickerSymbol and oListedSecurity_hasLegalName.",
    "The source query has no parameters, so the mapper method takes none and no #{} placeholders appear.",
    "The SQL text is carried over unchanged, including the {{schema}} placeholder before every table reference, the aliases, the INNER JOINs and the scalar subquery; only the literal string comparison of HASTICKERSYMBOL with 'ADBE' is kept as it is.",
    "The four input classes are translated as plain domain classes with private fields and getter/setter pairs, keeping the input property names; no annotations and no result map are produced because the only query returns a map.",
    "Type mapping in the domain classes: C# long -> long for non-nullable columns, C# long? -> java.lang.Long, C# double? -> java.lang.Double, C# string? -> java.lang.String, and C# DateTime? (DATETIME2(6)) -> java.time.LocalDateTime.",
    "The '>' character inside the SQL text is left unescaped, which is valid XML character data."
  ]
}
```