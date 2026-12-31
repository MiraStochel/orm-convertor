FILE: FINANCIALSERVICEACCOUNT.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class FINANCIALSERVICEACCOUNT {

    private Long FINANCIALSERVICEACCOUNTID;

    private Long ISOWNEDBY;

    private Long ISMANAGEDBY;

    private Integer HASACCOUNTNUMBER;

    private LocalDateTime HASSTARTDATE;

    public Long getFINANCIALSERVICEACCOUNTID() {
        return FINANCIALSERVICEACCOUNTID;
    }

    public void setFINANCIALSERVICEACCOUNTID(Long FINANCIALSERVICEACCOUNTID) {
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
package Shop;

import java.time.LocalDateTime;

public class LISTEDSECURITY {

    private Long LISTEDSECURITYID;

    private Long HASLASTTRADEDVALUE;

    private LocalDateTime HASLISTINGDATE;

    private String HASTICKERSYMBOL;

    private String HASLEGALNAME;

    public Long getLISTEDSECURITYID() {
        return LISTEDSECURITYID;
    }

    public void setLISTEDSECURITYID(Long LISTEDSECURITYID) {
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
package Shop;

import java.time.LocalDateTime;

public class PERSON {

    private Long PERSONID;

    private Long HASPLACEOFBIRTH;

    private Long HASCITIZENSHIP;

    private String HASGENDER;

    private LocalDateTime HASDATEOFBIRTH;

    private String HASPERSONNAME;

    private String HASLASTNAME;

    private String HASFIRSTNAME;

    private String HASMIDDLENAMEORINITIAL;

    public Long getPERSONID() {
        return PERSONID;
    }

    public void setPERSONID(Long PERSONID) {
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
package Shop;

import java.time.LocalDateTime;

public class SECURITIESTRANSACTION {

    private Long SECURITIESTRANSACTIONID;

    private Long ISFACILITATEDBY;

    private Long HASPRICE;

    private Long REFERSTO;

    private String HASTYPE;

    private LocalDateTime HASSETTLEMENTDATE;

    private Double HASCOUNT;

    public Long getSECURITIESTRANSACTIONID() {
        return SECURITIESTRANSACTIONID;
    }

    public void setSECURITIESTRANSACTIONID(Long SECURITIESTRANSACTIONID) {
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

FILE: Fiben182Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben182Mapper">

    <select id="fiben182" resultType="map">
        SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName,
               oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol,
               oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName,
               oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType,
               oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate
        FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
        INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity
            ON oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
        INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount
            ON oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
        INNER JOIN {{schema}}.PERSON oPerson
            ON oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
        WHERE oSecuritiesTransaction.HASTYPE = '1'
          AND oSecuritiesTransaction.HASSETTLEMENTDATE &gt;= '2015-01-01 00:00:00.000'
          AND oSecuritiesTransaction.HASSETTLEMENTDATE &lt;= '2018-12-31 23:59:00.000'
          AND oListedSecurity.HASTICKERSYMBOL IN (
            SELECT oInnerListedSecurity.HASTICKERSYMBOL AS oInnerListedSecurity_hasTickerSymbol
            FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
            INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity
                ON oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
            INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount
                ON oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            INNER JOIN {{schema}}.PERSON oInnerPerson
                ON oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
            WHERE oInnerSecuritiesTransaction.HASTYPE = '2'
              AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE &gt;= '2015-01-01 00:00:00.000'
              AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE &lt;= '2018-12-31 23:59:00.000'
              AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
          )
    </select>

</mapper>
```

FILE: Fiben182Mapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben182Mapper {

    List<Map<String, Object>> fiben182();
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is replaced by the required package Shop for the domain classes; the mapper interface and its document use that same package.",
    "The mapper interface and its document are named Fiben182Mapper (file Fiben182Mapper.java / Fiben182Mapper.xml), after the source query file Fiben182.sql; the statement id keeps the source method name fiben182 exactly.",
    "The query has no parameters: the literals '1', '2', '2015-01-01 00:00:00.000' and '2018-12-31 23:59:00.000' are constants in the source SQL, so they are kept inline as string literals rather than turned into #{} parameters, which is what makes the same rows come back.",
    "The column aliases are left unquoted and in the source's exact mixed case (oPerson_hasPersonName, oListedSecurity_hasTickerSymbol, oListedSecurity_hasLegalName, oSecuritiesTransaction_hasType, oSecuritiesTransaction_hasSettlementDate) so that SQL Server returns those labels as the keys of the resultType=\"map\" rows; the < is written as &lt; and the > as &gt; in the XML for well-formedness, which does not change the SQL text.",
    "resultType=\"map\" is used because the query returns a projection; no domain class is referenced by the statement.",
    "For the domain classes: long and long? are mapped to java.lang.Long (boxed, so a null column can be held), int? to java.lang.Integer, double? to java.lang.Double, string? to java.lang.String and DateTime/DateTime? to java.time.LocalDateTime, for which MyBatis ships a built-in type handler; the field names keep the source spelling exactly.",
    "Getters and setters follow the source property names verbatim (for example getHASPERSONNAME / setHASPERSONNAME) with no annotations and no MyBatis result maps, since the only query returns a map.",
    "Every table reference is qualified with {{schema}} regardless of whether the input wrote it, as required."
  ]
}
```