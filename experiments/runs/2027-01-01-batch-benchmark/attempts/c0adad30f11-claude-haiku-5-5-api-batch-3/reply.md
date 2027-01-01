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

    public void setHOLDINGID(long HOLDINGID) {
        this.HOLDINGID = HOLDINGID;
    }

    public Long getISHELDBY() {
        return ISHELDBY;
    }

    public void setISHELDBY(Long ISHELDBY) {
        this.ISHELDBY = ISHELDBY;
    }

    public Long getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(Long REFERSTO) {
        this.REFERSTO = REFERSTO;
    }

    public String getHASDESCRIPTION() {
        return HASDESCRIPTION;
    }

    public void setHASDESCRIPTION(String HASDESCRIPTION) {
        this.HASDESCRIPTION = HASDESCRIPTION;
    }

    public Double getHASCOUNT() {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double HASCOUNT) {
        this.HASCOUNT = HASCOUNT;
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

FILE: Fiben158.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben158">
  <select id="fiben158" resultType="map">
    SELECT SUM(oHolding.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
    FROM [{{schema}}].[HOLDING] oHolding
    INNER JOIN [{{schema}}].[FINANCIALSERVICEACCOUNT] FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN [{{schema}}].[PERSON] oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
    INNER JOIN [{{schema}}].[LISTEDSECURITY] oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
    WHERE oListedSecurity.HASLEGALNAME = 'Citigroup Inc.'
    GROUP BY oPerson.HASPERSONNAME
    HAVING SUM(oHolding.HASCOUNT) &lt; (
        SELECT SUM(oInnerSecuritiesTransaction.HASCOUNT) AS AggResult1
        FROM [{{schema}}].[SECURITIESTRANSACTION] oInnerSecuritiesTransaction
        INNER JOIN [{{schema}}].[FINANCIALSERVICEACCOUNT] FinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
        INNER JOIN [{{schema}}].[PERSON] oInnerPerson ON FinancialServiceAccount1.ISOWNEDBY=oInnerPerson.PERSONID
        INNER JOIN [{{schema}}].[LISTEDSECURITY] oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
        WHERE oInnerPerson.HASPERSONNAME = 'Aad Heyker'
    )
  </select>
</mapper>
```

FILE: Fiben158.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben158 {
    List<Map<String, Object>> fiben158();
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not available to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, taken from the namespace of the input C# files, instead of the example name Shop.",
    "The mapper name is Fiben158, taken from the file name Fiben158.sql; the mapper namespace is Fiben.Fiben158 and the interface is Fiben.Fiben158.",
    "The query method is named fiben158, as the caller requires, and takes no parameters because the source query has no parameters; its two literals ('Citigroup Inc.', 'Aad Heyker') stay inline in the SQL.",
    "The query returns a projection, so the select uses resultType=\"map\" and the interface returns List<Map<String, Object>>; MyBatis keys the maps by the column labels AggResult1 and oPerson_hasPersonName.",
    "The table references are written as [{{schema}}].[TABLE] in the SQL text, which is the schema placeholder in bracketed form; the SQL is otherwise the source T-SQL unchanged.",
    "The less-than operator in the HAVING clause is written as &lt; so that the XML mapper document is well-formed.",
    "The DATETIME2 columns map to java.time.LocalDateTime, and the nullable numeric and text columns map to boxed types (Long, Integer, Double, String) in the domain classes, following the C# nullability of the input.",
    "The mapper documents use the public DTD identifier of the MyBatis 3 mapper document, so that MyBatis resolves the DTD locally without network access.",
    "The source query was not executed, so the equivalence of the result rows rests on the translation being textually identical apart from the schema placeholder and the XML escaping."
  ]
}
```