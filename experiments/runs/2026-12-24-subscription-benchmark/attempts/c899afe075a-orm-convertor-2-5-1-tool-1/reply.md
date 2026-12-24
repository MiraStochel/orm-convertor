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
    @Column(name = "CORPORATIONID")
    private Long CORPORATIONID;

    @Column(name = "ISCLASSIFIEDBY", nullable = true)
    private Long ISCLASSIFIEDBY;

    @Column(name = "ISDOMICILEDIN", nullable = true)
    private Long ISDOMICILEDIN;

    @Column(name = "HASTICKERSYMBOL", length = 1024, nullable = true)
    @Nationalized
    private String HASTICKERSYMBOL;

    @Column(name = "HASLEGALNAME", length = 1024, nullable = true)
    @Nationalized
    private String HASLEGALNAME;

    public Long getCORPORATIONID() {
        return CORPORATIONID;
    }

    public void setCORPORATIONID(Long value) {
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "ELEMENTOFFINANCIALSTATEMENT", schema = "{{schema}}")
public class ELEMENTOFFINANCIALSTATEMENT {

    @Id
    @Column(name = "ELEMENTOFFINANCIALSTATEMENTID")
    private Long ELEMENTOFFINANCIALSTATEMENTID;

    @Column(name = "HASMETRICYEARCALENDAR", nullable = true)
    private Long HASMETRICYEARCALENDAR;

    @Column(name = "HASMETRICSTARTDATE", nullable = true)
    private LocalDate HASMETRICSTARTDATE;

    @Column(name = "HASDOCUMENTTYPE", length = 1024, nullable = true)
    @Nationalized
    private String HASDOCUMENTTYPE;

    @Column(name = "HASMETRICENDQUARTER", length = 1024, nullable = true)
    @Nationalized
    private String HASMETRICENDQUARTER;

    @Column(name = "HASUNIT", length = 1024, nullable = true)
    @Nationalized
    private String HASUNIT;

    @Column(name = "APPLICABLEPERIOD", length = 1024, nullable = true)
    @Nationalized
    private String APPLICABLEPERIOD;

    @Column(name = "HASUNIQUEIDENTIFIER", length = 1024, nullable = true)
    @Nationalized
    private String HASUNIQUEIDENTIFIER;

    @Column(name = "HASMETRICENDDATE", nullable = true)
    private LocalDate HASMETRICENDDATE;

    @Column(name = "ISCOMPUTED", length = 5, nullable = true, columnDefinition = "char(5)")
    private String ISCOMPUTED;

    @Column(name = "HASMETRICVALUE", nullable = true)
    private Double HASMETRICVALUE;

    @Column(name = "HASMETRICYEARFISCAL", nullable = true)
    private Long HASMETRICYEARFISCAL;

    @Column(name = "HASURL", length = 1024, nullable = true)
    @Nationalized
    private String HASURL;

    @Column(name = "HASMETRICCONTEXTDIMENSIONS", length = 1024, nullable = true)
    @Nationalized
    private String HASMETRICCONTEXTDIMENSIONS;

    @Column(name = "HASMETRICSTARTQUARTER", length = 1024, nullable = true)
    @Nationalized
    private String HASMETRICSTARTQUARTER;

    public Long getELEMENTOFFINANCIALSTATEMENTID() {
        return ELEMENTOFFINANCIALSTATEMENTID;
    }

    public void setELEMENTOFFINANCIALSTATEMENTID(Long value) {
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
    @Column(name = "ELEMENTSOFFINANCIALREPORTID")
    private Long ELEMENTSOFFINANCIALREPORTID;

    @Column(name = "ISMEMBEROF", nullable = true)
    private Long ISMEMBEROF;

    public Long getELEMENTSOFFINANCIALREPORTID() {
        return ELEMENTSOFFINANCIALREPORTID;
    }

    public void setELEMENTSOFFINANCIALREPORTID(Long value) {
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

FILE: EXPENSE.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "EXPENSE", schema = "{{schema}}")
public class EXPENSE {

    @Id
    @Column(name = "EXPENSEID")
    private Long EXPENSEID;

    @Column(name = "HASNAME", length = 1024, nullable = true)
    @Nationalized
    private String HASNAME;

    public Long getEXPENSEID() {
        return EXPENSEID;
    }

    public void setEXPENSEID(Long value) {
        this.EXPENSEID = value;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String value) {
        this.HASNAME = value;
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
    @Column(name = "FINANCIALREPORTID")
    private Long FINANCIALREPORTID;

    @Column(name = "ISPROVIDEDBY", nullable = true)
    private Long ISPROVIDEDBY;

    @Column(name = "HASUNIQUEIDENTIFIER", length = 1024, nullable = true)
    @Nationalized
    private String HASUNIQUEIDENTIFIER;

    public Long getFINANCIALREPORTID() {
        return FINANCIALREPORTID;
    }

    public void setFINANCIALREPORTID(Long value) {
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

FILE: Fiben224Query.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class Fiben224Query {
public static Query fiben224(EntityManager em) {
    return em.createQuery("""
        select oElementOfFinancialStatement.HASMETRICYEARFISCAL as oEXPENSE_hasMetricYearFiscal, oElementOfFinancialStatement.HASMETRICVALUE as oEXPENSE_hasMetricValue, oElementOfFinancialStatement.HASMETRICSTARTQUARTER as oElementOfFinancialStatement_hasMetricStartQuarter, oCorporation.HASLEGALNAME as oCorporation_hasLegalName
        from EXPENSE oEXPENSE
            join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement on oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
            join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
            join FINANCIALREPORT FinancialReport1 on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
            join CORPORATION oCorporation on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
        where oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly' and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019 and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019 and oElementOfFinancialStatement.HASMETRICYEARFISCAL > (select avg(innerElementOfFinancialStatement1.HASMETRICVALUE) as innerAggResult1 from EXPENSE oInnerEXPENSE join ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 on oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID join FINANCIALREPORT innerFinancialReport1 on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID join CORPORATION oInnerCorporation on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID where innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly' and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017 and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019 and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME)
        """);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select oElementOfFinancialStatement.HASMETRICYEARFISCAL as oEXPENSE_hasMetricYearFiscal, oElementOfFinancialStatement.HASMETRICVALUE as oEXPENSE_hasMetricValue, oElementOfFinancialStatement.HASMETRICSTARTQUARTER as oElementOfFinancialStatement_hasMetricStartQuarter, oCorporation.HASLEGALNAME as oCorporation_hasLegalName
from EXPENSE oEXPENSE
    join ELEMENTOFFINANCIALSTATEMENT oElementOfFinancialStatement on oEXPENSE.EXPENSEID = oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID
    join ELEMENTSOFFINANCIALREPORT ElementsOfFinancialReport1 on oElementOfFinancialStatement.ELEMENTOFFINANCIALSTATEMENTID = ElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID
    join FINANCIALREPORT FinancialReport1 on ElementsOfFinancialReport1.ISMEMBEROF = FinancialReport1.FINANCIALREPORTID
    join CORPORATION oCorporation on FinancialReport1.ISPROVIDEDBY = oCorporation.CORPORATIONID
where oElementOfFinancialStatement.APPLICABLEPERIOD = 'yearly' and oElementOfFinancialStatement.HASMETRICYEARFISCAL >= 2019 and oElementOfFinancialStatement.HASMETRICYEARFISCAL <= 2019 and oElementOfFinancialStatement.HASMETRICYEARFISCAL > (select avg(innerElementOfFinancialStatement1.HASMETRICVALUE) as innerAggResult1 from EXPENSE oInnerEXPENSE join ELEMENTOFFINANCIALSTATEMENT innerElementOfFinancialStatement1 on oInnerEXPENSE.EXPENSEID = innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID join ELEMENTSOFFINANCIALREPORT innerElementsOfFinancialReport1 on innerElementOfFinancialStatement1.ELEMENTOFFINANCIALSTATEMENTID = innerElementsOfFinancialReport1.ELEMENTSOFFINANCIALREPORTID join FINANCIALREPORT innerFinancialReport1 on innerElementsOfFinancialReport1.ISMEMBEROF = innerFinancialReport1.FINANCIALREPORTID join CORPORATION oInnerCorporation on innerFinancialReport1.ISPROVIDEDBY = oInnerCorporation.CORPORATIONID where innerElementOfFinancialStatement1.APPLICABLEPERIOD = 'yearly' and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL >= 2017 and innerElementOfFinancialStatement1.HASMETRICYEARFISCAL <= 2019 and oCorporation.HASLEGALNAME = oInnerCorporation.HASLEGALNAME)
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (CORPORATION): Table name 'CORPORATION' supplied by the database catalog.",
    "Supplied (CORPORATION): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CORPORATION.CORPORATIONID): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.CORPORATIONID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISCLASSIFIEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISCLASSIFIEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISDOMICILEDIN): Database type BigInt supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.ISDOMICILEDIN): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Length 1024 supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASTICKERSYMBOL): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Length 1024 supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION.HASLEGALNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (CORPORATION): Primary key (CORPORATIONID) supplied by the database catalog from '{{schema}}.CORPORATION'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT): Table name 'ELEMENTOFFINANCIALSTATEMENT' supplied by the database catalog.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ELEMENTOFFINANCIALSTATEMENTID): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ELEMENTOFFINANCIALSTATEMENTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARCALENDAR): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARCALENDAR): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTDATE): Database type Date supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASDOCUMENTTYPE): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASDOCUMENTTYPE): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASDOCUMENTTYPE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDQUARTER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDQUARTER): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDQUARTER): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIT): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIT): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIT): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.APPLICABLEPERIOD): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIQUEIDENTIFIER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIQUEIDENTIFIER): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASUNIQUEIDENTIFIER): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDDATE): Database type Date supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICENDDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED): Database type Char supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED): Length 5 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.ISCOMPUTED): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICVALUE): Database type DoublePrecision supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICVALUE): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARFISCAL): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICYEARFISCAL): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASURL): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASURL): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASURL): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICCONTEXTDIMENSIONS): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICCONTEXTDIMENSIONS): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICCONTEXTDIMENSIONS): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTQUARTER): Database type VarChar supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTQUARTER): Length 1024 supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT.HASMETRICSTARTQUARTER): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTOFFINANCIALSTATEMENT): Primary key (ELEMENTOFFINANCIALSTATEMENTID) supplied by the database catalog from '{{schema}}.ELEMENTOFFINANCIALSTATEMENT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT): Table name 'ELEMENTSOFFINANCIALREPORT' supplied by the database catalog.",
    "Supplied (ELEMENTSOFFINANCIALREPORT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ELEMENTSOFFINANCIALREPORTID): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ELEMENTSOFFINANCIALREPORTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ISMEMBEROF): Database type BigInt supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT.ISMEMBEROF): Nullability (NULL) supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (ELEMENTSOFFINANCIALREPORT): Primary key (ELEMENTSOFFINANCIALREPORTID) supplied by the database catalog from '{{schema}}.ELEMENTSOFFINANCIALREPORT'.",
    "Supplied (EXPENSE): Table name 'EXPENSE' supplied by the database catalog.",
    "Supplied (EXPENSE): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (EXPENSE.EXPENSEID): Database type BigInt supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.EXPENSEID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.HASNAME): Database type VarChar supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.HASNAME): Length 1024 supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE.HASNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (EXPENSE): Primary key (EXPENSEID) supplied by the database catalog from '{{schema}}.EXPENSE'.",
    "Supplied (FINANCIALREPORT): Table name 'FINANCIALREPORT' supplied by the database catalog.",
    "Supplied (FINANCIALREPORT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (FINANCIALREPORT.FINANCIALREPORTID): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.FINANCIALREPORTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.ISPROVIDEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.ISPROVIDEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.HASUNIQUEIDENTIFIER): Database type VarChar supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.HASUNIQUEIDENTIFIER): Length 1024 supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT.HASUNIQUEIDENTIFIER): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Supplied (FINANCIALREPORT): Primary key (FINANCIALREPORTID) supplied by the database catalog from '{{schema}}.FINANCIALREPORT'.",
    "Incompleteness (ELEMENTOFFINANCIALSTATEMENT): The catalog states the foreign key FK_ELEMENTSOFFINANCIALREPORT_ELEMENTOFFINANCIALSTATEMENT towards 'ELEMENTSOFFINANCIALREPORT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ELEMENTSOFFINANCIALREPORT): The catalog states the foreign key FK_ELEMENTSOFFINANCIALREPORT_ISMEMBEROF_FINANCIALREPORT towards 'FINANCIALREPORT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (EXPENSE): The catalog states the foreign key FK_ELEMENTOFFINANCIALSTATEMENT_EXPENSE towards 'ELEMENTOFFINANCIALSTATEMENT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (FINANCIALREPORT): The catalog states the foreign key FK_FINANCIALREPORT_ISPROVIDEDBY_CORPORATION towards 'CORPORATION', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```
