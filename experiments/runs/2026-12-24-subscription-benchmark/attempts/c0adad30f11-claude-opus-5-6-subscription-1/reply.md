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

    public long getFINANCIALSERVICEACCOUNTID() {
        return FINANCIALSERVICEACCOUNTID;
    }

    public void setFINANCIALSERVICEACCOUNTID(long value) {
        this.FINANCIALSERVICEACCOUNTID = value;
    }

    public Long getISOWNEDBY() {
        return ISOWNEDBY;
    }

    public void setISOWNEDBY(Long value) {
        this.ISOWNEDBY = value;
    }

    public Long getISMANAGEDBY() {
        return ISMANAGEDBY;
    }

    public void setISMANAGEDBY(Long value) {
        this.ISMANAGEDBY = value;
    }

    public Integer getHASACCOUNTNUMBER() {
        return HASACCOUNTNUMBER;
    }

    public void setHASACCOUNTNUMBER(Integer value) {
        this.HASACCOUNTNUMBER = value;
    }

    public LocalDateTime getHASSTARTDATE() {
        return HASSTARTDATE;
    }

    public void setHASSTARTDATE(LocalDateTime value) {
        this.HASSTARTDATE = value;
    }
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

    public long getHOLDINGID() {
        return HOLDINGID;
    }

    public void setHOLDINGID(long value) {
        this.HOLDINGID = value;
    }

    public Long getISHELDBY() {
        return ISHELDBY;
    }

    public void setISHELDBY(Long value) {
        this.ISHELDBY = value;
    }

    public Long getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(Long value) {
        this.REFERSTO = value;
    }

    public String getHASDESCRIPTION() {
        return HASDESCRIPTION;
    }

    public void setHASDESCRIPTION(String value) {
        this.HASDESCRIPTION = value;
    }

    public Double getHASCOUNT() {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double value) {
        this.HASCOUNT = value;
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

    public void setLISTEDSECURITYID(long value) {
        this.LISTEDSECURITYID = value;
    }

    public Long getHASLASTTRADEDVALUE() {
        return HASLASTTRADEDVALUE;
    }

    public void setHASLASTTRADEDVALUE(Long value) {
        this.HASLASTTRADEDVALUE = value;
    }

    public LocalDateTime getHASLISTINGDATE() {
        return HASLISTINGDATE;
    }

    public void setHASLISTINGDATE(LocalDateTime value) {
        this.HASLISTINGDATE = value;
    }

    public String getHASTICKERSYMBOL() {
        return HASTICKERSYMBOL;
    }

    public void setHASTICKERSYMBOL(String value) {
        this.HASTICKERSYMBOL = value;
    }

    public String getHASLEGALNAME() {
        return HASLEGALNAME;
    }

    public void setHASLEGALNAME(String value) {
        this.HASLEGALNAME = value;
    }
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

    public long getPERSONID() {
        return PERSONID;
    }

    public void setPERSONID(long value) {
        this.PERSONID = value;
    }

    public Long getHASPLACEOFBIRTH() {
        return HASPLACEOFBIRTH;
    }

    public void setHASPLACEOFBIRTH(Long value) {
        this.HASPLACEOFBIRTH = value;
    }

    public Long getHASCITIZENSHIP() {
        return HASCITIZENSHIP;
    }

    public void setHASCITIZENSHIP(Long value) {
        this.HASCITIZENSHIP = value;
    }

    public String getHASGENDER() {
        return HASGENDER;
    }

    public void setHASGENDER(String value) {
        this.HASGENDER = value;
    }

    public LocalDateTime getHASDATEOFBIRTH() {
        return HASDATEOFBIRTH;
    }

    public void setHASDATEOFBIRTH(LocalDateTime value) {
        this.HASDATEOFBIRTH = value;
    }

    public String getHASPERSONNAME() {
        return HASPERSONNAME;
    }

    public void setHASPERSONNAME(String value) {
        this.HASPERSONNAME = value;
    }

    public String getHASLASTNAME() {
        return HASLASTNAME;
    }

    public void setHASLASTNAME(String value) {
        this.HASLASTNAME = value;
    }

    public String getHASFIRSTNAME() {
        return HASFIRSTNAME;
    }

    public void setHASFIRSTNAME(String value) {
        this.HASFIRSTNAME = value;
    }

    public String getHASMIDDLENAMEORINITIAL() {
        return HASMIDDLENAMEORINITIAL;
    }

    public void setHASMIDDLENAMEORINITIAL(String value) {
        this.HASMIDDLENAMEORINITIAL = value;
    }
}
```

FILE: SECURITIESTRANSACTION.java | JavaEntity
```java
package Fiben;

import java.time.LocalDateTime;

public class SECURITIESTRANSACTION {
    private long SECURITIESTRANSACTIONID;
    private Long ISFACILITATEDBY;
    private Long HASPRICE;
    private Long REFERSTO;
    private String HASTYPE;
    private LocalDateTime HASSETTLEMENTDATE;
    private Double HASCOUNT;

    public long getSECURITIESTRANSACTIONID() {
        return SECURITIESTRANSACTIONID;
    }

    public void setSECURITIESTRANSACTIONID(long value) {
        this.SECURITIESTRANSACTIONID = value;
    }

    public Long getISFACILITATEDBY() {
        return ISFACILITATEDBY;
    }

    public void setISFACILITATEDBY(Long value) {
        this.ISFACILITATEDBY = value;
    }

    public Long getHASPRICE() {
        return HASPRICE;
    }

    public void setHASPRICE(Long value) {
        this.HASPRICE = value;
    }

    public Long getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(Long value) {
        this.REFERSTO = value;
    }

    public String getHASTYPE() {
        return HASTYPE;
    }

    public void setHASTYPE(String value) {
        this.HASTYPE = value;
    }

    public LocalDateTime getHASSETTLEMENTDATE() {
        return HASSETTLEMENTDATE;
    }

    public void setHASSETTLEMENTDATE(LocalDateTime value) {
        this.HASSETTLEMENTDATE = value;
    }

    public Double getHASCOUNT() {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double value) {
        this.HASCOUNT = value;
    }
}
```

FILE: Fiben158Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben158Mapper">
    <select id="fiben158" resultType="map">
        SELECT SUM(oHolding.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
        FROM {{schema}}.HOLDING oHolding
        INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
        INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
        INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
        WHERE oListedSecurity.HASLEGALNAME = 'Citigroup Inc.'
        GROUP BY oPerson.HASPERSONNAME
        HAVING SUM(oHolding.HASCOUNT) &lt; (
            SELECT SUM(oInnerSecuritiesTransaction.HASCOUNT) AS AggResult1
            FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
            INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            INNER JOIN {{schema}}.PERSON oInnerPerson ON FinancialServiceAccount1.ISOWNEDBY=oInnerPerson.PERSONID
            INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
            WHERE oInnerPerson.HASPERSONNAME = 'Aad Heyker'
        )
    </select>
</mapper>
```

FILE: Fiben158Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben158Mapper {
    List<Map<String, Object>> fiben158();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was ignored.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "The namespace Fiben of the input becomes the Java package Fiben, with its capitalisation kept.",
    "The mapper is named Fiben158Mapper after the input file Fiben158.sql, and its method is fiben158, the name under which the caller lists the query.",
    "Non-nullable long becomes the primitive long; long?, int? and double? become Long, Integer and Double; DateTime? on DATETIME2(6) becomes java.time.LocalDateTime.",
    "Fields, getters and setters keep the upper-case property names of the input (for example getHASCOUNT), which MyBatis resolves to the property of the same name.",
    "The query has no parameters, so its string literals stay literals as in the source, and the interface does not import Param.",
    "The operator < in the HAVING clause is written as &lt; because the SQL stands in an XML document; the SQL sent to the server is otherwise that of the source.",
    "With callSettersOnNulls = false a NULL oPerson_hasPersonName is absent from the row map, so the caller reads it as null through Map.get."
  ]
}
```