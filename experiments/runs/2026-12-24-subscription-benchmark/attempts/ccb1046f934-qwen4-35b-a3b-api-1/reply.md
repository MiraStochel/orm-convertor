FILE: CORPORATION.java | JavaEntity
```java
package Shop;

public class CORPORATION
{
    private long CORPORATIONID;

    private Long ISCLASSIFIEDBY;

    private Long ISDOMICILEDIN;

    private String HASTICKERSYMBOL;

    private String HASLEGALNAME;

    public long getCORPORATIONID()
    {
        return CORPORATIONID;
    }

    public void setCORPORATIONID(long CORPORATIONID)
    {
        this.CORPORATIONID = CORPORATIONID;
    }

    public Long getISCLASSIFIEDBY()
    {
        return ISCLASSIFIEDBY;
    }

    public void setISCLASSIFIEDBY(Long ISCLASSIFIEDBY)
    {
        this.ISCLASSIFIEDBY = ISCLASSIFIEDBY;
    }

    public Long getISDOMICILEDIN()
    {
        return ISDOMICILEDIN;
    }

    public void setISDOMICILEDIN(Long ISDOMICILEDIN)
    {
        this.ISDOMICILEDIN = ISDOMICILEDIN;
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

FILE: ELEMENTOFFINANCIALSTATEMENT.java | JavaEntity
```java
package Shop;

import java.time.LocalDate;

public class ELEMENTOFFINANCIALSTATEMENT
{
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

    public long getELEMENTOFFINANCIALSTATEMENTID()
    {
        return ELEMENTOFFINANCIALSTATEMENTID;
    }

    public void setELEMENTOFFINANCIALSTATEMENTID(long ELEMENTOFFINANCIALSTATEMENTID)
    {
        this.ELEMENTOFFINANCIALSTATEMENTID = ELEMENTOFFINANCIALSTATEMENTID;
    }

    public Long getHASMETRICYEARCALENDAR()
    {
        return HASMETRICYEARCALENDAR;
    }

    public void setHASMETRICYEARCALENDAR(Long HASMETRICYEARCALENDAR)
    {
        this.HASMETRICYEARCALENDAR = HASMETRICYEARCALENDAR;
    }

    public LocalDate getHASMETRICSTARTDATE()
    {
        return HASMETRICSTARTDATE;
    }

    public void setHASMETRICSTARTDATE(LocalDate HASMETRICSTARTDATE)
    {
        this.HASMETRICSTARTDATE = HASMETRICSTARTDATE;
    }

    public String getHASDOCUMENTTYPE()
    {
        return HASDOCUMENTTYPE;
    }

    public void setHASDOCUMENTTYPE(String HASDOCUMENTTYPE)
    {
        this.HASDOCUMENTTYPE = HASDOCUMENTTYPE;
    }

    public String getHASMETRICENDQUARTER()
    {
        return HASMETRICENDQUARTER;
    }

    public void setHASMETRICENDQUARTER(String HASMETRICENDQUARTER)
    {
        this.HASMETRICENDQUARTER = HASMETRICENDQUARTER;
    }

    public String getHASUNIT()
    {
        return HASUNIT;
    }

    public void setHASUNIT(String HASUNIT)
    {
        this.HASUNIT = HASUNIT;
    }

    public String getAPPLICABLEPERIOD()
    {
        return APPLICABLEPERIOD;
    }

    public void setAPPLICABLEPERIOD(String APPLICABLEPERIOD)
    {
        this.APPLICABLEPERIOD = APPLICABLEPERIOD;
    }

    public String getHASUNIQUEIDENTIFIER()
    {
        return HASUNIQUEIDENTIFIER;
    }

    public void setHASUNIQUEIDENTIFIER(String HASUNIQUEIDENTIFIER)
    {
        this.HASUNIQUEIDENTIFIER = HASUNIQUEIDENTIFIER;
    }

    public LocalDate getHASMETRICENDDATE()
    {
        return HASMETRICENDDATE;
    }

    public void setHASMETRICENDDATE(LocalDate HASMETRICENDDATE)
    {
        this.HASMETRICENDDATE = HASMETRICENDDATE;
    }

    public String getISCOMPUTED()
    {
        return ISCOMPUTED;
    }

    public void setISCOMPUTED(String ISCOMPUTED)
    {
        this.ISCOMPUTED = ISCOMPUTED;
    }

    public Double getHASMETRICVALUE()
    {
        return HASMETRICVALUE;
    }

    public void setHASMETRICVALUE(Double HASMETRICVALUE)
    {
        this.HASMETRICVALUE = HASMETRICVALUE;
    }

    public Long getHASMETRICYEARFISCAL()
    {
        return HASMETRICYEARFISCAL;
    }

    public void setHASMETRICYEARFISCAL(Long HASMETRICYEARFISCAL)
    {
        this.HASMETRICYEARFISCAL = HASMETRICYEARFISCAL;
    }

    public String getHASURL()
    {
        return HASURL;
    }

    public void setHASURL(String HASURL)
    {
        this.HASURL = HASURL;
    }

    public String getHASMETRICCONTEXTDIMENSIONS()
    {
        return HASMETRICCONTEXTDIMENSIONS;
    }

    public void setHASMETRICCONTEXTDIMENSIONS(String HASMETRICCONTEXTDIMENSIONS)
    {
        this.HASMETRICCONTEXTDIMENSIONS = HASMETRICCONTEXTDIMENSIONS;
    }

    public String getHASMETRICSTARTQUARTER()
    {
        return HASMETRICSTARTQUARTER;
    }

    public void setHASMETRICSTARTQUARTER(String HASMETRICSTARTQUARTER)
    {
        this.HASMETRICSTARTQUARTER = HASMETRICSTARTQUARTER;
    }
}
```

FILE: ELEMENTSOFFINANCIALREPORT.java | JavaEntity
```java
package Shop;

public class ELEMENTSOFFINANCIALREPORT
{
    private long ELEMENTSOFFINANCIALREPORTID;

    private Long ISMEMBEROF;

    public long getELEMENTSOFFINANCIALREPORTID()
    {
        return ELEMENTSOFFINANCIALREPORTID;
    }

    public void setELEMENTSOFFINANCIALREPORTID(long ELEMENTSOFFINANCIALREPORTID)
    {
        this.ELEMENTSOFFINANCIALREPORTID = ELEMENTSOFFINANCIALREPORTID;
    }

    public Long getISMEMBEROF()
    {
        return ISMEMBEROF;
    }

    public void setISMEMBEROF(Long ISMEMBEROF)
    {
        this.ISMEMBEROF = ISMEMBEROF;
    }
}
```

FILE: FINANCIALREPORT.java | JavaEntity
```java
package Shop;

public class FINANCIALREPORT
{
    private long FINANCIALREPORTID;

    private Long ISPROVIDEDBY;

    private String HASUNIQUEIDENTIFIER;

    public long getFINANCIALREPORTID()
    {
        return FINANCIALREPORTID;
    }

    public void setFINANCIALREPORTID(long FINANCIALREPORTID)
    {
        this.FINANCIALREPORTID = FINANCIALREPORTID;
    }

    public Long getISPROVIDEDBY()
    {
        return ISPROVIDEDBY;
    }

    public void setISPROVIDEDBY(Long ISPROVIDEDBY)
    {
        this.ISPROVIDEDBY = ISPROVIDEDBY;
    }

    public String getHASUNIQUEIDENTIFIER()
    {
        return HASUNIQUEIDENTIFIER;
    }

    public void setHASUNIQUEIDENTIFIER(String HASUNIQUEIDENTIFIER)
    {
        this.HASUNIQUEIDENTIFIER = HASUNIQUEIDENTIFIER;
    }
}
```

FILE: REVENUE.java | JavaEntity
```java
package Shop;

public class REVENUE
{
    private long REVENUEID;

    private String HASNAME;

    public long getREVENUEID()
    {
        return REVENUEID;
    }

    public void setREVENUEID(long REVENUEID)
    {
        this.REVENUEID = REVENUEID;
    }

    public String getHASNAME()
    {
        return HASNAME;
    }

    public void setHASNAME(String HASNAME)
    {
        this.HASNAME = HASNAME;
    }
}
```

FILE: Fiben169Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben169Mapper">

    <select id="fiben169" resultType="map">
        <![CDATA[
SELECT AVG(ElementOfFinancialStatement1.HASMETRICVALUE) AS AggResult1, oCorporation.HASLEGALNAME
FROM {{schema}}.REVENUE oRevenue
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oRevenue.REVENUEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2020
GROUP BY oCorporation.HASLEGALNAME
HAVING AVG(ElementOfFinancialStatement1.HASMETRICVALUE) < (
    SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE) AS oInnerAggResult1
    FROM {{schema}}.REVENUE oInnerRevenue
    INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 ON oInnerRevenue.REVENUEID=innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF=innerFinancialReport1.FINANCIALREPORTID
    INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY=oInnerCorporation.CORPORATIONID
    WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND oInnerCorporation.HASLEGALNAME = 'Adobe'
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2020
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
)
        ]]>
    </select>

</mapper>
```

FILE: Fiben169Mapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben169Mapper
{
    List<Map<String, Object>> fiben169();
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this assistant interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The domain classes are placed in the package 'Shop', as the answer form states explicitly, even though the input files carry the namespace 'Fiben'; the class names, property names and their order are kept exactly as in the input.",
    "C# 'long' (non-nullable) is mapped to the primitive 'long' and 'long?' to the boxed 'Long'; 'double?' to 'Double'; 'string?' to 'String'; 'DateOnly?' to 'java.time.LocalDate' (the SQL Server DATE column type).",
    "No mapper name existed in the input, so the mapper interface, its source file and the mapper document are named after the query source file: Fiben169Mapper / Fiben169Mapper.java / Fiben169Mapper.xml, with namespace 'Shop.Fiben169Mapper' and statement id 'fiben169'.",
    "The source query contains only literals ('yearly', 2016, 2020, 'Adobe', 2018) and no parameters, so the mapper method takes no argument, no #{} placeholder and no @Param appears; the T-SQL is reproduced verbatim, with '{{schema}}' in front of every table name.",
    "The SQL text is wrapped in a CDATA section so that the '<' and '<=' operators need no entity escaping; the resulting SQL sent to the driver is identical to the input.",
    "The query is a projection, so the statement uses resultType=\"map\"; with mapUnderscoreToCamelCase = false the map keys are the column labels as returned by SQL Server, i.e. 'AggResult1' and 'HASLEGALNAME', exactly as the caller reads them.",
    "The entity classes are not used by this statement (it selects only a projection), but they are translated anyway because the input contains them; they carry no annotations and are not referenced by any result map.",
    "AVG over the FLOAT column HASMETRICVALUE is left as in the source (no CAST added), so the returned numeric value has the same SQL Server type in both versions.",
    "The mapper document declares the standard MyBatis 3 mapper DOCTYPE ('-//mybatis.org//DTD Mapper 3.0//EN') so that it validates against the document type MyBatis resolves locally."
  ]
}
```