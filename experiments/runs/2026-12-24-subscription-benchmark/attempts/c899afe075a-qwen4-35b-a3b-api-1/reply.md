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

FILE: Fiben224.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben224 {

    public static Query fiben224(EntityManager em) {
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
                  and oElementOfFinancialStatement.HASMETRICYEARFISCAL > (
                      select avg(innerElementOfFinancialStatement1.HASMETRICVALUE)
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
                        and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017
                        and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
                        and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
                  )
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: Fiben224.jpql | JpqlQuery
```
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
  and oElementOfFinancialStatement.HASMETRICYEARFISCAL > (
      select avg(innerElementOfFinancialStatement1.HASMETRICVALUE)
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
        and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017
        and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019
        and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
  )
```

REPORT:

```json
{
  "model": "Claude Opus 5 (claude-opus-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the answer form shows 'package Shop;' as an example, but rule 5 says to keep the namespace of the input; the input namespace is 'Fiben', so every file uses 'package Fiben;'.",
    "Type mapping: C# long -> java.lang.Long (boxed, because the source properties are nullable), double? -> java.lang.Double, DateOnly? -> java.time.LocalDate (SQL Server DATE), string? -> java.lang.String. Nullable reference/value columns are boxed types and stay null.",
    "Every table is written with the schema literally: @Table(name = \"...\", schema = \"{{schema}}\"); column names are given explicitly with @Column so the default naming strategy cannot alter them. Column lengths mirror the DDL (1024 for nvarchar, 5 for the CHAR(5) ISCOMPUTED).",
    "The input declares no associations, so the query cannot use path-expression joins: the JPQL uses implicit cross joins in the FROM clause plus equality predicates in the WHERE clause, which is row-for-row equivalent to the INNER JOINs of the source (NULL operands fail both forms). The same holds for the correlated scalar subquery, which keeps the reference to the outer alias oCorporation.HASLEGALNAME.",
    "The source SQL carries its filter values as literals (2019, 2017, 'yearly'), so the query method takes only the EntityManager and has no parameters; literals are written inline in the JPQL.",
    "The query is a projection, so the method returns jakarta.persistence.Query from em.createQuery(jpql); the four select items are in the required order and each row comes back as an Object[] of them. Column aliases of the source (oEXPENSE_hasMetricYearFiscal, ...) carry no meaning in JPQL and are omitted; only the order and the values are compared.",
    "The source query id is 'fiben224' and its file is 'Fiben224.sql'. The method keeps the query id 'fiben224'; the class and its file are named 'Fiben224' after the input file, and the JPQL file is named after that class (Fiben224.jpql) so that file, class and method refer to one another.",
    "No entity relationships, no cascade, no fetch or lazy configuration: only the tables and columns of the DDL are mapped, and nothing is created, altered or dropped.",
    "The AVG of a FLOAT column in SQL Server yields a float; the JPQL avg() over the Double property is compared with the Long HASMETRICYEARFISCAL exactly as the T-SQL compares them, and a NULL average filters the row out in both cases."
  ]
}
```