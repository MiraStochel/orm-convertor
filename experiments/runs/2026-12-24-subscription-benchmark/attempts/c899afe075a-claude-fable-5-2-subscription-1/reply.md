FILE: CORPORATION.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "CORPORATION")
@Table(name = "CORPORATION", schema = "{{schema}}")
public class CORPORATION {

    @Id
    @Column(name = "CORPORATIONID", nullable = false)
    private long CORPORATIONID;

    @Column(name = "ISCLASSIFIEDBY")
    private Long ISCLASSIFIEDBY;

    @Column(name = "ISDOMICILEDIN")
    private Long ISDOMICILEDIN;

    @Nationalized
    @Column(name = "HASTICKERSYMBOL", length = 1024)
    private String HASTICKERSYMBOL;

    @Nationalized
    @Column(name = "HASLEGALNAME", length = 1024)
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDate;
import org.hibernate.annotations.Nationalized;

@Entity(name = "ELEMENTOFFINANCIALSTATEMENT")
@Table(name = "ELEMENTOFFINANCIALSTATEMENT", schema = "{{schema}}")
public class ELEMENTOFFINANCIALSTATEMENT {

    @Id
    @Column(name = "ELEMENTOFFINANCIALSTATEMENTID", nullable = false)
    private long ELEMENTOFFINANCIALSTATEMENTID;

    @Column(name = "HASMETRICYEARCALENDAR")
    private Long HASMETRICYEARCALENDAR;

    @Column(name = "HASMETRICSTARTDATE")
    private LocalDate HASMETRICSTARTDATE;

    @Nationalized
    @Column(name = "HASDOCUMENTTYPE", length = 1024)
    private String HASDOCUMENTTYPE;

    @Nationalized
    @Column(name = "HASMETRICENDQUARTER", length = 1024)
    private String HASMETRICENDQUARTER;

    @Nationalized
    @Column(name = "HASUNIT", length = 1024)
    private String HASUNIT;

    @Nationalized
    @Column(name = "APPLICABLEPERIOD", length = 1024)
    private String APPLICABLEPERIOD;

    @Nationalized
    @Column(name = "HASUNIQUEIDENTIFIER", length = 1024)
    private String HASUNIQUEIDENTIFIER;

    @Column(name = "HASMETRICENDDATE")
    private LocalDate HASMETRICENDDATE;

    @Column(name = "ISCOMPUTED", length = 5)
    private String ISCOMPUTED;

    @Column(name = "HASMETRICVALUE")
    private Double HASMETRICVALUE;

    @Column(name = "HASMETRICYEARFISCAL")
    private Long HASMETRICYEARFISCAL;

    @Nationalized
    @Column(name = "HASURL", length = 1024)
    private String HASURL;

    @Nationalized
    @Column(name = "HASMETRICCONTEXTDIMENSIONS", length = 1024)
    private String HASMETRICCONTEXTDIMENSIONS;

    @Nationalized
    @Column(name = "HASMETRICSTARTQUARTER", length = 1024)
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

@Entity(name = "ELEMENTSOFFINANCIALREPORT")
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
import org.hibernate.annotations.Nationalized;

@Entity(name = "EXPENSE")
@Table(name = "EXPENSE", schema = "{{schema}}")
public class EXPENSE {

    @Id
    @Column(name = "EXPENSEID", nullable = false)
    private long EXPENSEID;

    @Nationalized
    @Column(name = "HASNAME", length = 1024)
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
import org.hibernate.annotations.Nationalized;

@Entity(name = "FINANCIALREPORT")
@Table(name = "FINANCIALREPORT", schema = "{{schema}}")
public class FINANCIALREPORT {

    @Id
    @Column(name = "FINANCIALREPORTID", nullable = false)
    private long FINANCIALREPORTID;

    @Column(name = "ISPROVIDEDBY")
    private Long ISPROVIDEDBY;

    @Nationalized
    @Column(name = "HASUNIQUEIDENTIFIER", length = 1024)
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

    private static final String JPQL =
            "select oElementOfFinancialStatement.HASMETRICYEARFISCAL as oEXPENSE_hasMetricYearFiscal, "
            + "oElementOfFinancialStatement.HASMETRICVALUE as oEXPENSE_hasMetricValue, "
            + "oElementOfFinancialStatement.HASMETRICSTARTQUARTER as oElementOfFinancialStatement_hasMetricStartQuarter, "
            + "oCorporation.HASLEGALNAME as oCorporation_hasLegalName "
            + "from EXPENSE oEXPENSE "
            + "join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement "
            + "on oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID "
            + "join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 "
            + "on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID "
            + "join FINANCIALREPORT FinancialReport1 "
            + "on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID "
            + "join CORPORATION oCorporation "
            + "on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID "
            + "where oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly' "
            + "and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019 "
            + "and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019 "
            + "and oElementOfFinancialStatement.HASMETRICYEARFISCAL > ("
            + "select avg(innerElementOfFinancialStatement1.HASMETRICVALUE) "
            + "from EXPENSE oInnerEXPENSE "
            + "join ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 "
            + "on oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID "
            + "join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 "
            + "on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID "
            + "join FINANCIALREPORT innerFinancialReport1 "
            + "on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID "
            + "join CORPORATION oInnerCorporation "
            + "on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID "
            + "where innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly' "
            + "and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017 "
            + "and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019 "
            + "and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME"
            + ")";

    public static Query fiben224(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: Fiben224.jpql | JpqlQuery
```
select oElementOfFinancialStatement.HASMETRICYEARFISCAL as oEXPENSE_hasMetricYearFiscal, oElementOfFinancialStatement.HASMETRICVALUE as oEXPENSE_hasMetricValue, oElementOfFinancialStatement.HASMETRICSTARTQUARTER as oElementOfFinancialStatement_hasMetricStartQuarter, oCorporation.HASLEGALNAME as oCorporation_hasLegalName
from EXPENSE oEXPENSE
join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement on oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
join FINANCIALREPORT FinancialReport1 on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
join CORPORATION oCorporation on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
where oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
  and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
  and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
  and oElementOfFinancialStatement.HASMETRICYEARFISCAL > (
    select avg(innerElementOfFinancialStatement1.HASMETRICVALUE)
    from EXPENSE oInnerEXPENSE
    join ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 on oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    join FINANCIALREPORT innerFinancialReport1 on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
    join CORPORATION oInnerCorporation on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
    where innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017
      and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
      and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
  )
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, model name, current date); apart from the model name reported above, it was ignored."
  ],
  "assumptions": [
    "The package is `Fiben`, the namespace of the input, rather than the placeholder `Shop`.",
    "The query class is `Fiben224` (after the input file Fiben224.sql) in Fiben224.java, and its static method is `fiben224`, the name the caller uses; the JPQL text is in Fiben224.jpql.",
    "The entities keep the scalar key columns of the input (ISMEMBEROF, ISPROVIDEDBY, ...) as plain attributes with no associations, as the Dapper classes do; the query joins the entities explicitly with Hibernate's `join Entity alias on ...`.",
    "Field access is used (annotations on fields), so the attribute names in JPQL are exactly the upper-case property names of the input; getters and setters are named getXXX/setXXX with the upper-case name.",
    "Type mapping: BIGINT NOT NULL key -> long, BIGINT NULL -> Long, FLOAT -> Double, DATE -> java.time.LocalDate, NVARCHAR -> String with @Nationalized, CHAR(5) -> String.",
    "The query is written as HQL/JPQL and returned as an untyped jakarta.persistence.Query; each row is an Object[] of (Long, Double, String, String) in the required order.",
    "The select aliases of the source are kept as HQL aliases; they do not change the Object[] row shape.",
    "The comparison of the BIGINT attribute HASMETRICYEARFISCAL with the subquery avg(HASMETRICVALUE) (a Double) is left to SQL Server's implicit numeric conversion, as in the source.",
    "The string literal 'yearly' and the integer literals are inlined in the HQL as in the source; the query has no parameters.",
    "The {{schema}} placeholder appears only in the @Table annotations, since the JPQL refers to entities and not to tables.",
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM 7.x only."
  ]
}
```