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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben224Mapper">
    <select id="fiben224" resultType="map">
        SELECT oElementOfFinancialStatement.HASMETRICYEARFISCAL AS oEXPENSE_hasMetricYearFiscal,
               oElementOfFinancialStatement.HASMETRICVALUE AS oEXPENSE_hasMetricValue,
               oElementOfFinancialStatement.HASMETRICSTARTQUARTER AS oElementOfFinancialStatement_hasMetricStartQuarter,
               oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
        FROM {{schema}}.EXPENSE oEXPENSE
        INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement
            ON oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
        INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1
            ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
        INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1
            ON ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
        INNER JOIN {{schema}}.CORPORATION oCorporation
            ON FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
        WHERE oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
          AND oElementOfFinancialStatement.HASMETRICYEARFISCAL &gt;= 2019
          AND oElementOfFinancialStatement.HASMETRICYEARFISCAL &lt;= 2019
          AND oElementOfFinancialStatement.HASMETRICYEARFISCAL &gt; (
              SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE) AS innerAggResult1
              FROM {{schema}}.EXPENSE oInnerEXPENSE
              INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1
                  ON oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
              INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1
                  ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
              INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1
                  ON innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
              INNER JOIN {{schema}}.CORPORATION oInnerCorporation
                  ON innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
              WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
                AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL &gt;= 2017
                AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL &lt;= 2019
                AND oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
          )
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
  "model": "OpenAI ChatGPT (exact model name and version not exposed by this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal Java package Shop was used as required by the output specification, despite the input C# namespace being Fiben.",
    "The mapper interface was named Fiben224Mapper, with namespace Shop.Fiben224Mapper, because the input supplies only the query name fiben224 and file name Fiben224.sql.",
    "Nullable C# DateOnly was represented by java.time.LocalDate; nullable C# long and double were represented by Long and Double.",
    "The T-SQL query text and table/column references were preserved; comparison operators were XML-escaped without changing the SQL.",
    "Projection rows are returned as List<Map<String, Object>> with resultType=\"map\", matching the caller's column-label access."
  ]
}
```