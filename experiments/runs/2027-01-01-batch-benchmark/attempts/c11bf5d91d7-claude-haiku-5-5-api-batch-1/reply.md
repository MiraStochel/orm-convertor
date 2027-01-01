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

    @Column(name = "ISCOMPUTED", length = 5)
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

FILE: Fiben235.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben235 {

    public static Query fiben235(EntityManager em) {
        String jpql = """
            select oElementOfFinancialStatement.HASMETRICYEARFISCAL, oElementOfFinancialStatement.HASMETRICVALUE, oElementOfFinancialStatement.HASMETRICSTARTQUARTER, oCorporation.HASLEGALNAME
            from EXPENSE oEXPENSE
            join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement on oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
            join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FINANCIALREPORT FinancialReport1 on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
            join CORPORATION oCorporation on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
            where oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly'
              and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019
              and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019
              and oElementOfFinancialStatement.HASMETRICVALUE > (
                select max(innerElementOfFinancialStatement1.HASMETRICVALUE)
                from EXPENSE oInnerEXPENSE
                join ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 on oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
                join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                join FINANCIALREPORT innerFinancialReport1 on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
                join CORPORATION oInnerCorporation on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
                where innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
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
  and oElementOfFinancialStatement.HASMETRICVALUE > (
    select max(innerElementOfFinancialStatement1.HASMETRICVALUE)
    from EXPENSE oInnerEXPENSE
    join ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 on oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID
    join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    join FINANCIALREPORT innerFinancialReport1 on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
    join CORPORATION oInnerCorporation on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
    where innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly'
      and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2014
      and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2018
      and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
  )
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package is Fiben, the namespace of the input files; the example name Shop in the rules was not used.",
    "Each entity is mapped with @Entity and @Table(name, schema = \"{{schema}}\"); entity names default to the class names, and the fields are named as the input properties with explicit @Column names identical to the property names.",
    "The table primary keys are mapped as @Id only, with no generator, since the caller writes no rows. Primitive long is used for the non-null key columns and boxed Long for nullable BIGINT columns.",
    "DateOnly? maps to java.time.LocalDate, string maps to String, double? maps to Double (SQL Server FLOAT), and ISCOMPUTED CHAR(5) maps to String with length 5.",
    "No JPA associations are mapped; the joins are written as explicit entity joins with ON conditions, which match the source's inner joins and conditions one for one.",
    "The JPQL has no select-item aliases, because JPQL select items carry no names and the caller reads the result by position; the unused alias innerAggResult1 of the source was dropped.",
    "The source SQL file Fiben235.sql is translated to JPQL, so no native SQL and therefore no SqlQuery file is produced.",
    "The Java class and its method are both named Fiben235/fiben235, following the input file name and the method name rule; the JPQL text is kept both inline in the Java method and as fiben235.jpql.",
    "The query has no parameters, so the method takes only EntityManager em and returns Query from em.createQuery(jpql) without running it.",
    "The literal 'yearly' and the numeric literals are kept as they are; the column collation Latin1_General_100_BIN2 applies to the comparison as it does in the source.",
    "Hibernate 7 entity-join syntax with ON conditions, including inside a correlated scalar subquery with max(), is assumed to be supported by hibernate-core 7.4.5.Final."
  ]
}
```