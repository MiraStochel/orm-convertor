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

    public void setFINANCIALSERVICEACCOUNTID(long FINANCIALSERVICEACCOUNTID) {
        this.FINANCIALSERVICEACCOUNTID = FINANCIALSERVICEACCOUNTID;
    }

    public Long getISOWNEDBY() {
        return ISOWNEDBY;
    }

    public void setISOWNEDBY(Long ISOWNEDBY) {
        this.ISOWNEDBY = ISOWNEDBY;
    }

    public Long getISMANAGEDBY() {
        return ISMANAGEDBY;
    }

    public void setISMANAGEDBY(Long ISMANAGEDBY) {
        this.ISMANAGEDBY = ISMANAGEDBY;
    }

    public Integer getHASACCOUNTNUMBER() {
        return HASACCOUNTNUMBER;
    }

    public void setHASACCOUNTNUMBER(Integer HASACCOUNTNUMBER) {
        this.HASACCOUNTNUMBER = HASACCOUNTNUMBER;
    }

    public LocalDateTime getHASSTARTDATE() {
        return HASSTARTDATE;
    }

    public void setHASSTARTDATE(LocalDateTime HASSTARTDATE) {
        this.HASSTARTDATE = HASSTARTDATE;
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

    public void setPERSONID(long PERSONID) {
        this.PERSONID = PERSONID;
    }

    public Long getHASPLACEOFBIRTH() {
        return HASPLACEOFBIRTH;
    }

    public void setHASPLACEOFBIRTH(Long HASPLACEOFBIRTH) {
        this.HASPLACEOFBIRTH = HASPLACEOFBIRTH;
    }

    public Long getHASCITIZENSHIP() {
        return HASCITIZENSHIP;
    }

    public void setHASCITIZENSHIP(Long HASCITIZENSHIP) {
        this.HASCITIZENSHIP = HASCITIZENSHIP;
    }

    public String getHASGENDER() {
        return HASGENDER;
    }

    public void setHASGENDER(String HASGENDER) {
        this.HASGENDER = HASGENDER;
    }

    public LocalDateTime getHASDATEOFBIRTH() {
        return HASDATEOFBIRTH;
    }

    public void setHASDATEOFBIRTH(LocalDateTime HASDATEOFBIRTH) {
        this.HASDATEOFBIRTH = HASDATEOFBIRTH;
    }

    public String getHASPERSONNAME() {
        return HASPERSONNAME;
    }

    public void setHASPERSONNAME(String HASPERSONNAME) {
        this.HASPERSONNAME = HASPERSONNAME;
    }

    public String getHASLASTNAME() {
        return HASLASTNAME;
    }

    public void setHASLASTNAME(String HASLASTNAME) {
        this.HASLASTNAME = HASLASTNAME;
    }

    public String getHASFIRSTNAME() {
        return HASFIRSTNAME;
    }

    public void setHASFIRSTNAME(String HASFIRSTNAME) {
        this.HASFIRSTNAME = HASFIRSTNAME;
    }

    public String getHASMIDDLENAMEORINITIAL() {
        return HASMIDDLENAMEORINITIAL;
    }

    public void setHASMIDDLENAMEORINITIAL(String HASMIDDLENAMEORINITIAL) {
        this.HASMIDDLENAMEORINITIAL = HASMIDDLENAMEORINITIAL;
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

    public void setSECURITIESTRANSACTIONID(long SECURITIESTRANSACTIONID) {
        this.SECURITIESTRANSACTIONID = SECURITIESTRANSACTIONID;
    }

    public Long getISFACILITATEDBY() {
        return ISFACILITATEDBY;
    }

    public void setISFACILITATEDBY(Long ISFACILITATEDBY) {
        this.ISFACILITATEDBY = ISFACILITATEDBY;
    }

    public Long getHASPRICE() {
        return HASPRICE;
    }

    public void setHASPRICE(Long HASPRICE) {
        this.HASPRICE = HASPRICE;
    }

    public Long getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(Long REFERSTO) {
        this.REFERSTO = REFERSTO;
    }

    public String getHASTYPE() {
        return HASTYPE;
    }

    public void setHASTYPE(String HASTYPE) {
        this.HASTYPE = HASTYPE;
    }

    public LocalDateTime getHASSETTLEMENTDATE() {
        return HASSETTLEMENTDATE;
    }

    public void setHASSETTLEMENTDATE(LocalDateTime HASSETTLEMENTDATE) {
        this.HASSETTLEMENTDATE = HASSETTLEMENTDATE;
    }

    public Double getHASCOUNT() {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double HASCOUNT) {
        this.HASCOUNT = HASCOUNT;
    }
}
```

FILE: Fiben115Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben115Mapper">
  <select id="fiben115" resultType="map">
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName,
       oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName,
       oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType,
       oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate,
       oSecuritiesTransaction.HASCOUNT AS oSecuritiesTransaction_hasCount
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oSecuritiesTransaction.ISFACILITATEDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oListedSecurity.HASLEGALNAME IN (
    SELECT oInnerListedSecurity.HASLEGALNAME AS oInnerListedSecurity_hasLegalName
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY=innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISOWNEDBY=oInnerPerson.PERSONID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '1'
      AND oInnerPerson.HASPERSONNAME = 'Koji Lucas'
)
  </select>
</mapper>
```

FILE: Fiben115Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben115Mapper {

    List<Map<String, Object>> fiben115();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with agent identity, a note on time estimates, and environment details (working directory, operating system, shell, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "The C# namespace Fiben becomes the Java package Fiben, with the same capitalisation.",
    "The source query has no mapper name of its own, so the mapper is named Fiben115Mapper and its method fiben115, as the call description names the query.",
    "Property names stay in upper case as in the input; accessors are get/set followed by the unchanged name, which MyBatis resolves to the same upper-case property.",
    "Non-nullable long becomes long; long?, int? and double? become Long, Integer and Double; DateTime? becomes java.time.LocalDateTime.",
    "In the map rows, HASSETTLEMENTDATE arrives as the default JDBC type of the driver for DATETIME2 (java.sql.Timestamp) and HASCOUNT as Double.",
    "With callSettersOnNulls = false, a NULL column has no key in the row map; the caller reads it with Map.get and obtains null.",
    "The literals '1' and 'Koji Lucas' stay literals in the SQL text because the source query has no parameters; only whitespace in the select list was changed."
  ]
}
```