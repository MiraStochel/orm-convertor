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

    @Column(name = "HASTICKERSYMBOL", length = 1024)
    private String HASTICKERSYMBOL;

    @Column(name = "HASLEGALNAME", length = 1024)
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

    @Column(name = "HASUNIQUEIDENTIFIER", length = 1024)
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

    @Column(name = "HASNAME", length = 1024)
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

FILE: fiben204.java | JavaQuery

```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class fiben204 {

    public static Query fiben204(EntityManager em) {
        String jpql = """
                select oElementOfFinancialStatement.HASMETRICYEARFISCAL,
                       oElementOfFinancialStatement.HASMETRICVALUE,
                       oCorporation.HASLEGALNAME,
                       oElementOfFinancialStatement.HASMETRICSTARTQUARTER
                  from REVENUE oRevenue
                  inner join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement
                          on oRevenue.REVENUEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
                  inner join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1
                          on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                  inner join FINANCIALREPORT FinancialReport1
                          on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
                  inner join CORPORATION oCorporation
                          on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
                 where oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2'
                   and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
                   and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
                   and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
                   and oElementOfFinancialStatement.HASMETRICVALUE < (
                         select oInnerElementOfFinancialStatement.HASMETRICVALUE
                           from REVENUE oInnerRevenue
                           inner join ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement
                                   on oInnerRevenue.REVENUEID = oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
                           inner join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1
                                   on oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                           inner join FINANCIALREPORT innerFinancialReport1
                                   on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
                           inner join CORPORATION oInnerCorporation
                                   on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
                          where oInnerElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q1'
                            and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
                            and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
                            and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
                            and oInnerCorporation.HASLEGALNAME = oCorporation.HASLEGALNAME
                       )
                """;
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: fiben204.jpql | JpqlQuery

```
select oElementOfFinancialStatement.HASMETRICYEARFISCAL,
       oElementOfFinancialStatement.HASMETRICVALUE,
       oCorporation.HASLEGALNAME,
       oElementOfFinancialStatement.HASMETRICSTARTQUARTER
  from REVENUE oRevenue
  inner join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement
          on oRevenue.REVENUEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
  inner join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1
          on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
  inner join FINANCIALREPORT FinancialReport1
          on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
  inner join CORPORATION oCorporation
          on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
 where oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2'
   and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
   and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
   and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
   and oElementOfFinancialStatement.HASMETRICVALUE < (
         select oInnerElementOfFinancialStatement.HASMETRICVALUE
           from REVENUE oInnerRevenue
           inner join ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement
                   on oInnerRevenue.REVENUEID = oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
           inner join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1
                   on oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
           inner join FINANCIALREPORT innerFinancialReport1
                   on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
           inner join CORPORATION oInnerCorporation
                   on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
          where oInnerElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q1'
            and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
            and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
            and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
            and oInnerCorporation.HASLEGALNAME = oCorporation.HASLEGALNAME
       )
```

REPORT:

```json
{
  "model": "Anthropic Claude (the exact model name and version were not disclosed to me inside this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the specification writes `package Shop;` as an example and then says the package is 'the namespace of the input where it has one'; the input namespace is `Fiben`, so every file uses `package Fiben;`. All files (entities and query) use the same package, so the caller compiles them as-is.",
    "The five entities carry only the scalar columns of the source classes: no associations are mapped, because the C# input has no navigation properties and the SQL joins on key columns directly. `fiben204` therefore uses HQL ad-hoc (unrelated-entity) joins with an explicit ON clause, which Hibernate ORM 6/7 supports, reproducing the INNER JOIN graph of the source SQL one for one.",
    "Type mapping: `long` -> `long`, `long?` -> `java.lang.Long`, `double?` -> `java.lang.Double` (SQL `float`), `string?` -> `java.lang.String`, `DateOnly?` -> `java.time.LocalDate`. Column lengths (1024 for nvarchar, 5 for the CHAR(5) column) are given for fidelity only; schema generation is off, so they only document the mapping. The Latin1_General_100_BIN2 collations need no mapping because every string comparison is done by the database inside the generated SQL.",
    "Every table is qualified with the schema placeholder: `@Table(name = \"<TABLE>\", schema = \"{{schema}}\")`; no table, column, sequence or identity is created, altered or dropped.",
    "`fiben204` is a projection, so the method returns a raw `jakarta.persistence.Query` built with `em.createQuery(jpql)` and the select clause lists the four required paths in the source order (HASMETRICYEARFISCAL, HASMETRICVALUE, HASLEGALNAME, HASMETRICSTARTQUARTER); a multi-selection JPQL query yields one `Object[]` per row, read by the caller in that order.",
    "The source query has no parameters (all values are literals 'Q2', 'Q1', 'quarterly' and 2020), so the translated method takes only the `EntityManager` and sets no parameter; the literals are kept inline. The query is not executed by the method.",
    "The source SQL repeats the predicate `APPLICABLEPERIOD = 'quarterly'` twice in the outer and in the inner query; the duplicate was written once in the JPQL because it cannot change the row set. Row order is not compared, so no ORDER BY was added.",
    "The scalar subquery is kept as a correlated scalar subquery (`HASMETRICVALUE < (select ...)`) referencing the outer alias `oCorporation.HASLEGALNAME`; its NULL and multi-row behaviour matches T-SQL, since the translated statement is still evaluated by SQL Server 2022.",
    "JPQL was preferred to native SQL, so no `SqlQuery` file is emitted. Because the JPQL is embedded as a text block in `fiben204.java`, the method is self-contained and compiles with only Jakarta Persistence and Hibernate on the class path.",
    "Class, property, alias, query and file names are kept exactly as in the input (lower-case query name `fiben204` for the class, method and `.java`/`.jpql` file names).",
    "No tool, repository, web page, file or external context was used; everything above comes from this single message. I did not run or compile anything."
  ]
}
```