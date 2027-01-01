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
            select oElementOfFinancialStatement.HASMETRICYEARFISCAL as oRevenue_hasMetricYearFiscal, oElementOfFinancialStatement.HASMETRICVALUE as oRevenue_hasMetricValue, oCorporation.HASLEGALNAME as oCorporation_hasLegalName, oElementOfFinancialStatement.HASMETRICSTARTQUARTER as oElementOfFinancialStatement_hasMetricStartQuarter
            from REVENUE oRevenue
            join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement on oRevenue.REVENUEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
            join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FINANCIALREPORT FinancialReport1 on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
            join CORPORATION oCorporation on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
            where oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2'
              and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
              and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
              and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
              and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
              and oElementOfFinancialStatement.HASMETRICVALUE < (
                select oInnerElementOfFinancialStatement.HASMETRICVALUE
                from REVENUE oInnerRevenue
                join ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement on oInnerRevenue.REVENUEID = oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
                join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 on oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                join FINANCIALREPORT innerFinancialReport1 on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
                join CORPORATION oInnerCorporation on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
                where oInnerElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q1'
                  and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
                  and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
                  and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
                  and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
                  and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
              )
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: fiben204.jpql | JpqlQuery
```
select oElementOfFinancialStatement.HASMETRICYEARFISCAL as oRevenue_hasMetricYearFiscal, oElementOfFinancialStatement.HASMETRICVALUE as oRevenue_hasMetricValue, oCorporation.HASLEGALNAME as oCorporation_hasLegalName, oElementOfFinancialStatement.HASMETRICSTARTQUARTER as oElementOfFinancialStatement_hasMetricStartQuarter
from REVENUE oRevenue
join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement on oRevenue.REVENUEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
join FINANCIALREPORT FinancialReport1 on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
join CORPORATION oCorporation on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
where oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2'
  and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
  and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
  and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
  and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
  and oElementOfFinancialStatement.HASMETRICVALUE < (
    select oInnerElementOfFinancialStatement.HASMETRICVALUE
    from REVENUE oInnerRevenue
    join ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement on oInnerRevenue.REVENUEID = oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
    join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 on oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    join FINANCIALREPORT innerFinancialReport1 on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
    join CORPORATION oInnerCorporation on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
    where oInnerElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q1'
      and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
      and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
      and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
      and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
      and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
  )
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, not the example name Shop.",
    "Entity classes are named and mapped as in the input (entity name = class name), with @Table(schema = \"{{schema}}\") on each; no associations are mapped because the input has none, so the foreign-key columns (ISCLASSIFIEDBY, ISDOMICILEDIN, ISMEMBEROF, ISPROVIDEDBY) stay plain columns.",
    "The primary keys are primitive long (non-null BIGINT); nullable BIGINT columns are Long, FLOAT is Double, DATE is LocalDate (DateOnly), NVARCHAR and CHAR(5) are String without columnDefinition, which has no effect on reads because no schema validation is run.",
    "Column names are given with explicit @Column names equal to the table column names; the default physical naming strategy is otherwise not relied upon.",
    "The query is written as JPQL with ad hoc entity joins (join Entity alias on condition), since the input joins tables without relations; the joins and the WHERE predicates are kept one to one, including the duplicated APPLICABLEPERIOD and the pair of HASMETRICYEARFISCAL bounds.",
    "The literals 'Q2', 'quarterly', 'Q1', 2020 are kept as literals; the query has no parameters, so the method takes only EntityManager em.",
    "The inner subquery alias written as oinnerElementOfFinancialStatement in the input is written as oInnerElementOfFinancialStatement everywhere, because JPQL/HQL aliases are resolved case-sensitively while the SQL Server collation would accept both spellings.",
    "The select aliases of the outer query are kept with 'as'; the aliases of the inner scalar subquery are dropped, since they do not change its single value.",
    "The query is not native SQL, so no SqlQuery file is written; the source file Fiben204.sql is translated to JPQL.",
    "The method is named fiben204 and returns jakarta.persistence.Query from em.createQuery(jpql), rows coming back as Object[] in the select order; the JPQL is inlined in the Java file as a text block and also written as fiben204.jpql with the same text.",
    "The Java query file is named Fiben204.java after the source file name and its class; the JPQL file is named fiben204.jpql after the method name, as the rule MethodName.jpql states.",
    "The scalar subquery returns several rows for some data, SQL Server then raises an error in both the source and the translation; this behaviour is kept, not guarded.",
    "The translation was not compiled or run; its correctness against SQL Server rests on the reading of Hibernate 7 HQL rules for entity joins, correlated subqueries and comparison with a parenthesised subquery."
  ]
}
```