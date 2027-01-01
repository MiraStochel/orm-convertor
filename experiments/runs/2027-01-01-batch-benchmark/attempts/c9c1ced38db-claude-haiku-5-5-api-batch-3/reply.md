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

    public long getSECURITIESTRANSACTIONID() { return SECURITIESTRANSACTIONID; }
    public void setSECURITIESTRANSACTIONID(long SECURITIESTRANSACTIONID) { this.SECURITIESTRANSACTIONID = SECURITIESTRANSACTIONID; }

    public Long getISFACILITATEDBY() { return ISFACILITATEDBY; }
    public void setISFACILITATEDBY(Long ISFACILITATEDBY) { this.ISFACILITATEDBY = ISFACILITATEDBY; }

    public Long getHASPRICE() { return HASPRICE; }
    public void setHASPRICE(Long HASPRICE) { this.HASPRICE = HASPRICE; }

    public Long getREFERSTO() { return REFERSTO; }
    public void setREFERSTO(Long REFERSTO) { this.REFERSTO = REFERSTO; }

    public String getHASTYPE() { return HASTYPE; }
    public void setHASTYPE(String HASTYPE) { this.HASTYPE = HASTYPE; }

    public LocalDateTime getHASSETTLEMENTDATE() { return HASSETTLEMENTDATE; }
    public void setHASSETTLEMENTDATE(LocalDateTime HASSETTLEMENTDATE) { this.HASSETTLEMENTDATE = HASSETTLEMENTDATE; }

    public Double getHASCOUNT() { return HASCOUNT; }
    public void setHASCOUNT(Double HASCOUNT) { this.HASCOUNT = HASCOUNT; }
}
```

FILE: Fiben182.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben182">
  <select id="fiben182" resultType="map"><![CDATA[
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oSecuritiesTransaction.ISFACILITATEDBY=oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISMANAGEDBY=oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
  AND oListedSecurity.HASTICKERSYMBOL IN (
    SELECT oInnerListedSecurity.HASTICKERSYMBOL AS oInnerListedSecurity_hasTickerSymbol
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount ON oInnerSecuritiesTransaction.ISFACILITATEDBY=oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerFinancialServiceAccount.ISMANAGEDBY=oInnerPerson.PERSONID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '2'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2018-12-31 23:59:00.000'
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
]]></select>
</mapper>
```

FILE: Fiben182.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben182 {

    List<Map<String, Object>> fiben182();
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, not the example name Shop, because the input declares namespace Fiben and the rules say to use the input's namespace where it has one. The mapper namespace is therefore Fiben.Fiben182 and the interface is Fiben.Fiben182.",
    "The only query is named Fiben182 (file name and mapper/interface name). Its method and select id is fiben182, as the calling section specifies, and it takes no parameters because the source query has none.",
    "The query returns a projection, so resultType is map and the method returns List<Map<String, Object>>. The map keys are the five column aliases exactly as written in the SQL, which SQL Server returns as column labels.",
    "The SQL text is kept verbatim from the input, with {{schema}} left in place as the schema of every table, and the WHERE logic, the joins and the correlated reference oPerson.HASPERSONNAME inside the IN subquery are unchanged. The SQL is wrapped in a CDATA section so that the < and <= operators need no XML escaping.",
    "Date literals such as '2015-01-01 00:00:00.000' are in the unambiguous ISO form, so they convert the same way under DATEFORMAT mdy and the us_english language setting. The BIN2 collations of the text columns match the column-to-column comparisons, and the literals take the column collation, so no collation conflict arises.",
    "The query has no ORDER BY, so row order is not defined; the caller does not compare it.",
    "Domain classes map DATETIME2(6) to java.time.LocalDateTime, BIGINT to long or Long (nullable), INT to Integer, FLOAT to Double and NVARCHAR to String. Getters and setters keep the input property names. The domain classes are not used by fiben182 but are delivered because the translation must include every input file.",
    "The mapper documents declare the MyBatis 3.0 DTD. Validation uses the DTD that MyBatis resolves locally for its public identifier, so no network access is needed.",
    "The interface imports only java.util.List and java.util.Map, since it has no parameters and needs no org.apache.ibatis.annotations.Param import."
  ]
}
```