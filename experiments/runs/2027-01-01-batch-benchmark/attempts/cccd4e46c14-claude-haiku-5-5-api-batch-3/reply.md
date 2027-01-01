FILE: CORPORATION.java | JavaEntity
```java
package Fiben;

public class CORPORATION {

    private long CORPORATIONID;

    private Long ISCLASSIFIEDBY;

    private Long ISDOMICILEDIN;

    private String HASTICKERSYMBOL;

    private String HASLEGALNAME;

    public long getCORPORATIONID() {
        return CORPORATIONID;
    }

    public void setCORPORATIONID(long CORPORATIONID) {
        this.CORPORATIONID = CORPORATIONID;
    }

    public Long getISCLASSIFIEDBY() {
        return ISCLASSIFIEDBY;
    }

    public void setISCLASSIFIEDBY(Long ISCLASSIFIEDBY) {
        this.ISCLASSIFIEDBY = ISCLASSIFIEDBY;
    }

    public Long getISDOMICILEDIN() {
        return ISDOMICILEDIN;
    }

    public void setISDOMICILEDIN(Long ISDOMICILEDIN) {
        this.ISDOMICILEDIN = ISDOMICILEDIN;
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

FILE: ELEMENTOFFINANCIALSTATEMENT.java | JavaEntity
```java
package Fiben;

import java.time.LocalDate;

public class ELEMENTOFFINANCIALSTATEMENT {

    private long ELEMENTOFFINANCIALSTATEMENTID;

    private Long HASMETRICYEARCALENDAR;

    private LocalDate HASMETRICSTARTDATE;

    private String HASDOCUMENTTYPE;

    private String HASMETRICENDQUARTER;

    private String HASUNIT;

    private String APPLICABLEPERIOD;

    private String HASUNIQUEIDENTIFIER;

    private LocalDate HASMETRICENDDATE;

    private String ISCOMPUTED;

    private Double HASMETRICVALUE;

    private Long HASMETRICYEARFISCAL;

    private String HASURL;

    private String HASMETRICCONTEXTDIMENSIONS;

    private String HASMETRICSTARTQUARTER;

    public long getELEMENTOFFINANCIALSTATEMENTID() {
        return ELEMENTOFFINANCIALSTATEMENTID;
    }

    public void setELEMENTOFFINANCIALSTATEMENTID(long ELEMENTOFFINANCIALSTATEMENTID) {
        this.ELEMENTOFFINANCIALSTATEMENTID = ELEMENTOFFINANCIALSTATEMENTID;
    }

    public Long getHASMETRICYEARCALENDAR() {
        return HASMETRICYEARCALENDAR;
    }

    public void setHASMETRICYEARCALENDAR(Long HASMETRICYEARCALENDAR) {
        this.HASMETRICYEARCALENDAR = HASMETRICYEARCALENDAR;
    }

    public LocalDate getHASMETRICSTARTDATE() {
        return HASMETRICSTARTDATE;
    }

    public void setHASMETRICSTARTDATE(LocalDate HASMETRICSTARTDATE) {
        this.HASMETRICSTARTDATE = HASMETRICSTARTDATE;
    }

    public String getHASDOCUMENTTYPE() {
        return HASDOCUMENTTYPE;
    }

    public void setHASDOCUMENTTYPE(String HASDOCUMENTTYPE) {
        this.HASDOCUMENTTYPE = HASDOCUMENTTYPE;
    }

    public String getHASMETRICENDQUARTER() {
        return HASMETRICENDQUARTER;
    }

    public void setHASMETRICENDQUARTER(String HASMETRICENDQUARTER) {
        this.HASMETRICENDQUARTER = HASMETRICENDQUARTER;
    }

    public String getHASUNIT() {
        return HASUNIT;
    }

    public void setHASUNIT(String HASUNIT) {
        this.HASUNIT = HASUNIT;
    }

    public String getAPPLICABLEPERIOD() {
        return APPLICABLEPERIOD;
    }

    public void setAPPLICABLEPERIOD(String APPLICABLEPERIOD) {
        this.APPLICABLEPERIOD = APPLICABLEPERIOD;
    }

    public String getHASUNIQUEIDENTIFIER() {
        return HASUNIQUEIDENTIFIER;
    }

    public void setHASUNIQUEIDENTIFIER(String HASUNIQUEIDENTIFIER) {
        this.HASUNIQUEIDENTIFIER = HASUNIQUEIDENTIFIER;
    }

    public LocalDate getHASMETRICENDDATE() {
        return HASMETRICENDDATE;
    }

    public void setHASMETRICENDDATE(LocalDate HASMETRICENDDATE) {
        this.HASMETRICENDDATE = HASMETRICENDDATE;
    }

    public String getISCOMPUTED() {
        return ISCOMPUTED;
    }

    public void setISCOMPUTED(String ISCOMPUTED) {
        this.ISCOMPUTED = ISCOMPUTED;
    }

    public Double getHASMETRICVALUE() {
        return HASMETRICVALUE;
    }

    public void setHASMETRICVALUE(Double HASMETRICVALUE) {
        this.HASMETRICVALUE = HASMETRICVALUE;
    }

    public Long getHASMETRICYEARFISCAL() {
        return HASMETRICYEARFISCAL;
    }

    public void setHASMETRICYEARFISCAL(Long HASMETRICYEARFISCAL) {
        this.HASMETRICYEARFISCAL = HASMETRICYEARFISCAL;
    }

    public String getHASURL() {
        return HASURL;
    }

    public void setHASURL(String HASURL) {
        this.HASURL = HASURL;
    }

    public String getHASMETRICCONTEXTDIMENSIONS() {
        return HASMETRICCONTEXTDIMENSIONS;
    }

    public void setHASMETRICCONTEXTDIMENSIONS(String HASMETRICCONTEXTDIMENSIONS) {
        this.HASMETRICCONTEXTDIMENSIONS = HASMETRICCONTEXTDIMENSIONS;
    }

    public String getHASMETRICSTARTQUARTER() {
        return HASMETRICSTARTQUARTER;
    }

    public void setHASMETRICSTARTQUARTER(String HASMETRICSTARTQUARTER) {
        this.HASMETRICSTARTQUARTER = HASMETRICSTARTQUARTER;
    }
}
```

FILE: ELEMENTSOFFINANCIALREPORT.java | JavaEntity
```java
package Fiben;

public class ELEMENTSOFFINANCIALREPORT {

    private long ELEMENTSOFFINANCIALREPORTID;

    private Long ISMEMBEROF;

    public long getELEMENTSOFFINANCIALREPORTID() {
        return ELEMENTSOFFINANCIALREPORTID;
    }

    public void setELEMENTSOFFINANCIALREPORTID(long ELEMENTSOFFINANCIALREPORTID) {
        this.ELEMENTSOFFINANCIALREPORTID = ELEMENTSOFFINANCIALREPORTID;
    }

    public Long getISMEMBEROF() {
        return ISMEMBEROF;
    }

    public void setISMEMBEROF(Long ISMEMBEROF) {
        this.ISMEMBEROF = ISMEMBEROF;
    }
}
```

FILE: FINANCIALREPORT.java | JavaEntity
```java
package Fiben;

public class FINANCIALREPORT {

    private long FINANCIALREPORTID;

    private Long ISPROVIDEDBY;

    private String HASUNIQUEIDENTIFIER;

    public long getFINANCIALREPORTID() {
        return FINANCIALREPORTID;
    }

    public void setFINANCIALREPORTID(long FINANCIALREPORTID) {
        this.FINANCIALREPORTID = FINANCIALREPORTID;
    }

    public Long getISPROVIDEDBY() {
        return ISPROVIDEDBY;
    }

    public void setISPROVIDEDBY(Long ISPROVIDEDBY) {
        this.ISPROVIDEDBY = ISPROVIDEDBY;
    }

    public String getHASUNIQUEIDENTIFIER() {
        return HASUNIQUEIDENTIFIER;
    }

    public void setHASUNIQUEIDENTIFIER(String HASUNIQUEIDENTIFIER) {
        this.HASUNIQUEIDENTIFIER = HASUNIQUEIDENTIFIER;
    }
}
```

FILE: INDUSTRYSECTORCLASSIFIER.java | JavaEntity
```java
package Fiben;

public class INDUSTRYSECTORCLASSIFIER {

    private long INDUSTRYSECTORCLASSIFIERID;

    private Long ISDEFINEDBY;

    private String HASUNIQUEIDENTIFIER;

    private String HASDESCRIPTION;

    private String HASNUMERICCODE;

    private String HASFORMALNAME;

    public long getINDUSTRYSECTORCLASSIFIERID() {
        return INDUSTRYSECTORCLASSIFIERID;
    }

    public void setINDUSTRYSECTORCLASSIFIERID(long INDUSTRYSECTORCLASSIFIERID) {
        this.INDUSTRYSECTORCLASSIFIERID = INDUSTRYSECTORCLASSIFIERID;
    }

    public Long getISDEFINEDBY() {
        return ISDEFINEDBY;
    }

    public void setISDEFINEDBY(Long ISDEFINEDBY) {
        this.ISDEFINEDBY = ISDEFINEDBY;
    }

    public String getHASUNIQUEIDENTIFIER() {
        return HASUNIQUEIDENTIFIER;
    }

    public void setHASUNIQUEIDENTIFIER(String HASUNIQUEIDENTIFIER) {
        this.HASUNIQUEIDENTIFIER = HASUNIQUEIDENTIFIER;
    }

    public String getHASDESCRIPTION() {
        return HASDESCRIPTION;
    }

    public void setHASDESCRIPTION(String HASDESCRIPTION) {
        this.HASDESCRIPTION = HASDESCRIPTION;
    }

    public String getHASNUMERICCODE() {
        return HASNUMERICCODE;
    }

    public void setHASNUMERICCODE(String HASNUMERICCODE) {
        this.HASNUMERICCODE = HASNUMERICCODE;
    }

    public String getHASFORMALNAME() {
        return HASFORMALNAME;
    }

    public void setHASFORMALNAME(String HASFORMALNAME) {
        this.HASFORMALNAME = HASFORMALNAME;
    }
}
```

FILE: REVENUE.java | JavaEntity
```java
package Fiben;

public class REVENUE {

    private long REVENUEID;

    private String HASNAME;

    public long getREVENUEID() {
        return REVENUEID;
    }

    public void setREVENUEID(long REVENUEID) {
        this.REVENUEID = REVENUEID;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String HASNAME) {
        this.HASNAME = HASNAME;
    }
}
```

FILE: Fiben233.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben233">

  <select id="fiben233" resultType="map"><![CDATA[
SELECT oIndustrySectorClassifier.HASFORMALNAME AS oIndustrySectorClassifier_hasFormalName, oCorporation.HASLEGALNAME AS oCorporation_hasLegalName, ElementOfFinancialStatement1.HASMETRICVALUE AS oRevenue_hasMetricValue
FROM {{schema}}.REVENUE oRevenue
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oRevenue.REVENUEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
INNER JOIN {{schema}}.INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier ON oCorporation.ISCLASSIFIEDBY=oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
  AND ElementOfFinancialStatement1.HASMETRICVALUE < (
    SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE) AS innerAggResult1
    FROM {{schema}}.REVENUE oInnerRevenue
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 ON oInnerRevenue.REVENUEID=innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF=innerFinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY=oInnerCorporation.CORPORATIONID
    INNER JOIN {{schema}}.INDUSTRYSECTORCLASSIFIER oInnerIndustrySectorClassifier ON oInnerCorporation.ISCLASSIFIEDBY=oInnerIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
    WHERE oIndustrySectorClassifier.HASFORMALNAME = oInnerIndustrySectorClassifier.HASFORMALNAME
      AND innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2017
)
]]></select>

</mapper>
```

FILE: Fiben233.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben233 {

    List<Map<String, Object>> fiben233();
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, because the rules say the package is the namespace of the input where it has one; the literal example 'package Shop;' was not used. The mapper namespace is therefore Fiben.Fiben233 and the interface is Fiben.Fiben233.",
    "The query Fiben233.sql has no parameters, so its mapper method takes none; the method is named fiben233 as the query is named in the rules.",
    "The query returns a projection, so the interface returns List<Map<String, Object>> and the mapper uses resultType=\"map\".",
    "With callSettersOnNulls=false, MyBatis omits a key from a map row when its value is null. Non-null columns keep their keys as the column labels. If the comparison requires keys for null columns, the caller must compare with Map.get, which returns null for both cases.",
    "The SQL text is kept verbatim with the {{schema}} placeholder, and is wrapped in a CDATA section because it contains < and > characters that XML does not allow in element text.",
    "The mapper document declares the MyBatis 3.0 mapper DTD by its public identifier, which MyBatis resolves locally for validation.",
    "Non-null BIGINT columns map to primitive long, nullable BIGINT to Long, nullable FLOAT to Double, nullable DATE to java.time.LocalDate, and nullable NVARCHAR and CHAR to String.",
    "Getters and setters use the property names of the input exactly, so the accessor names keep the upper-case suffixes of the input names.",
    "The input has no mapper file for the entities, so each entity class is translated as a plain bean only; it is not used by any query of the translation because the only query returns a projection.",
    "The caller places the mapper document where MyBatis finds it for the interface Fiben.Fiben233, that is at the resource path Fiben/Fiben233.xml on the class path."
  ]
}
```