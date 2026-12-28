FILE: CORPORATION.java | JavaEntity
```java
package Fiben;

public class CORPORATION {

    private Long CORPORATIONID;

    private Long ISCLASSIFIEDBY;

    private Long ISDOMICILEDIN;

    private String HASTICKERSYMBOL;

    private String HASLEGALNAME;

    public Long getCORPORATIONID() {
        return CORPORATIONID;
    }

    public void setCORPORATIONID(Long value) {
        this.CORPORATIONID = value;
    }

    public Long getISCLASSIFIEDBY() {
        return ISCLASSIFIEDBY;
    }

    public void setISCLASSIFIEDBY(Long value) {
        this.ISCLASSIFIEDBY = value;
    }

    public Long getISDOMICILEDIN() {
        return ISDOMICILEDIN;
    }

    public void setISDOMICILEDIN(Long value) {
        this.ISDOMICILEDIN = value;
    }

    public String getHASTICKERSYMBOL() {
        return HASTICKERSYMBOL;
    }

    public void setHASTICKERSYMBOL(String value) {
        this.HASTICKERSYMBOL = value;
    }

    public String getHASLEGALNAME() {
        return HASLEGALNAME;
    }

    public void setHASLEGALNAME(String value) {
        this.HASLEGALNAME = value;
    }
}
```

FILE: CORPORATION.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.CORPORATIONMapper">
    <resultMap id="CORPORATION" type="Fiben.CORPORATION" autoMapping="false">
        <id column="CORPORATIONID" property="CORPORATIONID" jdbcType="BIGINT" />
        <result column="ISCLASSIFIEDBY" property="ISCLASSIFIEDBY" jdbcType="BIGINT" />
        <result column="ISDOMICILEDIN" property="ISDOMICILEDIN" jdbcType="BIGINT" />
        <result column="HASTICKERSYMBOL" property="HASTICKERSYMBOL" jdbcType="NVARCHAR" />
        <result column="HASLEGALNAME" property="HASLEGALNAME" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: ELEMENTOFFINANCIALSTATEMENT.java | JavaEntity
```java
package Fiben;

import java.time.LocalDate;

public class ELEMENTOFFINANCIALSTATEMENT {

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

    public Long getELEMENTOFFINANCIALSTATEMENTID() {
        return ELEMENTOFFINANCIALSTATEMENTID;
    }

    public void setELEMENTOFFINANCIALSTATEMENTID(Long value) {
        this.ELEMENTOFFINANCIALSTATEMENTID = value;
    }

    public Long getHASMETRICYEARCALENDAR() {
        return HASMETRICYEARCALENDAR;
    }

    public void setHASMETRICYEARCALENDAR(Long value) {
        this.HASMETRICYEARCALENDAR = value;
    }

    public LocalDate getHASMETRICSTARTDATE() {
        return HASMETRICSTARTDATE;
    }

    public void setHASMETRICSTARTDATE(LocalDate value) {
        this.HASMETRICSTARTDATE = value;
    }

    public String getHASDOCUMENTTYPE() {
        return HASDOCUMENTTYPE;
    }

    public void setHASDOCUMENTTYPE(String value) {
        this.HASDOCUMENTTYPE = value;
    }

    public String getHASMETRICENDQUARTER() {
        return HASMETRICENDQUARTER;
    }

    public void setHASMETRICENDQUARTER(String value) {
        this.HASMETRICENDQUARTER = value;
    }

    public String getHASUNIT() {
        return HASUNIT;
    }

    public void setHASUNIT(String value) {
        this.HASUNIT = value;
    }

    public String getAPPLICABLEPERIOD() {
        return APPLICABLEPERIOD;
    }

    public void setAPPLICABLEPERIOD(String value) {
        this.APPLICABLEPERIOD = value;
    }

    public String getHASUNIQUEIDENTIFIER() {
        return HASUNIQUEIDENTIFIER;
    }

    public void setHASUNIQUEIDENTIFIER(String value) {
        this.HASUNIQUEIDENTIFIER = value;
    }

    public LocalDate getHASMETRICENDDATE() {
        return HASMETRICENDDATE;
    }

    public void setHASMETRICENDDATE(LocalDate value) {
        this.HASMETRICENDDATE = value;
    }

    public String getISCOMPUTED() {
        return ISCOMPUTED;
    }

    public void setISCOMPUTED(String value) {
        this.ISCOMPUTED = value;
    }

    public Double getHASMETRICVALUE() {
        return HASMETRICVALUE;
    }

    public void setHASMETRICVALUE(Double value) {
        this.HASMETRICVALUE = value;
    }

    public Long getHASMETRICYEARFISCAL() {
        return HASMETRICYEARFISCAL;
    }

    public void setHASMETRICYEARFISCAL(Long value) {
        this.HASMETRICYEARFISCAL = value;
    }

    public String getHASURL() {
        return HASURL;
    }

    public void setHASURL(String value) {
        this.HASURL = value;
    }

    public String getHASMETRICCONTEXTDIMENSIONS() {
        return HASMETRICCONTEXTDIMENSIONS;
    }

    public void setHASMETRICCONTEXTDIMENSIONS(String value) {
        this.HASMETRICCONTEXTDIMENSIONS = value;
    }

    public String getHASMETRICSTARTQUARTER() {
        return HASMETRICSTARTQUARTER;
    }

    public void setHASMETRICSTARTQUARTER(String value) {
        this.HASMETRICSTARTQUARTER = value;
    }
}
```

FILE: ELEMENTOFFINANCIALSTATEMENT.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.ELEMENTOFFINANCIALSTATEMENTMapper">
    <resultMap id="ELEMENTOFFINANCIALSTATEMENT" type="Fiben.ELEMENTOFFINANCIALSTATEMENT" autoMapping="false">
        <id column="ELEMENTOFFINANCIALSTATEMENTID" property="ELEMENTOFFINANCIALSTATEMENTID" jdbcType="BIGINT" />
        <result column="HASMETRICYEARCALENDAR" property="HASMETRICYEARCALENDAR" jdbcType="BIGINT" />
        <result column="HASMETRICSTARTDATE" property="HASMETRICSTARTDATE" jdbcType="DATE" />
        <result column="HASDOCUMENTTYPE" property="HASDOCUMENTTYPE" jdbcType="NVARCHAR" />
        <result column="HASMETRICENDQUARTER" property="HASMETRICENDQUARTER" jdbcType="NVARCHAR" />
        <result column="HASUNIT" property="HASUNIT" jdbcType="NVARCHAR" />
        <result column="APPLICABLEPERIOD" property="APPLICABLEPERIOD" jdbcType="NVARCHAR" />
        <result column="HASUNIQUEIDENTIFIER" property="HASUNIQUEIDENTIFIER" jdbcType="NVARCHAR" />
        <result column="HASMETRICENDDATE" property="HASMETRICENDDATE" jdbcType="DATE" />
        <result column="ISCOMPUTED" property="ISCOMPUTED" jdbcType="CHAR" />
        <result column="HASMETRICVALUE" property="HASMETRICVALUE" jdbcType="DOUBLE" />
        <result column="HASMETRICYEARFISCAL" property="HASMETRICYEARFISCAL" jdbcType="BIGINT" />
        <result column="HASURL" property="HASURL" jdbcType="NVARCHAR" />
        <result column="HASMETRICCONTEXTDIMENSIONS" property="HASMETRICCONTEXTDIMENSIONS" jdbcType="NVARCHAR" />
        <result column="HASMETRICSTARTQUARTER" property="HASMETRICSTARTQUARTER" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: ELEMENTSOFFINANCIALREPORT.java | JavaEntity
```java
package Fiben;

public class ELEMENTSOFFINANCIALREPORT {

    private Long ELEMENTSOFFINANCIALREPORTID;

    private Long ISMEMBEROF;

    public Long getELEMENTSOFFINANCIALREPORTID() {
        return ELEMENTSOFFINANCIALREPORTID;
    }

    public void setELEMENTSOFFINANCIALREPORTID(Long value) {
        this.ELEMENTSOFFINANCIALREPORTID = value;
    }

    public Long getISMEMBEROF() {
        return ISMEMBEROF;
    }

    public void setISMEMBEROF(Long value) {
        this.ISMEMBEROF = value;
    }
}
```

FILE: ELEMENTSOFFINANCIALREPORT.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.ELEMENTSOFFINANCIALREPORTMapper">
    <resultMap id="ELEMENTSOFFINANCIALREPORT" type="Fiben.ELEMENTSOFFINANCIALREPORT" autoMapping="false">
        <id column="ELEMENTSOFFINANCIALREPORTID" property="ELEMENTSOFFINANCIALREPORTID" jdbcType="BIGINT" />
        <result column="ISMEMBEROF" property="ISMEMBEROF" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: EXPENSE.java | JavaEntity
```java
package Fiben;

public class EXPENSE {

    private Long EXPENSEID;

    private String HASNAME;

    public Long getEXPENSEID() {
        return EXPENSEID;
    }

    public void setEXPENSEID(Long value) {
        this.EXPENSEID = value;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String value) {
        this.HASNAME = value;
    }
}
```

FILE: EXPENSE.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.EXPENSEMapper">
    <resultMap id="EXPENSE" type="Fiben.EXPENSE" autoMapping="false">
        <id column="EXPENSEID" property="EXPENSEID" jdbcType="BIGINT" />
        <result column="HASNAME" property="HASNAME" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: FINANCIALREPORT.java | JavaEntity
```java
package Fiben;

public class FINANCIALREPORT {

    private Long FINANCIALREPORTID;

    private Long ISPROVIDEDBY;

    private String HASUNIQUEIDENTIFIER;

    public Long getFINANCIALREPORTID() {
        return FINANCIALREPORTID;
    }

    public void setFINANCIALREPORTID(Long value) {
        this.FINANCIALREPORTID = value;
    }

    public Long getISPROVIDEDBY() {
        return ISPROVIDEDBY;
    }

    public void setISPROVIDEDBY(Long value) {
        this.ISPROVIDEDBY = value;
    }

    public String getHASUNIQUEIDENTIFIER() {
        return HASUNIQUEIDENTIFIER;
    }

    public void setHASUNIQUEIDENTIFIER(String value) {
        this.HASUNIQUEIDENTIFIER = value;
    }
}
```

FILE: FINANCIALREPORT.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.FINANCIALREPORTMapper">
    <resultMap id="FINANCIALREPORT" type="Fiben.FINANCIALREPORT" autoMapping="false">
        <id column="FINANCIALREPORTID" property="FINANCIALREPORTID" jdbcType="BIGINT" />
        <result column="ISPROVIDEDBY" property="ISPROVIDEDBY" jdbcType="BIGINT" />
        <result column="HASUNIQUEIDENTIFIER" property="HASUNIQUEIDENTIFIER" jdbcType="NVARCHAR" />
    </resultMap>
</mapper>
```

FILE: Fiben224Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben224Mapper {
List<Map<String, Object>> fiben224();
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben224Mapper">
    <select id="fiben224" resultType="map">
        SELECT oElementOfFinancialStatement.HASMETRICYEARFISCAL AS oEXPENSE_hasMetricYearFiscal, oElementOfFinancialStatement.HASMETRICVALUE AS oEXPENSE_hasMetricValue, oElementOfFinancialStatement.HASMETRICSTARTQUARTER AS oElementOfFinancialStatement_hasMetricStartQuarter, oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
        FROM {{schema}}.EXPENSE AS oEXPENSE
        INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement ON oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
        INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
        INNER JOIN {{schema}}.FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
        INNER JOIN {{schema}}.CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
        WHERE oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly' AND oElementOfFinancialStatement.HASMETRICYEARFISCAL &gt;= 2019 AND oElementOfFinancialStatement.HASMETRICYEARFISCAL &lt;= 2019 AND oElementOfFinancialStatement.HASMETRICYEARFISCAL &gt; (SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE) AS innerAggResult1 FROM {{schema}}.EXPENSE AS oInnerEXPENSE INNER JOIN {{schema}}.ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 ON oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID INNER JOIN {{schema}}.ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID INNER JOIN {{schema}}.FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID INNER JOIN {{schema}}.CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly' AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL &gt;= 2017 AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL &lt;= 2019 AND oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME)
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (CORPORATION.CORPORATIONID): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISCLASSIFIEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISDOMICILEDIN): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION): Primary key (CORPORATIONID) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ELEMENTOFFINANCIALSTATEMENTID): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARCALENDAR): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTDATE): Database type Date supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASDOCUMENTTYPE): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDQUARTER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIT): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIQUEIDENTIFIER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDDATE): Database type Date supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED): Database type Char supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICVALUE): Database type DoublePrecision supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARFISCAL): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASURL): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICCONTEXTDIMENSIONS): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTQUARTER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT): Primary key (ELEMENTOFFINANCIALSTATEMENTID) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ELEMENTSOFFINANCIALREPORTID): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ISMEMBEROF): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT): Primary key (ELEMENTSOFFINANCIALREPORTID) supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (EXPENSE.EXPENSEID): Database type BigInt supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.HASNAME): Database type VarChar supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE): Primary key (EXPENSEID) supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (FINANCIALREPORT.FINANCIALREPORTID): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.ISPROVIDEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.HASUNIQUEIDENTIFIER): Database type VarChar supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT): Primary key (FINANCIALREPORTID) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Loss (CORPORATION.CORPORATIONID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ELEMENTOFFINANCIALSTATEMENT.ELEMENTOFFINANCIALSTATEMENTID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ELEMENTSOFFINANCIALREPORT.ELEMENTSOFFINANCIALREPORTID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (EXPENSE.EXPENSEID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (FINANCIALREPORT.FINANCIALREPORTID): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Convention (query Fiben224, unit Fiben224.sql, artifact JavaQuery): A row of the result may hold NULL in every column, and MyBatis hands such a row over as null in its place in the list unless the configuration sets returnInstanceForEmptyRow; the null element stands for the row of NULLs."
  ]
}
```
