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

FILE: Fiben148.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben148">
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

FILE: Fiben148.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben148 {
    List<Map<String, Object>> fiben148();
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, rather than the Shop example in the rules.",
    "The query is named fiben148: the mapper interface is Fiben.Fiben148, the mapper namespace is Fiben.Fiben148, and the statement id and interface method are fiben148.",
    "The query has no parameters, so the interface method takes no arguments and needs no @Param import.",
    "The SQL text is kept as in the input, with {{schema}} written literally before each table name. No bracket quoting was added.",
    "The result is a projection, so resultType is map. Its keys are the column labels AggResult1 and oListedSecurity_HASTICKERSYMBOL, which MyBatis reads with getColumnLabel under the default useColumnLabel setting.",
    "With callSettersOnNulls=false, MyBatis omits a key from the map when its column is NULL, while Dapper would give that key a null value. This affects a row whose HASTICKERSYMBOL is NULL or whose MIN(HASAMOUNT) is NULL. The rule that requires resultType=map prevents a change here, so the comparison must treat a missing key as null.",
    "MIN over a FLOAT column returns a double-precision value, which MyBatis maps to Double.",
    "Domain class mapping: C# long maps to Java long, long? to Long, DateTime? to LocalDateTime, string to String, and double? to Double. The entity classes are translated but no query maps to them.",
    "Both the SQL and the mapping are written without MyBatis ${} or #{} placeholders, because the query takes no parameters.",
    "The mapper document uses the standard MyBatis 3 DTD public identifier and system identifier, so that validation resolves the DTD from the MyBatis jar."
  ]
}
```