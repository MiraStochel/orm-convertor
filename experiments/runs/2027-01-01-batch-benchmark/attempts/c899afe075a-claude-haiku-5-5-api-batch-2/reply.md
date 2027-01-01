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

    private static final String JPQL = """
        select oElementOfFinancialStatement.HASMETRICYEARFISCAL, oElementOfFinancialStatement.HASMETRICVALUE, oElementOfFinancialStatement.HASMETRICSTARTQUARTER, oCorporation.HASLEGALNAME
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
        """;

    public static Query fiben224(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: fiben224.jpql | JpqlQuery
```
select oElementOfFinancialStatement.HASMETRICYEARFISCAL, oElementOfFinancialStatement.HASMETRICVALUE, oElementOfFinancialStatement.HASMETRICSTARTQUARTER, oCorporation.HASLEGALNAME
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
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, taken from the namespace of the input files.",
    "Each entity maps only the scalar columns of its table; the foreign-key columns appear as plain Long fields (ISCLASSIFIEDBY, ISDOMICILEDIN, ISMEMBEROF, ISPROVIDEDBY) and no relationship associations are mapped.",
    "The query joins the entities explicitly with join ... on conditions (entity joins without associations), which reproduces the inner joins and the correlated scalar subquery of the SQL source.",
    "The select clause lists the four fields without result aliases, because JPQL does not standardise select aliases; the caller reads the Object[] rows by position, which matches the required order.",
    "Entity names equal the class names, so the JPQL uses the same names as the input tables and the aliases of the input SQL.",
    "Java types: long for non-nullable BIGINT primary keys, Long for nullable BIGINT, LocalDate for DATE, Double for FLOAT, String for NVARCHAR and CHAR(5); the CHAR(5) column is read with the same padding as in the source.",
    "Column and attribute names are the upper-case names of the database, used unchanged in the JPQL, so no naming strategy is needed.",
    "The query method is named fiben224 and is held by the class Fiben224 in file Fiben224.java; its JPQL text is also in fiben224.jpql, and the Java file holds the same text in a text block.",
    "The query is JPQL, so no native SQL file (SqlQuery role) is produced.",
    "The integer literals 2017, 2019 and the string literal 'yearly' are written inline in the JPQL, as in the source SQL.",
    "The schema {{schema}} is written in the @Table annotation of every entity, and the JPQL contains no table names."
  ]
}
```