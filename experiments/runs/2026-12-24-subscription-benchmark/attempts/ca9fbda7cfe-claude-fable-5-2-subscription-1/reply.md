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
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface's system prompt supplied environment information (working directory, platform, shell, current date, model name); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "The package of all Java files is Fiben, the namespace of the input.",
    "The source names only the query (Fiben46.sql) and the method fiben46, so the mapper interface is named Fiben46Mapper; its mapper document uses the namespace Fiben.Fiben46Mapper.",
    "The query has no parameters, so the mapper method takes no argument and no @Param import is needed; it returns List<Map<String, Object>>.",
    "The SQL text is kept verbatim, including the {{schema}} placeholder on every table and the column labels AggResult1 and oListedSecurity_hasLegalName, which become the map keys in that exact spelling.",
    "With callSettersOnNulls=false a NULL column is absent from the row map, so reading its key gives null.",
    "With returnInstanceForEmptyRow=false a row whose two columns are both NULL is returned by MyBatis as a null list element; the caller is assumed to treat this as a row of nulls, or the data to hold no such group. No extra column was added to prevent it, so that the projection stays identical to the source.",
    "AggResult1 (MIN over a FLOAT column) arrives as java.lang.Double and oListedSecurity_hasLegalName as java.lang.String through the default type handling of the JDBC driver.",
    "C# long maps to Java long, long? to Long, double? to Double, string? to String and DateTime? to java.time.LocalDateTime (DATETIME2(6), no time zone).",
    "Entity property names keep the upper-case spelling of the input; getters and setters are getXXX/setXXX with the name unchanged, which MyBatis resolves to the same property names.",
    "The mapper document declares the MyBatis 3 mapper DTD, which MyBatis resolves offline from its own jar."
  ]
}
```