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

FILE: Fiben233Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben233Mapper">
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

FILE: Fiben233Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben233Mapper {

    List<Map<String, Object>> fiben233();
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached interface note identifying the user's account (ignored, not used in the translation)",
    "An interface-supplied environment description (working directory, platform, shell, OS version, current date, model identity); ignored except for the model name reported here"
  ],
  "assumptions": [
    "The package of all Java files is `Fiben`, the namespace of the input, spelled as the input spells it.",
    "The mapper interface is named `Fiben233Mapper` (namespace `Fiben.Fiben233Mapper`), with the single method `fiben233`, named after the query file Fiben233.sql in the lower-case spelling the caller uses.",
    "The query has no parameters, so the mapper method takes no argument and `org.apache.ibatis.annotations.Param` is not imported.",
    "The SQL text is kept verbatim inside a CDATA section because it contains `<`, `<=` and `>=`; `{{schema}}` is written as the schema of every table, as in the input.",
    "The projection is returned as `List<Map<String, Object>>` with `resultType=\"map\"`; the keys are the column labels exactly as written in the SELECT list (`oIndustrySectorClassifier_hasFormalName`, `oCorporation_hasLegalName`, `oRevenue_hasMetricValue`).",
    "With `callSettersOnNulls=false`, a NULL column is absent from the row map, so reading its key yields null. No row can be entirely NULL, because the predicate `HASMETRICVALUE < (...)` guarantees a non-null `oRevenue_hasMetricValue` in every returned row, so MyBatis never returns a null row.",
    "Type mapping of the domain classes: `long` -> `long`, `long?` -> `Long`, `double?` -> `Double`, `string?` -> `String`, `DateOnly?` -> `java.time.LocalDate`.",
    "Property names are kept in upper case as in the input; getters and setters are `getXXX`/`setXXX` with the upper-case name, which MyBatis resolves to the same upper-case property name.",
    "The mapper DOCTYPE uses the MyBatis 3 mapper DTD public identifier, which MyBatis resolves from its own jar without network access."
  ]
}
```