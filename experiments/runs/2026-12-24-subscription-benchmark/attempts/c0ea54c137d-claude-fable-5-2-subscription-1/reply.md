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

FILE: Fiben148Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben148Mapper">
  <select id="fiben148" resultType="map">
    SELECT MIN(oMonetaryAmount.HASAMOUNT) AS AggResult1, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_HASTICKERSYMBOL
    FROM {{schema}}.LISTEDSECURITY oListedSecurity
    INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
    GROUP BY oListedSecurity.HASTICKERSYMBOL
    HAVING MIN(oMonetaryAmount.HASAMOUNT) = (
        SELECT MIN(oInnerMonetaryAmount.HASAMOUNT)
        FROM {{schema}}.LISTEDSECURITY oInnerListedSecurity
        INNER JOIN {{schema}}.MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE=oInnerMonetaryAmount.MONETARYAMOUNTID
    )
  </select>
</mapper>
```

FILE: Fiben148Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben148Mapper {

    List<Map<String, Object>> fiben148();
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface with account context (the user's email address); ignored and not used in the translation.",
    "A system prompt from the interface describing the agent and its environment (working directory, platform, shell, OS version, current date, model name); used only to name the model in this report, otherwise ignored."
  ],
  "assumptions": [
    "The package of all Java files is 'Fiben', the namespace of the input, instead of the example 'Shop'.",
    "The mapper interface is named 'Fiben148Mapper' (files Fiben148Mapper.java and Fiben148Mapper.xml, namespace 'Fiben.Fiben148Mapper'); its single method is 'fiben148', the name the caller uses for the query.",
    "The query has no parameters, so the method takes no argument and the interface does not import org.apache.ibatis.annotations.Param.",
    "The projection is returned as List<Map<String, Object>> via resultType=\"map\" (the built-in alias for java.util.HashMap); the keys are the column labels 'AggResult1' and 'oListedSecurity_HASTICKERSYMBOL' exactly as written in the SQL.",
    "With callSettersOnNulls=false, a NULL HASTICKERSYMBOL is absent from the row map, so reading the key yields null; AggResult1 is never NULL in a returned row because of the HAVING equality, so no row is entirely NULL.",
    "The SQL text is kept unchanged, including the unbracketed '{{schema}}' placeholder before every table, as the source writes it.",
    "Type mapping of the domain classes: C# long -> long, long? -> Long, double? -> Double, DateTime? -> java.time.LocalDateTime, string? -> String; property names keep their upper-case spelling, with getters and setters named get/set plus the property name.",
    "The mapper DOCTYPE uses the standard MyBatis 3 mapper DTD public identifier, which MyBatis resolves from its own jar without network access."
  ]
}
```