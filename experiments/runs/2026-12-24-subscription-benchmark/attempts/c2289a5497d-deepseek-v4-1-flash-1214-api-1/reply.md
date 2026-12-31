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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDate;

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
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "REVENUE", schema = "{{schema}}")
public class REVENUE {

    @Id
    @Column(name = "REVENUEID", nullable = false)
    private long REVENUEID;

    @Column(name = "HASNAME")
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
FILE: Fiben204.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben204 {

    public static Query fiben204(EntityManager em) {
        String jpql = """
                SELECT oElementOfFinancialStatement.HASMETRICYEARFISCAL,
                       oElementOfFinancialStatement.HASMETRICVALUE,
                       oCorporation.HASLEGALNAME,
                       oElementOfFinancialStatement.HASMETRICSTARTQUARTER
                FROM REVENUE oRevenue,
                     ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement,
                     ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
                     FINANCIALREPORT FinancialReport1,
                     CORPORATION oCorporation
                WHERE oRevenue.REVENUEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
                  AND oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                  AND ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
                  AND FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
                  AND oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2'
                  AND oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
                  AND oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
                  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
                  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
                  AND oElementOfFinancialStatement.HASMETRICVALUE < (
                      SELECT oInnerElementOfFinancialStatement.HASMETRICVALUE
                      FROM REVENUE oInnerRevenue,
                           ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement,
                           ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1,
                           FINANCIALREPORT innerFinancialReport1,
                           CORPORATION oInnerCorporation
                      WHERE oInnerRevenue.REVENUEID = oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
                        AND oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                        AND innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
                        AND innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
                        AND oInnerElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q1'
                        AND oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
                        AND oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
                        AND oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
                        AND oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
                        AND oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
                  )
                """;
        return em.createQuery(jpql);
    }
}
```
FILE: fiben204.jpql | JpqlQuery
```jpql
SELECT oElementOfFinancialStatement.HASMETRICYEARFISCAL,
       oElementOfFinancialStatement.HASMETRICVALUE,
       oCorporation.HASLEGALNAME,
       oElementOfFinancialStatement.HASMETRICSTARTQUARTER
FROM REVENUE oRevenue,
     ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement,
     ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
     FINANCIALREPORT FinancialReport1,
     CORPORATION oCorporation
WHERE oRevenue.REVENUEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
  AND oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
  AND ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
  AND FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
  AND oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2'
  AND oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
  AND oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
  AND oElementOfFinancialStatement.HASMETRICVALUE < (
      SELECT oInnerElementOfFinancialStatement.HASMETRICVALUE
      FROM REVENUE oInnerRevenue,
           ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement,
           ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1,
           FINANCIALREPORT innerFinancialReport1,
           CORPORATION oInnerCorporation
      WHERE oInnerRevenue.REVENUEID = oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
        AND oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
        AND innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
        AND innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
        AND oInnerElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q1'
        AND oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
        AND oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
        AND oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
        AND oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
        AND oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
  )
```
REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, taken from the input namespace; the generic package placeholder was not used.",
    "The query class is Fiben204, its method is fiben204, and its JPQL file is fiben204.jpql, matching the caller's query name.",
    "Nullable C# long, double, string and DateOnly values were mapped to Long, Double, String and java.time.LocalDate respectively; non-nullable long values were mapped to primitive long.",
    "Foreign keys were not mapped as entity associations; the JPQL uses comma-separated entity roots with equality predicates in WHERE, which has the same inner-join filtering semantics as the source SQL.",
    "The JPQL file name uses the method name exactly as specified by the answer format.",
    "No native SQL query or SqlQuery file was needed."
  ]
}
```