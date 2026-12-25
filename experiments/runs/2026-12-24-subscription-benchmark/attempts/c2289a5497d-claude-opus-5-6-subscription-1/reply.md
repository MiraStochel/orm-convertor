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

    public CORPORATION() {
    }

    public long getCORPORATIONID() {
        return CORPORATIONID;
    }

    public void setCORPORATIONID(long value) {
        this.CORPORATIONID = value;
    }

    public Long getISCLASSIFIEDBY() {
        return ISCLASSIFIEDBY;
    }

    public void setISCLASSIFIEDBY(Long value) {
        this.ISCLASSIFIEDBY = value;
    }

    public Long getISDOMICILEDIN() {
        return ISDOMICILEDIN;
    }

    public void setISDOMICILEDIN(Long value) {
        this.ISDOMICILEDIN = value;
    }

    public String getHASTICKERSYMBOL() {
        return HASTICKERSYMBOL;
    }

    public void setHASTICKERSYMBOL(String value) {
        this.HASTICKERSYMBOL = value;
    }

    public String getHASLEGALNAME() {
        return HASLEGALNAME;
    }

    public void setHASLEGALNAME(String value) {
        this.HASLEGALNAME = value;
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

    public ELEMENTOFFINANCIALSTATEMENT() {
    }

    public long getELEMENTOFFINANCIALSTATEMENTID() {
        return ELEMENTOFFINANCIALSTATEMENTID;
    }

    public void setELEMENTOFFINANCIALSTATEMENTID(long value) {
        this.ELEMENTOFFINANCIALSTATEMENTID = value;
    }

    public Long getHASMETRICYEARCALENDAR() {
        return HASMETRICYEARCALENDAR;
    }

    public void setHASMETRICYEARCALENDAR(Long value) {
        this.HASMETRICYEARCALENDAR = value;
    }

    public LocalDate getHASMETRICSTARTDATE() {
        return HASMETRICSTARTDATE;
    }

    public void setHASMETRICSTARTDATE(LocalDate value) {
        this.HASMETRICSTARTDATE = value;
    }

    public String getHASDOCUMENTTYPE() {
        return HASDOCUMENTTYPE;
    }

    public void setHASDOCUMENTTYPE(String value) {
        this.HASDOCUMENTTYPE = value;
    }

    public String getHASMETRICENDQUARTER() {
        return HASMETRICENDQUARTER;
    }

    public void setHASMETRICENDQUARTER(String value) {
        this.HASMETRICENDQUARTER = value;
    }

    public String getHASUNIT() {
        return HASUNIT;
    }

    public void setHASUNIT(String value) {
        this.HASUNIT = value;
    }

    public String getAPPLICABLEPERIOD() {
        return APPLICABLEPERIOD;
    }

    public void setAPPLICABLEPERIOD(String value) {
        this.APPLICABLEPERIOD = value;
    }

    public String getHASUNIQUEIDENTIFIER() {
        return HASUNIQUEIDENTIFIER;
    }

    public void setHASUNIQUEIDENTIFIER(String value) {
        this.HASUNIQUEIDENTIFIER = value;
    }

    public LocalDate getHASMETRICENDDATE() {
        return HASMETRICENDDATE;
    }

    public void setHASMETRICENDDATE(LocalDate value) {
        this.HASMETRICENDDATE = value;
    }

    public String getISCOMPUTED() {
        return ISCOMPUTED;
    }

    public void setISCOMPUTED(String value) {
        this.ISCOMPUTED = value;
    }

    public Double getHASMETRICVALUE() {
        return HASMETRICVALUE;
    }

    public void setHASMETRICVALUE(Double value) {
        this.HASMETRICVALUE = value;
    }

    public Long getHASMETRICYEARFISCAL() {
        return HASMETRICYEARFISCAL;
    }

    public void setHASMETRICYEARFISCAL(Long value) {
        this.HASMETRICYEARFISCAL = value;
    }

    public String getHASURL() {
        return HASURL;
    }

    public void setHASURL(String value) {
        this.HASURL = value;
    }

    public String getHASMETRICCONTEXTDIMENSIONS() {
        return HASMETRICCONTEXTDIMENSIONS;
    }

    public void setHASMETRICCONTEXTDIMENSIONS(String value) {
        this.HASMETRICCONTEXTDIMENSIONS = value;
    }

    public String getHASMETRICSTARTQUARTER() {
        return HASMETRICSTARTQUARTER;
    }

    public void setHASMETRICSTARTQUARTER(String value) {
        this.HASMETRICSTARTQUARTER = value;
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

    public void setELEMENTSOFFINANCIALREPORTID(long value) {
        this.ELEMENTSOFFINANCIALREPORTID = value;
    }

    public Long getISMEMBEROF() {
        return ISMEMBEROF;
    }

    public void setISMEMBEROF(Long value) {
        this.ISMEMBEROF = value;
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

    public FINANCIALREPORT() {
    }

    public long getFINANCIALREPORTID() {
        return FINANCIALREPORTID;
    }

    public void setFINANCIALREPORTID(long value) {
        this.FINANCIALREPORTID = value;
    }

    public Long getISPROVIDEDBY() {
        return ISPROVIDEDBY;
    }

    public void setISPROVIDEDBY(Long value) {
        this.ISPROVIDEDBY = value;
    }

    public String getHASUNIQUEIDENTIFIER() {
        return HASUNIQUEIDENTIFIER;
    }

    public void setHASUNIQUEIDENTIFIER(String value) {
        this.HASUNIQUEIDENTIFIER = value;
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

    public REVENUE() {
    }

    public long getREVENUEID() {
        return REVENUEID;
    }

    public void setREVENUEID(long value) {
        this.REVENUEID = value;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String value) {
        this.HASNAME = value;
    }
}
```

FILE: Fiben204.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben204 {

    private static final String JPQL = """
            select oElementOfFinancialStatement.HASMETRICYEARFISCAL as oRevenue_hasMetricYearFiscal,
                   oElementOfFinancialStatement.HASMETRICVALUE as oRevenue_hasMetricValue,
                   oCorporation.HASLEGALNAME as oCorporation_hasLegalName,
                   oElementOfFinancialStatement.HASMETRICSTARTQUARTER as oElementOfFinancialStatement_hasMetricStartQuarter
            from REVENUE oRevenue
            inner join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement on oRevenue.REVENUEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
            inner join ELEMENTSOFFINANCIALREPORT elementsOfFinancialReport1 on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = elementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            inner join FINANCIALREPORT financialReport1 on elementsOfFinancialReport1.ISMEMBEROF = financialReport1.FINANCIALREPORTID
            inner join CORPORATION oCorporation on financialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
            where oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2'
              and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
              and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
              and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
              and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
              and oElementOfFinancialStatement.HASMETRICVALUE < (
                select oInnerElementOfFinancialStatement.HASMETRICVALUE
                from REVENUE oInnerRevenue
                inner join ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement on oInnerRevenue.REVENUEID = oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
                inner join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 on oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
                inner join FINANCIALREPORT innerFinancialReport1 on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
                inner join CORPORATION oInnerCorporation on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
                where oInnerElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q1'
                  and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
                  and oInnerElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
                  and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
                  and oInnerElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
                  and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME
              )
            """;

    private Fiben204() {
    }

    public static Query fiben204(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: Fiben204.jpql | JpqlQuery
```jpql
select oElementOfFinancialStatement.HASMETRICYEARFISCAL as oRevenue_hasMetricYearFiscal,
       oElementOfFinancialStatement.HASMETRICVALUE as oRevenue_hasMetricValue,
       oCorporation.HASLEGALNAME as oCorporation_hasLegalName,
       oElementOfFinancialStatement.HASMETRICSTARTQUARTER as oElementOfFinancialStatement_hasMetricStartQuarter
from REVENUE oRevenue
inner join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement on oRevenue.REVENUEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
inner join ELEMENTSOFFINANCIALREPORT elementsOfFinancialReport1 on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = elementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
inner join FINANCIALREPORT financialReport1 on elementsOfFinancialReport1.ISMEMBEROF = financialReport1.FINANCIALREPORTID
inner join CORPORATION oCorporation on financialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
where oElementOfFinancialStatement.HASMETRICSTARTQUARTER = 'Q2'
  and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
  and oElementOfFinancialStatement.APPLICABLEPERIOD = 'quarterly'
  and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2020
  and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2020
  and oElementOfFinancialStatement.HASMETRICVALUE < (
    select oInnerElementOfFinancialStatement.HASMETRICVALUE
    from REVENUE oInnerRevenue
    inner join ELEMENTOFFINANCIALSTATEMENT oInnerElementOfFinancialStatement on oInnerRevenue.REVENUEID = oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
    inner join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 on oInnerElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    inner join FINANCIALREPORT innerFinancialReport1 on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID
    inner join CORPORATION oInnerCorporation on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Supplied by the interface, not used in the translation: a system prompt identifying the assistant as a Claude agent built on the Claude Agent SDK, with general instructions (among them guidance on time estimates)",
    "Supplied by the interface, not used in the translation: the user's email address",
    "Supplied by the interface, not used in the translation: environment details (working directory, platform, shell, OS version, current date) and handling notes for downloaded files",
    "Supplied by the interface, used only for the model field of this report: the model name and ID"
  ],
  "assumptions": [
    "The namespace Fiben of the input becomes the Java package Fiben, with its capitalisation kept.",
    "Class and property names keep the upper-case spelling of the input; the getters and setters are 'get'/'set' followed by the unchanged property name. The mapping annotations stand on the fields, so Hibernate uses field access and the JPQL attribute names equal the source property names.",
    "Foreign key columns are mapped as plain Long attributes, as in the input, and not as associations; the query uses Hibernate's entity joins with explicit 'on' conditions.",
    "DateOnly? is mapped to java.time.LocalDate, long? to Long, double? to Double, and the non-nullable long keys to primitive long.",
    "The NVARCHAR columns are mapped as plain String without Hibernate's @Nationalized, so that only jakarta.persistence annotations are used; the string literals of the query should then be rendered as non-national literals, as in the source.",
    "The source spells one alias in two ways (oInnerElementOfFinancialStatement and oinnerElementOfFinancialStatement), which is equivalent under the case-insensitive database collation; the JPQL uses one spelling. The aliases ElementsOfFinancialReport1 and FinancialReport1 begin with a lower-case letter in the JPQL.",
    "The repeated APPLICABLEPERIOD predicate is kept as in the source; the column alias inside the scalar subquery is dropped because it has no effect.",
    "The scalar subquery is kept as it is: if it yields more than one row for a corporation name, SQL Server raises the same error as for the source query.",
    "The query class and the JPQL file are named Fiben204 after the source file, and the method fiben204 after the name in the call description.",
    "The code was not compiled or run."
  ]
}
```