FILE: CORPORATION.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "CORPORATION", schema = "{{schema}}")
public class CORPORATION {

    @Id
    @Column(name = "CORPORATIONID", nullable = false)
    private Long CORPORATIONID;

    @Column(name = "ISCLASSIFIEDBY")
    private Long ISCLASSIFIEDBY;

    @Column(name = "ISDOMICILEDIN")
    private Long ISDOMICILEDIN;

    @Column(name = "HASTICKERSYMBOL", length = 1024)
    private String HASTICKERSYMBOL;

    @Column(name = "HASLEGALNAME", length = 1024)
    private String HASLEGALNAME;

    public Long getCORPORATIONID() {
        return CORPORATIONID;
    }

    public void setCORPORATIONID(Long CORPORATIONID) {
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
package Shop;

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
    private Long ELEMENTOFFINANCIALSTATEMENTID;

    @Column(name = "HASMETRICYEARCALENDAR")
    private Long HASMETRICYEARCALENDAR;

    @Column(name = "HASMETRICSTARTDATE")
    private LocalDate HASMETRICSTARTDATE;

    @Column(name = "HASDOCUMENTTYPE", length = 1024)
    private String HASDOCUMENTTYPE;

    @Column(name = "HASMETRICENDQUARTER", length = 1024)
    private String HASMETRICENDQUARTER;

    @Column(name = "HASUNIT", length = 1024)
    private String HASUNIT;

    @Column(name = "APPLICABLEPERIOD", length = 1024)
    private String APPLICABLEPERIOD;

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

    @Column(name = "HASURL", length = 1024)
    private String HASURL;

    @Column(name = "HASMETRICCONTEXTDIMENSIONS", length = 1024)
    private String HASMETRICCONTEXTDIMENSIONS;

    @Column(name = "HASMETRICSTARTQUARTER", length = 1024)
    private String HASMETRICSTARTQUARTER;

    public Long getELEMENTOFFINANCIALSTATEMENTID() {
        return ELEMENTOFFINANCIALSTATEMENTID;
    }

    public void setELEMENTOFFINANCIALSTATEMENTID(Long ELEMENTOFFINANCIALSTATEMENTID) {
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ELEMENTSOFFINANCIALREPORT", schema = "{{schema}}")
public class ELEMENTSOFFINANCIALREPORT {

    @Id
    @Column(name = "ELEMENTSOFFINANCIALREPORTID", nullable = false)
    private Long ELEMENTSOFFINANCIALREPORTID;

    @Column(name = "ISMEMBEROF")
    private Long ISMEMBEROF;

    public Long getELEMENTSOFFINANCIALREPORTID() {
        return ELEMENTSOFFINANCIALREPORTID;
    }

    public void setELEMENTSOFFINANCIALREPORTID(Long ELEMENTSOFFINANCIALREPORTID) {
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "EXPENSE", schema = "{{schema}}")
public class EXPENSE {

    @Id
    @Column(name = "EXPENSEID", nullable = false)
    private Long EXPENSEID;

    @Column(name = "HASNAME", length = 1024)
    private String HASNAME;

    public Long getEXPENSEID() {
        return EXPENSEID;
    }

    public void setEXPENSEID(Long EXPENSEID) {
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "FINANCIALREPORT", schema = "{{schema}}")
public class FINANCIALREPORT {

    @Id
    @Column(name = "FINANCIALREPORTID", nullable = false)
    private Long FINANCIALREPORTID;

    @Column(name = "ISPROVIDEDBY")
    private Long ISPROVIDEDBY;

    @Column(name = "HASUNIQUEIDENTIFIER", length = 1024)
    private String HASUNIQUEIDENTIFIER;

    public Long getFINANCIALREPORTID() {
        return FINANCIALREPORTID;
    }

    public void setFINANCIALREPORTID(Long FINANCIALREPORTID) {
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben235 {

    public static Query fiben235(EntityManager em) {
        String jpql = "SELECT oElementOfFinancialStatement.HASMETRICYEARFISCAL, "
                + "oElementOfFinancialStatement.HASMETRICVALUE, "
                + "oElementOfFinancialStatement.HASMETRICSTARTQUARTER, "
                + "oCorporation.HASLEGALNAME "
                + "FROM EXPENSE oEXPENSE "
                + "JOIN ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement "
                + "ON oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID "
                + "JOIN ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 "
                + "ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID "
                + "JOIN FINANCIALREPORT FinancialReport1 "
                + "ON ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID "
                + "JOIN CORPORATION oCorporation "
                + "ON FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID "
                + "WHERE oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly' "
                + "AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019 "
                + "AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019 "
                + "AND oElementOfFinancialStatement.HASMETRICVALUE > ( "
                + "SELECT MAX(innerElementOfFinancialStatement1.HASMETRICVALUE) "
                + "FROM EXPENSE oInnerEXPENSE "
                + "JOIN ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 "
                + "ON oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID "
                + "JOIN ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 "
                + "ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID "
                + "JOIN FINANCIALREPORT innerFinancialReport1 "
                + "ON innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID "
                + "JOIN CORPORATION oInnerCorporation "
                + "ON innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID "
                + "WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly' "
                + "AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2014 "
                + "AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018 "
                + "AND oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME "
                + ")";
        return em.createQuery(jpql);
    }
}
```

FILE: Fiben235.jpql | JpqlQuery
```
SELECT oElementOfFinancialStatement.HASMETRICYEARFISCAL,
       oElementOfFinancialStatement.HASMETRICVALUE,
       oElementOfFinancialStatement.HASMETRICSTARTQUARTER,
       oCorporation.HASLEGALNAME
FROM EXPENSE oEXPENSE
JOIN ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement
  ON oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
JOIN ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1
  ON oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
JOIN FINANCIALREPORT FinancialReport1
  ON ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
JOIN CORPORATION oCorporation
  ON FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
WHERE oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
  AND oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
  AND oElementOfFinancialStatement.HASMETRICVALUE > (
    SELECT MAX(innerElementOfFinancialStatement1.HASMETRICVALUE)
    FROM EXPENSE oInnerEXPENSE
    JOIN ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1
      ON oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    JOIN ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1
      ON innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    JOIN FINANCIALREPORT innerFinancialReport1
      ON innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
    JOIN CORPORATION oInnerCorporation
      ON innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
    WHERE innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2014
      AND innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
      AND oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
  )
```

REPORT:

```json
{
  "model": "Anthropic Claude (Opus 4.5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is Shop for every file, as the required answer form states, even though the input namespace was Fiben.",
    "The five input classes are mapped as entities with no associations (the input has no navigation properties); every link between tables is expressed in the query with the same equality conditions as the source SQL, as INNER JOIN ... ON between unrelated entities (Hibernate ORM supports ad-hoc entity joins with an ON clause).",
    "Type mapping chosen from the DDL: BIGINT -> Long (boxed, so nulls are allowed), FLOAT -> Double, DATE -> java.time.LocalDate, NVARCHAR(1024)/CHAR(5) -> String with the matching length; the input's long/long?/double?/DateOnly? map to the same Java types.",
    "Every table is annotated with @Table(name = <table>, schema = \"{{schema}}\") and every column with an explicit @Column(name = <column>) so the default naming strategies cannot alter the identifiers.",
    "fiben235 has no parameters; the query is a projection, so the method returns jakarta.persistence.Query from em.createQuery(jpql) and is not executed; each row comes back as an Object[] with HASMETRICYEARFISCAL, HASMETRICVALUE, HASMETRICSTARTQUARTER, HASLEGALNAME in that order.",
    "The query is written in JPQL rather than native SQL, so no SqlQuery file is supplied; the JPQL keeps the source aliases, the two-sided year bounds (>= and <=) and the correlated aggregate subquery (whose correlation predicate is on the outer corporation's HASLEGALNAME) so that NULL semantics for an empty subquery match T-SQL.",
    "Integer literals 2014/2018/2019 are written as plain JPQL numbers compared with a Long-valued path, relying on Hibernate's implicit numeric coercion.",
    "No transaction, persistence.xml, schema generation or configuration is added; the caller's stated environment is taken as given."
  ]
}
```