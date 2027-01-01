FILE: CORPORATION.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "CORPORATION", schema = "{{schema}}")
public class CORPORATION {

    @Id
    @Column(name = "CORPORATIONID", nullable = false)
    private long CORPORATIONID;

    @Column(name = "ISCLASSIFIEDBY")
    private Long ISCLASSIFIEDBY;

    @Column(name = "ISDOMICILEDIN")
    private Long ISDOMICILEDIN;

    @Column(name = "HASTICKERSYMBOL")
    private String HASTICKERSYMBOL;

    @Column(name = "HASLEGALNAME")
    private String HASLEGALNAME;

    public CORPORATION() {
    }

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ELEMENTOFFINANCIALSTATEMENT", schema = "{{schema}}")
public class ELEMENTOFFINANCIALSTATEMENT {

    @Id
    @Column(name = "ELEMENTOFFINANCIALSTATEMENTID", nullable = false)
    private long ELEMENTOFFINANCIALSTATEMENTID;

    @Column(name = "HASMETRICYEARCALENDAR")
    private Long HASMETRICYEARCALENDAR;

    @Column(name = "HASMETRICSTARTDATE")
    private LocalDate HASMETRICSTARTDATE;

    @Column(name = "HASDOCUMENTTYPE")
    private String HASDOCUMENTTYPE;

    @Column(name = "HASMETRICENDQUARTER")
    private String HASMETRICENDQUARTER;

    @Column(name = "HASUNIT")
    private String HASUNIT;

    @Column(name = "APPLICABLEPERIOD")
    private String APPLICABLEPERIOD;

    @Column(name = "HASUNIQUEIDENTIFIER")
    private String HASUNIQUEIDENTIFIER;

    @Column(name = "HASMETRICENDDATE")
    private LocalDate HASMETRICENDDATE;

    @Column(name = "ISCOMPUTED")
    private String ISCOMPUTED;

    @Column(name = "HASMETRICVALUE")
    private Double HASMETRICVALUE;

    @Column(name = "HASMETRICYEARFISCAL")
    private Long HASMETRICYEARFISCAL;

    @Column(name = "HASURL")
    private String HASURL;

    @Column(name = "HASMETRICCONTEXTDIMENSIONS")
    private String HASMETRICCONTEXTDIMENSIONS;

    @Column(name = "HASMETRICSTARTQUARTER")
    private String HASMETRICSTARTQUARTER;

    public ELEMENTOFFINANCIALSTATEMENT() {
    }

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ELEMENTSOFFINANCIALREPORT", schema = "{{schema}}")
public class ELEMENTSOFFINANCIALREPORT {

    @Id
    @Column(name = "ELEMENTSOFFINANCIALREPORTID", nullable = false)
    private long ELEMENTSOFFINANCIALREPORTID;

    @Column(name = "ISMEMBEROF")
    private Long ISMEMBEROF;

    public ELEMENTSOFFINANCIALREPORT() {
    }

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
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "EXPENSE", schema = "{{schema}}")
public class EXPENSE {

    @Id
    @Column(name = "EXPENSEID", nullable = false)
    private long EXPENSEID;

    @Column(name = "HASNAME")
    private String HASNAME;

    public EXPENSE() {
    }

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
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "FINANCIALREPORT", schema = "{{schema}}")
public class FINANCIALREPORT {

    @Id
    @Column(name = "FINANCIALREPORTID", nullable = false)
    private long FINANCIALREPORTID;

    @Column(name = "ISPROVIDEDBY")
    private Long ISPROVIDEDBY;

    @Column(name = "HASUNIQUEIDENTIFIER")
    private String HASUNIQUEIDENTIFIER;

    public FINANCIALREPORT() {
    }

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

FILE: Fiben224.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben224 {

    public static Query fiben224(EntityManager em) {
        String jpql = """
            SELECT oElementOfFinancialStatement.HASMETRICYEARFISCAL, oElementOfFinancialStatement.HASMETRICVALUE, oElementOfFinancialStatement.HASMETRICSTARTQUARTER, oCorporation.HASLEGALNAME
            FROM EXPENSE oEXPENSE
            JOIN ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement ON oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
            JOIN ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            JOIN FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
            JOIN CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
            WHERE oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
              AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
              AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
              AND oElementOfFinancialStatement.HASMETRICYEARFISCAL > (
                SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE)
                FROM EXPENSE oInnerEXPENSE
                JOIN ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 ON oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                JOIN ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                JOIN FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
                JOIN CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
                WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
                  AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017
                  AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
                  AND oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
              )
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: fiben224.jpql | JpqlQuery
```
SELECT oElementOfFinancialStatement.HASMETRICYEARFISCAL, oElementOfFinancialStatement.HASMETRICVALUE, oElementOfFinancialStatement.HASMETRICSTARTQUARTER, oCorporation.HASLEGALNAME
FROM EXPENSE oEXPENSE
JOIN ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement ON oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
JOIN ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
JOIN FINANCIALREPORT FinancialReport1 ON ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
JOIN CORPORATION oCorporation ON FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
WHERE oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL > (
    SELECT AVG(innerElementOfFinancialStatement1.HASMETRICVALUE)
    FROM EXPENSE oInnerEXPENSE
    JOIN ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 ON oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    JOIN ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    JOIN FINANCIALREPORT innerFinancialReport1 ON innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
    JOIN CORPORATION oInnerCorporation ON innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
    WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
      AND oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
  )
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, because the input has a namespace and the example 'Shop' is only illustrative.",
    "The {{schema}} placeholder is written literally in each @Table annotation as schema = \"{{schema}}\".",
    "Every column of the five tables is mapped to a field with a getter and a setter; the foreign-key columns are mapped as plain scalar fields (Long), not as associations, because the query joins by explicit ON conditions.",
    "Nullable C# types map to boxed Java types (Long, Double, String, LocalDate); non-nullable long keys map to primitive long; DateOnly maps to java.time.LocalDate.",
    "The primary keys are mapped with @Id on the field (field access); no generated-value strategy is used because the keys are supplied by the data.",
    "ISCOMPUTED CHAR(5) is mapped to String without a length; the value is read as stored, including any padding.",
    "The query is written as JPQL with entity joins (JOIN Entity alias ON condition), since the tables have no mapped associations; it is not written as native SQL, so no SqlQuery file is produced.",
    "The original Fiben224.sql is translated as the JPQL query fiben224: the same join chain, the same filters, and the same correlated AVG subquery, with the same attribute order in the select clause.",
    "The select clause has no column aliases; the rows come back as Object[] in the order of the four fields, which is the order the caller reads them.",
    "The query method is named fiben224 and returns jakarta.persistence.Query, because it is a projection; its class Fiben224 is named after the file, and the JPQL text is also held in the text block of the Java file so the two match.",
    "The JPQL file is named fiben224.jpql after the method name, as the rules require.",
    "The table names are the ones in the CREATE TABLE statements; the schema is not part of any entity name."
  ]
}
```