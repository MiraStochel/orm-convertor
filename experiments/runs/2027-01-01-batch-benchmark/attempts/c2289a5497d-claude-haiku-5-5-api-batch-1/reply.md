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
            select oElementOfFinancialStatement.HASMETRICYEARFISCAL, oElementOfFinancialStatement.HASMETRICVALUE, oCorporation.HASLEGALNAME, oElementOfFinancialStatement.HASMETRICSTARTQUARTER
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
```jpql
select oElementOfFinancialStatement.HASMETRICYEARFISCAL, oElementOfFinancialStatement.HASMETRICVALUE, oCorporation.HASLEGALNAME, oElementOfFinancialStatement.HASMETRICSTARTQUARTER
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
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, not the Shop example in the instructions.",
    "Every entity is mapped with @Table(schema = \"{{schema}}\") and explicit @Column names equal to the SQL column names; no associations are mapped, because the query joins are written as HQL entity joins with explicit ON conditions that reproduce the SQL joins one for one.",
    "Java field and property names are kept exactly as in the input (for example HASMETRICYEARFISCAL, getHASMETRICYEARFISCAL()). Nullable SQL columns are mapped to wrapper types (Long, Double, String); DATE columns to java.time.LocalDate; the FLOAT column HASMETRICVALUE to Double; CHAR(5) ISCOMPUTED to String.",
    "The source query is translated to JPQL, so no native SQL file is written. The method fiben204 returns jakarta.persistence.Query created with em.createQuery(jpql) and does not run it; it takes only EntityManager em, as the source has no parameters.",
    "The projection is positional: the select list keeps the four fields in the source order and the column aliases (oRevenue_hasMetricYearFiscal and so on) are dropped, since each row is read as an Object[] by position.",
    "The SQL identifiers oinnerElementOfFinancialStatement and oInnerElementOfFinancialStatement denote the same alias under the case-insensitive database collation, so one spelling is used throughout.",
    "The predicate APPLICABLEPERIOD = 'quarterly' and the range predicates on HASMETRICYEARFISCAL are kept twice or as written in the source; duplicates do not change the result set.",
    "The correlated scalar subquery on the right of HASMETRICVALUE < (...) references the outer alias oCorporation, as in the source; it must return at most one row per outer row, as in the source. If it returns more, both the source and the translation fail with a subquery error.",
    "No DISTINCT is used, so duplicate rows are preserved as in the source SQL.",
    "String columns are mapped without JdbcTypeCode; with hibernate.use_nationalized_character_data off they bind as varchar, which is converted to nvarchar when compared with the BIN2 columns. The literals used ('Q1', 'Q2', 'quarterly') are ASCII, so the comparisons match the source.",
    "The entity class names are the entity names used in the JPQL, since Hibernate's default entity name is the unqualified class name.",
    "Each entity has the default no-argument constructor and the primary key is the primitive long, as the input declares it non-nullable."
  ]
}
```