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

FILE: Fiben166Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben166Mapper">

    <select id="fiben166" resultType="map">
        <![CDATA[
SELECT MIN(ElementOfFinancialStatement1.HASMETRICVALUE) AS AggResult1, oCorporation.HASLEGALNAME
FROM {{schema}}.REVENUE oRevenue
INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1 ON oRevenue.REVENUEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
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
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2015
)
        ]]>
    </select>

</mapper>
```

FILE: Fiben166Mapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben166Mapper
{
    List<Map<String, Object>> fiben166();
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as supplied by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the task text fixes the package of every class and interface as `Shop`, so `package Shop;` was used although the input namespace is `Fiben`; the mapper namespace is therefore `Shop.Fiben166Mapper`.",
    "Mapper name: the input query file is `Fiben166.sql`, so the mapper interface and its document are named `Fiben166Mapper` (Fiben166Mapper.java / Fiben166Mapper.xml); the statement id is the called method name `fiben166`.",
    "Type mapping of the domain classes: C# `long` (non-nullable) -> `long`, `long?` -> `java.lang.Long`, `double?` -> `java.lang.Double`, `string?` -> `java.lang.String`, `DateOnly?` -> `java.time.LocalDate` (handled by the built-in LocalDateTypeHandler). Property names and getter/setter spellings keep the input's all-uppercase naming (e.g. getCORPORATIONID/setCORPORATIONID).",
    "The query `fiben166` has no parameters in the source SQL (the literals 'yearly', 2016, 2019, 2015 are hard-coded in the generated T-SQL), so the method takes no argument, no `@Param` is used and the SQL text contains no `#{}` placeholders; the statement text is otherwise reproduced verbatim, including aliases, joins, GROUP BY, HAVING and the correlated scalar sub-query, with `{{schema}}` prefixed to every table.",
    "The result is a projection: `resultType=\"map\"` (MyBatis' built-in alias for java.util.Map) so the returned row keys are the column labels `AggResult1` and `HASLEGALNAME` exactly as the source aliases them; MIN() returns a float/double value for HASMETRICVALUE and the second column is the nvarchar HASLEGALNAME.",
    "With `callSettersOnNulls=false`, a row whose HASLEGALNAME is NULL would carry only the `AggResult1` key in the map; this is the default MyBatis behaviour under the caller's stated configuration and no configuration was added.",
    "The mapper document declares the MyBatis 3 mapper DOCTYPE (resolved locally by MyBatis' entity resolver, so no external fetch is needed for validation) and wraps the SQL in a CDATA section so the `<=` operators need no escaping; no mybatis-config, no type aliases, no result maps and no DDL are produced.",
    "No tools, no web access and no context beyond this message were used; no external context (memory, saved facts, custom instructions, project or files) was supplied to the interface."
  ]
}
```