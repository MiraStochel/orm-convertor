FILE: FINANCIALSERVICEACCOUNT.java | JavaEntity
```java
package Fiben;

import java.time.LocalDateTime;

public class FINANCIALSERVICEACCOUNT {
    private long FINANCIALSERVICEACCOUNTID;
    private Long ISOWNEDBY;
    private Long ISMANAGEDBY;
    private Integer HASACCOUNTNUMBER;
    private LocalDateTime HASSTARTDATE;

    public long getFINANCIALSERVICEACCOUNTID() { return FINANCIALSERVICEACCOUNTID; }
    public void setFINANCIALSERVICEACCOUNTID(long FINANCIALSERVICEACCOUNTID) { this.FINANCIALSERVICEACCOUNTID = FINANCIALSERVICEACCOUNTID; }

    public Long getISOWNEDBY() { return ISOWNEDBY; }
    public void setISOWNEDBY(Long ISOWNEDBY) { this.ISOWNEDBY = ISOWNEDBY; }

    public Long getISMANAGEDBY() { return ISMANAGEDBY; }
    public void setISMANAGEDBY(Long ISMANAGEDBY) { this.ISMANAGEDBY = ISMANAGEDBY; }

    public Integer getHASACCOUNTNUMBER() { return HASACCOUNTNUMBER; }
    public void setHASACCOUNTNUMBER(Integer HASACCOUNTNUMBER) { this.HASACCOUNTNUMBER = HASACCOUNTNUMBER; }

    public LocalDateTime getHASSTARTDATE() { return HASSTARTDATE; }
    public void setHASSTARTDATE(LocalDateTime HASSTARTDATE) { this.HASSTARTDATE = HASSTARTDATE; }
}
```

FILE: HOLDING.java | JavaEntity
```java
package Fiben;

public class HOLDING {
    private long HOLDINGID;
    private Long ISHELDBY;
    private Long REFERSTO;
    private String HASDESCRIPTION;
    private Double HASCOUNT;

    public long getHOLDINGID() { return HOLDINGID; }
    public void setHOLDINGID(long HOLDINGID) { this.HOLDINGID = HOLDINGID; }

    public Long getISHELDBY() { return ISHELDBY; }
    public void setISHELDBY(Long ISHELDBY) { this.ISHELDBY = ISHELDBY; }

    public Long getREFERSTO() { return REFERSTO; }
    public void setREFERSTO(Long REFERSTO) { this.REFERSTO = REFERSTO; }

    public String getHASDESCRIPTION() { return HASDESCRIPTION; }
    public void setHASDESCRIPTION(String HASDESCRIPTION) { this.HASDESCRIPTION = HASDESCRIPTION; }

    public Double getHASCOUNT() { return HASCOUNT; }
    public void setHASCOUNT(Double HASCOUNT) { this.HASCOUNT = HASCOUNT; }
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

    public long getLISTEDSECURITYID() { return LISTEDSECURITYID; }
    public void setLISTEDSECURITYID(long LISTEDSECURITYID) { this.LISTEDSECURITYID = LISTEDSECURITYID; }

    public Long getHASLASTTRADEDVALUE() { return HASLASTTRADEDVALUE; }
    public void setHASLASTTRADEDVALUE(Long HASLASTTRADEDVALUE) { this.HASLASTTRADEDVALUE = HASLASTTRADEDVALUE; }

    public LocalDateTime getHASLISTINGDATE() { return HASLISTINGDATE; }
    public void setHASLISTINGDATE(LocalDateTime HASLISTINGDATE) { this.HASLISTINGDATE = HASLISTINGDATE; }

    public String getHASTICKERSYMBOL() { return HASTICKERSYMBOL; }
    public void setHASTICKERSYMBOL(String HASTICKERSYMBOL) { this.HASTICKERSYMBOL = HASTICKERSYMBOL; }

    public String getHASLEGALNAME() { return HASLEGALNAME; }
    public void setHASLEGALNAME(String HASLEGALNAME) { this.HASLEGALNAME = HASLEGALNAME; }
}
```

FILE: PERSON.java | JavaEntity
```java
package Fiben;

import java.time.LocalDateTime;

public class PERSON {
    private long PERSONID;
    private Long HASPLACEOFBIRTH;
    private Long HASCITIZENSHIP;
    private String HASGENDER;
    private LocalDateTime HASDATEOFBIRTH;
    private String HASPERSONNAME;
    private String HASLASTNAME;
    private String HASFIRSTNAME;
    private String HASMIDDLENAMEORINITIAL;

    public long getPERSONID() { return PERSONID; }
    public void setPERSONID(long PERSONID) { this.PERSONID = PERSONID; }

    public Long getHASPLACEOFBIRTH() { return HASPLACEOFBIRTH; }
    public void setHASPLACEOFBIRTH(Long HASPLACEOFBIRTH) { this.HASPLACEOFBIRTH = HASPLACEOFBIRTH; }

    public Long getHASCITIZENSHIP() { return HASCITIZENSHIP; }
    public void setHASCITIZENSHIP(Long HASCITIZENSHIP) { this.HASCITIZENSHIP = HASCITIZENSHIP; }

    public String getHASGENDER() { return HASGENDER; }
    public void setHASGENDER(String HASGENDER) { this.HASGENDER = HASGENDER; }

    public LocalDateTime getHASDATEOFBIRTH() { return HASDATEOFBIRTH; }
    public void setHASDATEOFBIRTH(LocalDateTime HASDATEOFBIRTH) { this.HASDATEOFBIRTH = HASDATEOFBIRTH; }

    public String getHASPERSONNAME() { return HASPERSONNAME; }
    public void setHASPERSONNAME(String HASPERSONNAME) { this.HASPERSONNAME = HASPERSONNAME; }

    public String getHASLASTNAME() { return HASLASTNAME; }
    public void setHASLASTNAME(String HASLASTNAME) { this.HASLASTNAME = HASLASTNAME; }

    public String getHASFIRSTNAME() { return HASFIRSTNAME; }
    public void setHASFIRSTNAME(String HASFIRSTNAME) { this.HASFIRSTNAME = HASFIRSTNAME; }

    public String getHASMIDDLENAMEORINITIAL() { return HASMIDDLENAMEORINITIAL; }
    public void setHASMIDDLENAMEORINITIAL(String HASMIDDLENAMEORINITIAL) { this.HASMIDDLENAMEORINITIAL = HASMIDDLENAMEORINITIAL; }
}
```

FILE: Fiben211.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben211">
  <select id="fiben211" resultType="map">
SELECT SUM(oHolding.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.HOLDING oHolding
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISMANAGEDBY=oPerson.PERSONID
WHERE oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
GROUP BY oPerson.HASPERSONNAME
HAVING SUM(oHolding.HASCOUNT) > (
    SELECT SUM(oInnerHolding.HASCOUNT)
    FROM {{schema}}.HOLDING oInnerHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerHolding.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerHolding.ISHELDBY=innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISMANAGEDBY=oInnerPerson.PERSONID
    WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT'
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
  </select>
</mapper>
```

FILE: Fiben211.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben211 {
    List<Map<String, Object>> fiben211();
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, rather than the example name Shop.",
    "The four C# entity classes become four Java classes in package Fiben, with the input's uppercase class, property and getter/setter names kept as they are.",
    "Nullable value types map to boxed Java types (Long, Integer, Double); DateTime? maps to java.time.LocalDateTime, the usual JDBC mapping of DATETIME2.",
    "The only query, Fiben211, has no parameters, so its interface method takes no arguments and the mapper select has no #{} placeholders.",
    "The query returns a projection, so the select uses resultType=\"map\" and the interface returns List<Map<String, Object>>; the keys are the column labels AggResult1 and oPerson_hasPersonName.",
    "The mapper namespace Fiben.Fiben211 equals the fully qualified name of the interface Fiben.Fiben211, and the select id fiben211 equals the method name.",
    "The SQL text is kept as in the input, with {{schema}} written as the schema of each table reference; the placeholder is left literally for replacement before compilation.",
    "The SQL is placed as plain element text, without CDATA; its only markup-sensitive character is '>', which is legal in element content.",
    "The mapper document declares the MyBatis 3.0 mapper DTD by its public identifier, which MyBatis resolves from its own bundled copy.",
    "The SQL is assumed to run unchanged on SQL Server 2022 with the stated session settings; the collation of the compared columns is the same on both sides, so the string comparisons are valid."
  ]
}
```