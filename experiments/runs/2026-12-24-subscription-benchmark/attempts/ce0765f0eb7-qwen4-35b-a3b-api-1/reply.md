FILE: CORPORATION.java | JavaEntity
```java
package Shop;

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
package Shop;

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
package Shop;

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

FILE: EXPENSE.java | JavaEntity
```java
package Shop;

public class EXPENSE {

    private long EXPENSEID;

    private String HASNAME;

    public long getEXPENSEID() {
        return EXPENSEID;
    }

    public void setEXPENSEID(long EXPENSEID) {
        this.EXPENSEID = EXPENSEID;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String HASNAME) {
        this.HASNAME = HASNAME;
    }
}
```

FILE: FINANCIALREPORT.java | JavaEntity
```java
package Shop;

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

FILE: Fiben224Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben224Mapper">

    <select id="fiben224" resultType="map">
        <![CDATA[
SELECT oElementOfFinancialStatement.HASMETRICYEARFISCAL AS oEXPENSE_hasMetricYearFiscal, oElementOfFinancialStatement.HASMETRICVALUE AS oEXPENSE_hasMetricValue, oElementOfFinancialStatement.HASMETRICSTARTQUARTER AS oElementOfFinancialStatement_hasMetricStartQuarter, oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
FROM {{schema}}.EXPENSE oEXPENSE
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement ON oEXPENSE.EXPENSEID=oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL > (
    SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE) AS innerAggResult1
    FROM {{schema}}.EXPENSE oInnerEXPENSE
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 ON oInnerEXPENSE.EXPENSEID=innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF=innerFinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY=oInnerCorporation.CORPORATIONID
    WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
      AND oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
)
        ]]>
    </select>

</mapper>
```

FILE: Fiben224Mapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben224Mapper {

    List<Map<String, Object>> fiben224();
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
    "The input has no mapper or repository class, so the mapper interface, its namespace (Shop.Fiben224Mapper) and the XML file were named Fiben224Mapper after the source query file Fiben224.sql; the statement id is the query name fiben224 given by the caller.",
    "The domain classes are placed in package Shop as the answer form requires, although the input namespace was Fiben; class names and property names are kept exactly as in the input.",
    "Type mapping of the entities: long -> long, long? -> java.lang.Long, string? -> String, DateOnly? -> java.time.LocalDate, double? -> Double, CHAR(5)/NVARCHAR -> String. These classes carry no MyBatis annotations because the only query returns a projection.",
    "The query has no parameters (the filters 'yearly', 2019, 2017 are literals in the source SQL), so the mapper method takes no argument and no @Param is used; the literals were left inline in the T-SQL text so the same rows are returned.",
    "The SQL text is reproduced verbatim from the source inside a CDATA section, because it contains the '<' character of '<=' which cannot appear as raw XML text; the {{schema}} placeholders are kept on every table reference.",
    "The query returns four aliased columns and no entity, so resultType=\"map\" is used and MyBatis (which reads column labels and has mapUnderscoreToCamelCase=false) produces keys oEXPENSE_hasMetricYearFiscal, oEXPENSE_hasMetricValue, oElementOfFinancialStatement_hasMetricStartQuarter and oCorporation_hasLegalName; the row type is java.util.Map<String, Object>.",
    "No ORDER BY was added, since the source query has none and the row order is not compared.",
    "No type handler, alias, configuration or schema DDL was produced, as required."
  ]
}
```