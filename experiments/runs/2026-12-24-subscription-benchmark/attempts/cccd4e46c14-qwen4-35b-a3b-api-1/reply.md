FILE: CORPORATION.java | JavaEntity
```java
package Shop;

public class CORPORATION
{
    private Long CORPORATIONID;

    private Long ISCLASSIFIEDBY;

    private Long ISDOMICILEDIN;

    private String HASTICKERSYMBOL;

    private String HASLEGALNAME;

    public Long getCORPORATIONID()
    {
        return CORPORATIONID;
    }

    public void setCORPORATIONID(Long CORPORATIONID)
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
    private Long ELEMENTOFFINANCIALSTATEMENTID;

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

    public Long getELEMENTOFFINANCIALSTATEMENTID()
    {
        return ELEMENTOFFINANCIALSTATEMENTID;
    }

    public void setELEMENTOFFINANCIALSTATEMENTID(Long ELEMENTOFFINANCIALSTATEMENTID)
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
    private Long ELEMENTSOFFINANCIALREPORTID;

    private Long ISMEMBEROF;

    public Long getELEMENTSOFFINANCIALREPORTID()
    {
        return ELEMENTSOFFINANCIALREPORTID;
    }

    public void setELEMENTSOFFINANCIALREPORTID(Long ELEMENTSOFFINANCIALREPORTID)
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
    private Long FINANCIALREPORTID;

    private Long ISPROVIDEDBY;

    private String HASUNIQUEIDENTIFIER;

    public Long getFINANCIALREPORTID()
    {
        return FINANCIALREPORTID;
    }

    public void setFINANCIALREPORTID(Long FINANCIALREPORTID)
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

FILE: INDUSTRYSECTORCLASSIFIER.java | JavaEntity
```java
package Shop;

public class INDUSTRYSECTORCLASSIFIER
{
    private Long INDUSTRYSECTORCLASSIFIERID;

    private Long ISDEFINEDBY;

    private String HASUNIQUEIDENTIFIER;

    private String HASDESCRIPTION;

    private String HASNUMERICCODE;

    private String HASFORMALNAME;

    public Long getINDUSTRYSECTORCLASSIFIERID()
    {
        return INDUSTRYSECTORCLASSIFIERID;
    }

    public void setINDUSTRYSECTORCLASSIFIERID(Long INDUSTRYSECTORCLASSIFIERID)
    {
        this.INDUSTRYSECTORCLASSIFIERID = INDUSTRYSECTORCLASSIFIERID;
    }

    public Long getISDEFINEDBY()
    {
        return ISDEFINEDBY;
    }

    public void setISDEFINEDBY(Long ISDEFINEDBY)
    {
        this.ISDEFINEDBY = ISDEFINEDBY;
    }

    public String getHASUNIQUEIDENTIFIER()
    {
        return HASUNIQUEIDENTIFIER;
    }

    public void setHASUNIQUEIDENTIFIER(String HASUNIQUEIDENTIFIER)
    {
        this.HASUNIQUEIDENTIFIER = HASUNIQUEIDENTIFIER;
    }

    public String getHASDESCRIPTION()
    {
        return HASDESCRIPTION;
    }

    public void setHASDESCRIPTION(String HASDESCRIPTION)
    {
        this.HASDESCRIPTION = HASDESCRIPTION;
    }

    public String getHASNUMERICCODE()
    {
        return HASNUMERICCODE;
    }

    public void setHASNUMERICCODE(String HASNUMERICCODE)
    {
        this.HASNUMERICCODE = HASNUMERICCODE;
    }

    public String getHASFORMALNAME()
    {
        return HASFORMALNAME;
    }

    public void setHASFORMALNAME(String HASFORMALNAME)
    {
        this.HASFORMALNAME = HASFORMALNAME;
    }
}
```

FILE: REVENUE.java | JavaEntity
```java
package Shop;

public class REVENUE
{
    private Long REVENUEID;

    private String HASNAME;

    public Long getREVENUEID()
    {
        return REVENUEID;
    }

    public void setREVENUEID(Long REVENUEID)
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

FILE: Fiben233Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben233Mapper">

    <select id="fiben233" resultType="map">
        SELECT oIndustrySectorClassifier.HASFORMALNAME AS oIndustrySectorClassifier_hasFormalName,
               oCorporation.HASLEGALNAME AS oCorporation_hasLegalName,
               ElementOfFinancialStatement1.HASMETRICVALUE AS oRevenue_hasMetricValue
        FROM {{schema}}.REVENUE oRevenue
        INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT ElementOfFinancialStatement1
            ON oRevenue.REVENUEID = ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
        INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1
            ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
        INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1
            ON ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
        INNER JOIN {{schema}}.CORPORATION oCorporation
            ON FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
        INNER JOIN {{schema}}.INDUSTRYSECTORCLASSIFIER oIndustrySectorClassifier
            ON oCorporation.ISCLASSIFIEDBY = oIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
        WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
          AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL &gt;= 2018
          AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL &lt;= 2018
          AND ElementOfFinancialStatement1.HASMETRICVALUE &lt; (
            SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE) AS innerAggResult1
            FROM {{schema}}.REVENUE oInnerRevenue
            INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1
                ON oInnerRevenue.REVENUEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
            INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1
                ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1
                ON innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
            INNER JOIN {{schema}}.CORPORATION oInnerCorporation
                ON innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
            INNER JOIN {{schema}}.INDUSTRYSECTORCLASSIFIER oInnerIndustrySectorClassifier
                ON oInnerCorporation.ISCLASSIFIEDBY = oInnerIndustrySectorClassifier.INDUSTRYSECTORCLASSIFIERID
            WHERE oIndustrySectorClassifier.HASFORMALNAME = oInnerIndustrySectorClassifier.HASFORMALNAME
              AND innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
              AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL &gt;= 2017
              AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL &lt;= 2017
          )
    </select>

</mapper>
```

FILE: Fiben233Mapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben233Mapper
{
    List<Map<String, Object>> fiben233();
}
```

REPORT:

```json
{
  "model": "Qwen (Qwen3-Max), the large language model developed by Alibaba Group",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives no mapper name, only the file Fiben233.sql and the query name fiben233; the mapper interface, its file and the namespace of the mapper document are therefore named Fiben233Mapper (namespace Shop.Fiben233Mapper).",
    "The projection query returns Map rows, so the mapper method is declared List<Map<String, Object>> fiben233(); the map keys are the column labels oIndustrySectorClassifier_hasFormalName, oCorporation_hasLegalName and oRevenue_hasMetricValue exactly as aliased in the SQL.",
    "The query has no parameters, so the interface method takes none and no @Param or #{} placeholder is used; the literals 'yearly', 2018, 2017 are kept as literals in the SQL text.",
    "Type mapping for the domain classes: C# long -> java.lang.Long, long? -> java.lang.Long, double? -> java.lang.Double, DateOnly? -> java.time.LocalDate, string? -> String. Wrapper types are used throughout so that NULL columns do not cause an error, even for the non-nullable key columns.",
    "The domain classes are plain POJOs with private fields, getters and setters and no annotations; the only translated query is a projection, so no <resultMap> and no resultType pointing at a domain class is needed.",
    "The T-SQL text is kept verbatim from the input (same joins, same order, same subquery and its alias innerAggResult1), with {{schema}} prefixed to every table reference; '<', '>' and '>=' are written as XML entities (&lt;, &gt;=) so the text parses against the MyBatis mapper DTD, and the statement is otherwise unchanged.",
    "With the caller's default callSettersOnNulls = false, MyBatis omits a null column value from a map row; this is the stock behaviour of resultType=\"map\" under the stated configuration and is not altered by the translation.",
    "The mapper document declares the standard MyBatis 3 mapper DOCTYPE (public id -//mybatis.org//DTD Mapper 3.0//EN); MyBatis resolves it locally, no network access is performed."
  ]
}
```