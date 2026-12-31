FILE: FINANCIALSERVICEACCOUNT.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class FINANCIALSERVICEACCOUNT
{
    private long FINANCIALSERVICEACCOUNTID;

    private Long ISOWNEDBY;

    private Long ISMANAGEDBY;

    private Integer HASACCOUNTNUMBER;

    private LocalDateTime HASSTARTDATE;

    public long getFINANCIALSERVICEACCOUNTID()
    {
        return FINANCIALSERVICEACCOUNTID;
    }

    public void setFINANCIALSERVICEACCOUNTID(long FINANCIALSERVICEACCOUNTID)
    {
        this.FINANCIALSERVICEACCOUNTID = FINANCIALSERVICEACCOUNTID;
    }

    public Long getISOWNEDBY()
    {
        return ISOWNEDBY;
    }

    public void setISOWNEDBY(Long ISOWNEDBY)
    {
        this.ISOWNEDBY = ISOWNEDBY;
    }

    public Long getISMANAGEDBY()
    {
        return ISMANAGEDBY;
    }

    public void setISMANAGEDBY(Long ISMANAGEDBY)
    {
        this.ISMANAGEDBY = ISMANAGEDBY;
    }

    public Integer getHASACCOUNTNUMBER()
    {
        return HASACCOUNTNUMBER;
    }

    public void setHASACCOUNTNUMBER(Integer HASACCOUNTNUMBER)
    {
        this.HASACCOUNTNUMBER = HASACCOUNTNUMBER;
    }

    public LocalDateTime getHASSTARTDATE()
    {
        return HASSTARTDATE;
    }

    public void setHASSTARTDATE(LocalDateTime HASSTARTDATE)
    {
        this.HASSTARTDATE = HASSTARTDATE;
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

FILE: PERSON.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PERSON
{
    private long PERSONID;

    private Long HASPLACEOFBIRTH;

    private Long HASCITIZENSHIP;

    private String HASGENDER;

    private LocalDateTime HASDATEOFBIRTH;

    private String HASPERSONNAME;

    private String HASLASTNAME;

    private String HASFIRSTNAME;

    private String HASMIDDLENAMEORINITIAL;

    public long getPERSONID()
    {
        return PERSONID;
    }

    public void setPERSONID(long PERSONID)
    {
        this.PERSONID = PERSONID;
    }

    public Long getHASPLACEOFBIRTH()
    {
        return HASPLACEOFBIRTH;
    }

    public void setHASPLACEOFBIRTH(Long HASPLACEOFBIRTH)
    {
        this.HASPLACEOFBIRTH = HASPLACEOFBIRTH;
    }

    public Long getHASCITIZENSHIP()
    {
        return HASCITIZENSHIP;
    }

    public void setHASCITIZENSHIP(Long HASCITIZENSHIP)
    {
        this.HASCITIZENSHIP = HASCITIZENSHIP;
    }

    public String getHASGENDER()
    {
        return HASGENDER;
    }

    public void setHASGENDER(String HASGENDER)
    {
        this.HASGENDER = HASGENDER;
    }

    public LocalDateTime getHASDATEOFBIRTH()
    {
        return HASDATEOFBIRTH;
    }

    public void setHASDATEOFBIRTH(LocalDateTime HASDATEOFBIRTH)
    {
        this.HASDATEOFBIRTH = HASDATEOFBIRTH;
    }

    public String getHASPERSONNAME()
    {
        return HASPERSONNAME;
    }

    public void setHASPERSONNAME(String HASPERSONNAME)
    {
        this.HASPERSONNAME = HASPERSONNAME;
    }

    public String getHASLASTNAME()
    {
        return HASLASTNAME;
    }

    public void setHASLASTNAME(String HASLASTNAME)
    {
        this.HASLASTNAME = HASLASTNAME;
    }

    public String getHASFIRSTNAME()
    {
        return HASFIRSTNAME;
    }

    public void setHASFIRSTNAME(String HASFIRSTNAME)
    {
        this.HASFIRSTNAME = HASFIRSTNAME;
    }

    public String getHASMIDDLENAMEORINITIAL()
    {
        return HASMIDDLENAMEORINITIAL;
    }

    public void setHASMIDDLENAMEORINITIAL(String HASMIDDLENAMEORINITIAL)
    {
        this.HASMIDDLENAMEORINITIAL = HASMIDDLENAMEORINITIAL;
    }
}
```

FILE: SECURITIESTRANSACTION.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class SECURITIESTRANSACTION
{
    private long SECURITIESTRANSACTIONID;

    private Long ISFACILITATEDBY;

    private Long HASPRICE;

    private Long REFERSTO;

    private String HASTYPE;

    private LocalDateTime HASSETTLEMENTDATE;

    private Double HASCOUNT;

    public long getSECURITIESTRANSACTIONID()
    {
        return SECURITIESTRANSACTIONID;
    }

    public void setSECURITIESTRANSACTIONID(long SECURITIESTRANSACTIONID)
    {
        this.SECURITIESTRANSACTIONID = SECURITIESTRANSACTIONID;
    }

    public Long getISFACILITATEDBY()
    {
        return ISFACILITATEDBY;
    }

    public void setISFACILITATEDBY(Long ISFACILITATEDBY)
    {
        this.ISFACILITATEDBY = ISFACILITATEDBY;
    }

    public Long getHASPRICE()
    {
        return HASPRICE;
    }

    public void setHASPRICE(Long HASPRICE)
    {
        this.HASPRICE = HASPRICE;
    }

    public Long getREFERSTO()
    {
        return REFERSTO;
    }

    public void setREFERSTO(Long REFERSTO)
    {
        this.REFERSTO = REFERSTO;
    }

    public String getHASTYPE()
    {
        return HASTYPE;
    }

    public void setHASTYPE(String HASTYPE)
    {
        this.HASTYPE = HASTYPE;
    }

    public LocalDateTime getHASSETTLEMENTDATE()
    {
        return HASSETTLEMENTDATE;
    }

    public void setHASSETTLEMENTDATE(LocalDateTime HASSETTLEMENTDATE)
    {
        this.HASSETTLEMENTDATE = HASSETTLEMENTDATE;
    }

    public Double getHASCOUNT()
    {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double HASCOUNT)
    {
        this.HASCOUNT = HASCOUNT;
    }
}
```

FILE: Fiben115Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben115Mapper">

  <select id="fiben115" resultType="map">
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName,
       oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName,
       oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType,
       oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate,
       oSecuritiesTransaction.HASCOUNT AS oSecuritiesTransaction_hasCount
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oListedSecurity.HASLEGALNAME IN (
    SELECT oInnerListedSecurity.HASLEGALNAME AS oInnerListedSecurity_hasLegalName
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '1'
      AND oInnerPerson.HASPERSONNAME = 'Koji Lucas'
  )
  </select>

</mapper>
```

FILE: Fiben115Mapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben115Mapper
{
    List<Map<String, Object>> fiben115();
}
```

REPORT:

```json
{
  "model": "Claude Opus 5 (claude-opus-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package of the Java translation is Shop as required by the answer form, replacing the C# namespace Fiben; class and property names are kept exactly as in the input.",
    "The mapper is named Fiben115Mapper (file Fiben115Mapper.xml, namespace Shop.Fiben115Mapper, interface Fiben115Mapper.java) because the answer form requires one mapper document and one mapper interface per query and the input query file is Fiben115.sql with the query fiben115.",
    "C# long maps to long for the non-nullable primary keys and to java.lang.Long for the nullable ones; int? maps to java.lang.Integer; double? to java.lang.Double; string? to java.lang.String.",
    "DATETIME2(6) columns (HASSTARTDATE, HASLISTINGDATE, HASDATEOFBIRTH, HASSETTLEMENTDATE) are mapped to java.time.LocalDateTime, which MyBatis 3.5.19 handles with its built-in JSR-310 type handler.",
    "The query fiben115 takes no parameter, so its method takes no argument, the literals '1' and 'Koji Lucas' stay inline in the SQL text and no #{...} placeholder is used; there is therefore no need for the @Param import.",
    "The query returns a projection, so the select uses resultType=\"map\" and the interface method returns List<Map<String, Object>>; with mapUnderscoreToCamelCase = false the map keys are the column labels exactly as the aliases in the SQL (oPerson_hasPersonName, oListedSecurity_hasTickerSymbol, oListedSecurity_hasLegalName, oSecuritiesTransaction_hasType, oSecuritiesTransaction_hasSettlementDate, oSecuritiesTransaction_hasCount).",
    "The four entity classes are translated for completeness; the translated query does not reference them, since the source query returns a projection and not entity rows.",
    "Every table name in the SQL text is qualified with {{schema}} (SECURITIESTRANSACTION, LISTEDSECURITY, FINANCIALSERVICEACCOUNT, PERSON) and the table/column names are left in their original upper case, as T-SQL identifiers are case-insensitive and the collation of the compared NVARCHAR columns is unchanged.",
    "The SQL text of the query is otherwise unchanged, including the redundant alias inside the IN sub-select and the INNER JOIN to oPerson that only restricts rows, so the same rows are returned."
  ]
}
```