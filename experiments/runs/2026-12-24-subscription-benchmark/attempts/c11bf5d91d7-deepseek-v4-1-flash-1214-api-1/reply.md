FILE: CORPORATION.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "CORPORATION")
@Table(name = "CORPORATION", schema = "{{schema}}")
public class CORPORATION {

    @Id
    @Column(name = "CORPORATIONID")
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

import java.time.LocalDate;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ELEMENTOFFINANCIALSTATEMENT")
@Table(name = "ELEMENTOFFINANCIALSTATEMENT", schema = "{{schema}}")
public class ELEMENTOFFINANCIALSTATEMENT {

    @Id
    @Column(name = "ELEMENTOFFINANCIALSTATEMENTID")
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

@Entity(name = "ELEMENTSOFFINANCIALREPORT")
@Table(name = "ELEMENTSOFFINANCIALREPORT", schema = "{{schema}}")
public class ELEMENTSOFFINANCIALREPORT {

    @Id
    @Column(name = "ELEMENTSOFFINANCIALREPORTID")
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

FILE: EXPENSE.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "EXPENSE")
@Table(name = "EXPENSE", schema = "{{schema}}")
public class EXPENSE {

    @Id
    @Column(name = "EXPENSEID")
    private long EXPENSEID;

    @Column(name = "HASNAME")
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
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "FINANCIALREPORT")
@Table(name = "FINANCIALREPORT", schema = "{{schema}}")
public class FINANCIALREPORT {

    @Id
    @Column(name = "FINANCIALREPORTID")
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

FILE: Fiben235.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben235 {

    public static Query fiben235(EntityManager em) {
        String jpql = """
                select oElementOfFinancialStatement.HASMETRICYEARFISCAL,
                       oElementOfFinancialStatement.HASMETRICVALUE,
                       oElementOfFinancialStatement.HASMETRICSTARTQUARTER,
                       oCorporation.HASLEGALNAME
                from EXPENSE oEXPENSE,
                     ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement,
                     ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
                     FINANCIALREPORT FinancialReport1,
                     CORPORATION oCorporation
                where oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
                  and oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                  and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
                  and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
                  and oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
                  and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
                  and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
                  and oElementOfFinancialStatement.HASMETRICVALUE > (
                      select max(innerElementOfFinancialStatement1.HASMETRICVALUE)
                      from EXPENSE oInnerEXPENSE,
                           ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1,
                           ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1,
                           FINANCIALREPORT innerFinancialReport1,
                           CORPORATION oInnerCorporation
                      where oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                        and innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                        and innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
                        and innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
                        and innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
                        and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2014
                        and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
                        and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
                  )
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: fiben235.jpql | JpqlQuery
```jpql
select oElementOfFinancialStatement.HASMETRICYEARFISCAL,
       oElementOfFinancialStatement.HASMETRICVALUE,
       oElementOfFinancialStatement.HASMETRICSTARTQUARTER,
       oCorporation.HASLEGALNAME
from EXPENSE oEXPENSE,
     ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement,
     ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1,
     FINANCIALREPORT FinancialReport1,
     CORPORATION oCorporation
where oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
  and oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
  and ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
  and FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
  and oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
  and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
  and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
  and oElementOfFinancialStatement.HASMETRICVALUE > (
      select max(innerElementOfFinancialStatement1.HASMETRICVALUE)
      from EXPENSE oInnerEXPENSE,
           ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1,
           ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1,
           FINANCIALREPORT innerFinancialReport1,
           CORPORATION oInnerCorporation
      where oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
        and innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
        and innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
        and innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
        and innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
        and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2014
        and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
        and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
  )
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (GPT-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package is Fiben, taken from the input namespace, rather than the illustrative package Shop shown in the answer-form text.",
    "The query class is Fiben235 and its method is fiben235, matching the caller's query name; the JPQL companion is named fiben235.jpql.",
    "Foreign-key columns are mapped as ordinary basic attributes; inner joins are expressed as comma joins with equality predicates, which preserve the source query's row semantics.",
    "Because the query returns a projection, the query method returns jakarta.persistence.Query and creates it with em.createQuery(jpql) without a result class.",
    "Explicit uppercase table and column names are used in annotations, and the literal schema placeholder {{schema}} is used in every @Table schema attribute."
  ]
}
```