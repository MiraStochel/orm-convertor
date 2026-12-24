FILE: CORPORATION.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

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

FILE: FINANCIALREPORT.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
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

FILE: REVENUE.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "REVENUE", schema = "{{schema}}")
public class REVENUE {

    @Id
    @Column(name = "REVENUEID", nullable = false)
    private long REVENUEID;

    @Nationalized
    @Column(name = "HASNAME", length = 1024)
    private String HASNAME;

    public REVENUE() {
    }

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
        String jpql =
            "select oElementOfFinancialStatement.HASMETRICYEARFISCAL as oRevenue_hasMetricYearFiscal, "
            + "oElementOfFinancialStatement.HASMETRICVALUE as oRevenue_hasMetricValue, "
            + "oCorporation.HASLEGALNAME as oCorporation_hasLegalName, "
            + "oElementOfFinancialStatement.HASMETRICSTARTQUARTER as oElementOfFinancialStatement_hasMetricStartQuarter "
            + "from REVENUE oRevenue "
            + "join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement "
            + "on oRevenue.REVENUEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID "
            + "join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 "
            + "on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID "
            + "join FINANCIALREPORT FinancialReport1 "
            + "on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID "
            + "join CORPORATION oCorporation "
            + "on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID "
            + "where oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2' "
            + "and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly' "
            + "and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly' "
            + "and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020 "
            + "and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020 "
            + "and oElementOfFinancialStatement.HASMETRICVALUE < ("
            + "select oInnerElementOfFinancialStatement.HASMETRICVALUE "
            + "from REVENUE oInnerRevenue "
            + "join ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement "
            + "on oInnerRevenue.REVENUEID = oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID "
            + "join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 "
            + "on oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID "
            + "join FINANCIALREPORT innerFinancialReport1 "
            + "on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID "
            + "join CORPORATION oInnerCorporation "
            + "on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID "
            + "where oInnerElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q1' "
            + "and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly' "
            + "and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly' "
            + "and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020 "
            + "and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020 "
            + "and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME"
            + ")";
        return em.createQuery(jpql);
    }
}
```

FILE: Fiben204.jpql | JpqlQuery
```
select oElementOfFinancialStatement.HASMETRICYEARFISCAL as oRevenue_hasMetricYearFiscal, oElementOfFinancialStatement.HASMETRICVALUE as oRevenue_hasMetricValue, oCorporation.HASLEGALNAME as oCorporation_hasLegalName, oElementOfFinancialStatement.HASMETRICSTARTQUARTER as oElementOfFinancialStatement_hasMetricStartQuarter from REVENUE oRevenue join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement on oRevenue.REVENUEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID join FINANCIALREPORT FinancialReport1 on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID join CORPORATION oCorporation on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID where oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2' and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly' and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly' and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020 and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020 and oElementOfFinancialStatement.HASMETRICVALUE < (select oInnerElementOfFinancialStatement.HASMETRICVALUE from REVENUE oInnerRevenue join ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement on oInnerRevenue.REVENUEID = oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 on oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID join FINANCIALREPORT innerFinancialReport1 on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID join CORPORATION oInnerCorporation on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID where oInnerElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q1' and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly' and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly' and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020 and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020 and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME)
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a context block with the user's e-mail address (userEmail); it was ignored and is not used anywhere in the translation.",
    "The interface supplied environment information (primary working directory, platform, shell, OS version, current date, model name); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "The package is `Fiben`, the namespace of the input, not the placeholder `Shop`.",
    "The query class is `Fiben204` in `Fiben204.java`, named after the source file `Fiben204.sql`; its static method is `fiben204`, the name the caller uses, and the JPQL file is `Fiben204.jpql`.",
    "The entities map only the scalar columns, as the Dapper classes do; the foreign keys are not mapped as associations, and the query joins the entities with explicit `join ... on`, mirroring the INNER JOINs of the source.",
    "Field access is used (annotations on the fields), so the HQL attribute names equal the upper-case property names of the input (e.g. `HASMETRICVALUE`).",
    "Type mapping: BIGINT NOT NULL key -> `long`, BIGINT NULL -> `Long`, FLOAT -> `Double`, DATE -> `java.time.LocalDate`, NVARCHAR(1024) -> `String` with `@Nationalized`, CHAR(5) -> `String`.",
    "The query returns a projection, so the method returns an untyped `Query` from `em.createQuery(jpql)`; each row is an `Object[]` of `Long`, `Double`, `String`, `String` in the order of the select clause.",
    "The select aliases of the source are kept as HQL select aliases; the alias of the scalar subquery's single column is dropped, since it has no effect.",
    "The duplicated predicate `APPLICABLEPERIOD = 'quarterly'` is kept as in the source.",
    "The scalar subquery is kept as a scalar subquery, so that, as in the source, SQL Server raises an error if it returns more than one row for a corporation.",
    "The source spells one alias `oinnerElementOfFinancialStatement` with a lower-case `i` (legal in T-SQL); the HQL uses one consistent spelling, `oInnerElementOfFinancialStatement`.",
    "The string literals 'Q1', 'Q2' and 'quarterly' are left as HQL literals; whether Hibernate renders them as '...' or N'...', the comparison against the NVARCHAR BIN2 columns gives the same result as in the source."
  ]
}
```