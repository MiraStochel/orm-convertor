FILE: CORPORATION.java | JavaEntity
```java
package Fiben;

public class CORPORATION {
    private long CORPORATIONID;
    private Long ISCLASSIFIEDBY;
    private Long ISDOMICILEDIN;
    private String HASTICKERSYMBOL;
    private String HASLEGALNAME;

    public long getCORPORATIONID() { return CORPORATIONID; }
    public void setCORPORATIONID(long CORPORATIONID) { this.CORPORATIONID = CORPORATIONID; }

    public Long getISCLASSIFIEDBY() { return ISCLASSIFIEDBY; }
    public void setISCLASSIFIEDBY(Long ISCLASSIFIEDBY) { this.ISCLASSIFIEDBY = ISCLASSIFIEDBY; }

    public Long getISDOMICILEDIN() { return ISDOMICILEDIN; }
    public void setISDOMICILEDIN(Long ISDOMICILEDIN) { this.ISDOMICILEDIN = ISDOMICILEDIN; }

    public String getHASTICKERSYMBOL() { return HASTICKERSYMBOL; }
    public void setHASTICKERSYMBOL(String HASTICKERSYMBOL) { this.HASTICKERSYMBOL = HASTICKERSYMBOL; }

    public String getHASLEGALNAME() { return HASLEGALNAME; }
    public void setHASLEGALNAME(String HASLEGALNAME) { this.HASLEGALNAME = HASLEGALNAME; }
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

    public long getELEMENTOFFINANCIALSTATEMENTID() { return ELEMENTOFFINANCIALSTATEMENTID; }
    public void setELEMENTOFFINANCIALSTATEMENTID(long ELEMENTOFFINANCIALSTATEMENTID) { this.ELEMENTOFFINANCIALSTATEMENTID = ELEMENTOFFINANCIALSTATEMENTID; }

    public Long getHASMETRICYEARCALENDAR() { return HASMETRICYEARCALENDAR; }
    public void setHASMETRICYEARCALENDAR(Long HASMETRICYEARCALENDAR) { this.HASMETRICYEARCALENDAR = HASMETRICYEARCALENDAR; }

    public LocalDate getHASMETRICSTARTDATE() { return HASMETRICSTARTDATE; }
    public void setHASMETRICSTARTDATE(LocalDate HASMETRICSTARTDATE) { this.HASMETRICSTARTDATE = HASMETRICSTARTDATE; }

    public String getHASDOCUMENTTYPE() { return HASDOCUMENTTYPE; }
    public void setHASDOCUMENTTYPE(String HASDOCUMENTTYPE) { this.HASDOCUMENTTYPE = HASDOCUMENTTYPE; }

    public String getHASMETRICENDQUARTER() { return HASMETRICENDQUARTER; }
    public void setHASMETRICENDQUARTER(String HASMETRICENDQUARTER) { this.HASMETRICENDQUARTER = HASMETRICENDQUARTER; }

    public String getHASUNIT() { return HASUNIT; }
    public void setHASUNIT(String HASUNIT) { this.HASUNIT = HASUNIT; }

    public String getAPPLICABLEPERIOD() { return APPLICABLEPERIOD; }
    public void setAPPLICABLEPERIOD(String APPLICABLEPERIOD) { this.APPLICABLEPERIOD = APPLICABLEPERIOD; }

    public String getHASUNIQUEIDENTIFIER() { return HASUNIQUEIDENTIFIER; }
    public void setHASUNIQUEIDENTIFIER(String HASUNIQUEIDENTIFIER) { this.HASUNIQUEIDENTIFIER = HASUNIQUEIDENTIFIER; }

    public LocalDate getHASMETRICENDDATE() { return HASMETRICENDDATE; }
    public void setHASMETRICENDDATE(LocalDate HASMETRICENDDATE) { this.HASMETRICENDDATE = HASMETRICENDDATE; }

    public String getISCOMPUTED() { return ISCOMPUTED; }
    public void setISCOMPUTED(String ISCOMPUTED) { this.ISCOMPUTED = ISCOMPUTED; }

    public Double getHASMETRICVALUE() { return HASMETRICVALUE; }
    public void setHASMETRICVALUE(Double HASMETRICVALUE) { this.HASMETRICVALUE = HASMETRICVALUE; }

    public Long getHASMETRICYEARFISCAL() { return HASMETRICYEARFISCAL; }
    public void setHASMETRICYEARFISCAL(Long HASMETRICYEARFISCAL) { this.HASMETRICYEARFISCAL = HASMETRICYEARFISCAL; }

    public String getHASURL() { return HASURL; }
    public void setHASURL(String HASURL) { this.HASURL = HASURL; }

    public String getHASMETRICCONTEXTDIMENSIONS() { return HASMETRICCONTEXTDIMENSIONS; }
    public void setHASMETRICCONTEXTDIMENSIONS(String HASMETRICCONTEXTDIMENSIONS) { this.HASMETRICCONTEXTDIMENSIONS = HASMETRICCONTEXTDIMENSIONS; }

    public String getHASMETRICSTARTQUARTER() { return HASMETRICSTARTQUARTER; }
    public void setHASMETRICSTARTQUARTER(String HASMETRICSTARTQUARTER) { this.HASMETRICSTARTQUARTER = HASMETRICSTARTQUARTER; }
}
```

FILE: ELEMENTSOFFINANCIALREPORT.java | JavaEntity
```java
package Fiben;

public class ELEMENTSOFFINANCIALREPORT {
    private long ELEMENTSOFFINANCIALREPORTID;
    private Long ISMEMBEROF;

    public long getELEMENTSOFFINANCIALREPORTID() { return ELEMENTSOFFINANCIALREPORTID; }
    public void setELEMENTSOFFINANCIALREPORTID(long ELEMENTSOFFINANCIALREPORTID) { this.ELEMENTSOFFINANCIALREPORTID = ELEMENTSOFFINANCIALREPORTID; }

    public Long getISMEMBEROF() { return ISMEMBEROF; }
    public void setISMEMBEROF(Long ISMEMBEROF) { this.ISMEMBEROF = ISMEMBEROF; }
}
```

FILE: FINANCIALREPORT.java | JavaEntity
```java
package Fiben;

public class FINANCIALREPORT {
    private long FINANCIALREPORTID;
    private Long ISPROVIDEDBY;
    private String HASUNIQUEIDENTIFIER;

    public long getFINANCIALREPORTID() { return FINANCIALREPORTID; }
    public void setFINANCIALREPORTID(long FINANCIALREPORTID) { this.FINANCIALREPORTID = FINANCIALREPORTID; }

    public Long getISPROVIDEDBY() { return ISPROVIDEDBY; }
    public void setISPROVIDEDBY(Long ISPROVIDEDBY) { this.ISPROVIDEDBY = ISPROVIDEDBY; }

    public String getHASUNIQUEIDENTIFIER() { return HASUNIQUEIDENTIFIER; }
    public void setHASUNIQUEIDENTIFIER(String HASUNIQUEIDENTIFIER) { this.HASUNIQUEIDENTIFIER = HASUNIQUEIDENTIFIER; }
}
```

FILE: REVENUE.java | JavaEntity
```java
package Fiben;

public class REVENUE {
    private long REVENUEID;
    private String HASNAME;

    public long getREVENUEID() { return REVENUEID; }
    public void setREVENUEID(long REVENUEID) { this.REVENUEID = REVENUEID; }

    public String getHASNAME() { return HASNAME; }
    public void setHASNAME(String HASNAME) { this.HASNAME = HASNAME; }
}
```

FILE: Fiben169.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben169">
  <select id="fiben169" resultType="map">
    <![CDATA[
SELECT AVG(ElementOfFinancialStatement1.HASMETRICVALUE) AS AggResult1, oCorporation.HASLEGALNAME
FROM [{{schema}}].[REVENUE] oRevenue
INNER JOIN [{{schema}}].[ELEMENTOFFINANCIALSTATEMENT] ElementOfFinancialStatement1 ON oRevenue.REVENUEID=ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
INNER JOIN [{{schema}}].[ELEMENTSOFFINANCIALREPORT] ElementsOfFinancialReport1 ON ElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
INNER JOIN [{{schema}}].[FINANCIALREPORT] FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF=FinancialReport1.FINANCIALREPORTID
INNER JOIN [{{schema}}].[CORPORATION] oCorporation ON FinancialReport1.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE ElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2016
  AND ElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2020
GROUP BY oCorporation.HASLEGALNAME
HAVING AVG(ElementOfFinancialStatement1.HASMETRICVALUE) < (
    SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE) AS oInnerAggResult1
    FROM [{{schema}}].[REVENUE] oInnerRevenue
    INNER JOIN [{{schema}}].[ELEMENTOFFINANCIALSTATEMENT] innerElementOfFinancialStatement1 ON oInnerRevenue.REVENUEID=innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    INNER JOIN [{{schema}}].[ELEMENTSOFFINANCIALREPORT] innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID=innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    INNER JOIN [{{schema}}].[FINANCIALREPORT] innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF=innerFinancialReport1.FINANCIALREPORTID
    INNER JOIN [{{schema}}].[CORPORATION] oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY=oInnerCorporation.CORPORATIONID
    WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND oInnerCorporation.HASLEGALNAME = 'Adobe'
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2020
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2018
)
    ]]>
  </select>
</mapper>
```

FILE: Fiben169.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben169 {
    List<Map<String, Object>> fiben169();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace given in the input, because the input declares one; the example package Shop in the form was read as a placeholder.",
    "The mapper namespace is Fiben.Fiben169 and the interface is Fiben.Fiben169, named after the source file Fiben169.sql.",
    "The method name is fiben169, as stated in the caller's description of the query.",
    "The query takes no parameters, so the mapper method and the select have none.",
    "The result is a projection, so resultType is map; the column labels AggResult1 and HASLEGALNAME are kept as the keys of the maps.",
    "The method returns List<Map<String, Object>>, the row type being Map<String, Object>.",
    "The SQL text is kept verbatim except that every table is written as [{{schema}}].[TABLE], bracketed so that the schema placeholder is a delimited identifier; the hard-coded literals and numbers are unchanged.",
    "The SQL is wrapped in a CDATA section so that the comparison operators < and > need no escaping and the XML stays well formed; the SQL contains no #{ or ${ sequences, so MyBatis treats it as static text.",
    "The DOCTYPE is the standard MyBatis 3 mapper DTD public identifier; MyBatis resolves it locally, so no network access is needed.",
    "Entity field names are the input property names; the nullable C# types map to boxed Java types (Long, Double, String), C# long maps to long, C# DateOnly maps to java.time.LocalDate, and CHAR(5), NVARCHAR and FLOAT map to String and Double respectively.",
    "The entity classes carry no annotations and are not used by the query, since the only query returns maps; they are translated because every input file must be translated.",
    "The models' FOREIGN KEY and primary key definitions are not mirrored in Java, since the form asks for no annotations."
  ]
}
```