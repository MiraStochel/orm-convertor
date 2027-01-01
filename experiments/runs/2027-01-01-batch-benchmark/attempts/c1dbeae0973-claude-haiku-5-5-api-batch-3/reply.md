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

FILE: REVENUE.java | JavaEntity
```java
package Shop;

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

FILE: Fiben166.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben166">
  <select id="fiben166" resultType="map">
SELECT MIN(ElementOfFinancialStatement1.HASMETRICVALUE) AS AggResult1, oCorporation.HASLEGALNAME
FROM {{schema}}.REVENUE oRevenue
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oRevenue.REVENUEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL &lt;= 2019
GROUP BY oCorporation.HASLEGALNAME
HAVING MIN(ElementOfFinancialStatement1.HASMETRICVALUE) > (
    SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE) AS innerAggResult1
    FROM {{schema}}.REVENUE oInnerRevenue
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 ON oInnerRevenue.REVENUEID=innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF=innerFinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY=oInnerCorporation.CORPORATIONID
    WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2015
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL &lt;= 2015
)
  </select>
</mapper>
```

FILE: Fiben166.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben166 {
    List<Map<String, Object>> fiben166();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contained no Dapper code, only the five C# entity classes and the query Fiben166.sql; the translation therefore consists of the five entity classes, one mapper document and one mapper interface for the query.",
    "The C# namespace of the entity files is Fiben, but the package was set to Shop as the answer specification literally gives ('package Shop;'); the mapper namespace is therefore Shop.Fiben166.",
    "The mapper and interface are named Fiben166 after the source file Fiben166.sql; the method is named fiben166 after the query name of the input.",
    "The query has no parameters, so the interface method takes no arguments and the mapper select declares no parameterType and no #{...} placeholders.",
    "The result is a projection, so the select uses resultType=\"map\" and the interface returns List<Map<String, Object>>; the column labels AggResult1 and HASLEGALNAME are produced by the SQL as written.",
    "The SQL text is kept as in the input, with {{schema}} written before each table name as in the input (not bracketed); the only change is XML escaping of '<=' as '&lt;='.",
    "The mapper document declares the MyBatis 3.0 mapper DTD public identifier, which MyBatis resolves from its own jar for validation.",
    "Java types follow the C# nullability: non-nullable long stays long, nullable long? becomes Long, double? becomes Double, DateOnly? becomes java.time.LocalDate, and string? becomes String.",
    "Entity property names, including their upper-case spelling, are kept as in the input; getters and setters follow the JavaBean pattern with the same names.",
    "The entity classes are not referenced by the query mapping; they are translated only because every input file must be translated.",
    "No table is created, altered or dropped; the schema placeholder is used as the schema of every table in the SQL text."
  ]
}
```