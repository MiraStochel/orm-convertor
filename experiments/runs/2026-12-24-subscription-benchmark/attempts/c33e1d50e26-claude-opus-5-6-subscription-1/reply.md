FILE: FINANCIALSERVICEACCOUNT.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "FINANCIALSERVICEACCOUNT", schema = "{{schema}}")
public class FINANCIALSERVICEACCOUNT {

    @Id
    @Column(name = "FINANCIALSERVICEACCOUNTID", nullable = false)
    private Long FINANCIALSERVICEACCOUNTID;

    @Column(name = "ISOWNEDBY")
    private Long ISOWNEDBY;

    @Column(name = "ISMANAGEDBY")
    private Long ISMANAGEDBY;

    @Column(name = "HASACCOUNTNUMBER")
    private Integer HASACCOUNTNUMBER;

    @Column(name = "HASSTARTDATE")
    private LocalDateTime HASSTARTDATE;

    public FINANCIALSERVICEACCOUNT() {
    }

    public Long getFINANCIALSERVICEACCOUNTID() {
        return FINANCIALSERVICEACCOUNTID;
    }

    public void setFINANCIALSERVICEACCOUNTID(Long value) {
        this.FINANCIALSERVICEACCOUNTID = value;
    }

    public Long getISOWNEDBY() {
        return ISOWNEDBY;
    }

    public void setISOWNEDBY(Long value) {
        this.ISOWNEDBY = value;
    }

    public Long getISMANAGEDBY() {
        return ISMANAGEDBY;
    }

    public void setISMANAGEDBY(Long value) {
        this.ISMANAGEDBY = value;
    }

    public Integer getHASACCOUNTNUMBER() {
        return HASACCOUNTNUMBER;
    }

    public void setHASACCOUNTNUMBER(Integer value) {
        this.HASACCOUNTNUMBER = value;
    }

    public LocalDateTime getHASSTARTDATE() {
        return HASSTARTDATE;
    }

    public void setHASSTARTDATE(LocalDateTime value) {
        this.HASSTARTDATE = value;
    }
}
```

FILE: LISTEDSECURITY.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "LISTEDSECURITY", schema = "{{schema}}")
public class LISTEDSECURITY {

    @Id
    @Column(name = "LISTEDSECURITYID", nullable = false)
    private Long LISTEDSECURITYID;

    @Column(name = "HASLASTTRADEDVALUE")
    private Long HASLASTTRADEDVALUE;

    @Column(name = "HASLISTINGDATE")
    private LocalDateTime HASLISTINGDATE;

    @Column(name = "HASTICKERSYMBOL", length = 1024)
    private String HASTICKERSYMBOL;

    @Column(name = "HASLEGALNAME", length = 1024)
    private String HASLEGALNAME;

    public LISTEDSECURITY() {
    }

    public Long getLISTEDSECURITYID() {
        return LISTEDSECURITYID;
    }

    public void setLISTEDSECURITYID(Long value) {
        this.LISTEDSECURITYID = value;
    }

    public Long getHASLASTTRADEDVALUE() {
        return HASLASTTRADEDVALUE;
    }

    public void setHASLASTTRADEDVALUE(Long value) {
        this.HASLASTTRADEDVALUE = value;
    }

    public LocalDateTime getHASLISTINGDATE() {
        return HASLISTINGDATE;
    }

    public void setHASLISTINGDATE(LocalDateTime value) {
        this.HASLISTINGDATE = value;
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

FILE: PERSON.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PERSON", schema = "{{schema}}")
public class PERSON {

    @Id
    @Column(name = "PERSONID", nullable = false)
    private Long PERSONID;

    @Column(name = "HASPLACEOFBIRTH")
    private Long HASPLACEOFBIRTH;

    @Column(name = "HASCITIZENSHIP")
    private Long HASCITIZENSHIP;

    @Column(name = "HASGENDER", length = 1024)
    private String HASGENDER;

    @Column(name = "HASDATEOFBIRTH")
    private LocalDateTime HASDATEOFBIRTH;

    @Column(name = "HASPERSONNAME", length = 1024)
    private String HASPERSONNAME;

    @Column(name = "HASLASTNAME", length = 1024)
    private String HASLASTNAME;

    @Column(name = "HASFIRSTNAME", length = 1024)
    private String HASFIRSTNAME;

    @Column(name = "HASMIDDLENAMEORINITIAL", length = 1024)
    private String HASMIDDLENAMEORINITIAL;

    public PERSON() {
    }

    public Long getPERSONID() {
        return PERSONID;
    }

    public void setPERSONID(Long value) {
        this.PERSONID = value;
    }

    public Long getHASPLACEOFBIRTH() {
        return HASPLACEOFBIRTH;
    }

    public void setHASPLACEOFBIRTH(Long value) {
        this.HASPLACEOFBIRTH = value;
    }

    public Long getHASCITIZENSHIP() {
        return HASCITIZENSHIP;
    }

    public void setHASCITIZENSHIP(Long value) {
        this.HASCITIZENSHIP = value;
    }

    public String getHASGENDER() {
        return HASGENDER;
    }

    public void setHASGENDER(String value) {
        this.HASGENDER = value;
    }

    public LocalDateTime getHASDATEOFBIRTH() {
        return HASDATEOFBIRTH;
    }

    public void setHASDATEOFBIRTH(LocalDateTime value) {
        this.HASDATEOFBIRTH = value;
    }

    public String getHASPERSONNAME() {
        return HASPERSONNAME;
    }

    public void setHASPERSONNAME(String value) {
        this.HASPERSONNAME = value;
    }

    public String getHASLASTNAME() {
        return HASLASTNAME;
    }

    public void setHASLASTNAME(String value) {
        this.HASLASTNAME = value;
    }

    public String getHASFIRSTNAME() {
        return HASFIRSTNAME;
    }

    public void setHASFIRSTNAME(String value) {
        this.HASFIRSTNAME = value;
    }

    public String getHASMIDDLENAMEORINITIAL() {
        return HASMIDDLENAMEORINITIAL;
    }

    public void setHASMIDDLENAMEORINITIAL(String value) {
        this.HASMIDDLENAMEORINITIAL = value;
    }
}
```

FILE: SECURITIESTRANSACTION.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "SECURITIESTRANSACTION", schema = "{{schema}}")
public class SECURITIESTRANSACTION {

    @Id
    @Column(name = "SECURITIESTRANSACTIONID", nullable = false)
    private Long SECURITIESTRANSACTIONID;

    @Column(name = "ISFACILITATEDBY")
    private Long ISFACILITATEDBY;

    @Column(name = "HASPRICE")
    private Long HASPRICE;

    @Column(name = "REFERSTO")
    private Long REFERSTO;

    @Column(name = "HASTYPE", length = 1024)
    private String HASTYPE;

    @Column(name = "HASSETTLEMENTDATE")
    private LocalDateTime HASSETTLEMENTDATE;

    @Column(name = "HASCOUNT")
    private Double HASCOUNT;

    public SECURITIESTRANSACTION() {
    }

    public Long getSECURITIESTRANSACTIONID() {
        return SECURITIESTRANSACTIONID;
    }

    public void setSECURITIESTRANSACTIONID(Long value) {
        this.SECURITIESTRANSACTIONID = value;
    }

    public Long getISFACILITATEDBY() {
        return ISFACILITATEDBY;
    }

    public void setISFACILITATEDBY(Long value) {
        this.ISFACILITATEDBY = value;
    }

    public Long getHASPRICE() {
        return HASPRICE;
    }

    public void setHASPRICE(Long value) {
        this.HASPRICE = value;
    }

    public Long getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(Long value) {
        this.REFERSTO = value;
    }

    public String getHASTYPE() {
        return HASTYPE;
    }

    public void setHASTYPE(String value) {
        this.HASTYPE = value;
    }

    public LocalDateTime getHASSETTLEMENTDATE() {
        return HASSETTLEMENTDATE;
    }

    public void setHASSETTLEMENTDATE(LocalDateTime value) {
        this.HASSETTLEMENTDATE = value;
    }

    public Double getHASCOUNT() {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double value) {
        this.HASCOUNT = value;
    }
}
```

FILE: Fiben118.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben118 {

    public static Query fiben118(EntityManager em) {
        String jpql = """
                select oPerson.HASPERSONNAME as oPerson_hasPersonName,
                       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
                       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
                       oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
                       oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate,
                       oSecuritiesTransaction.HASCOUNT as oSecuritiesTransaction_hasCount
                from SECURITIESTRANSACTION oSecuritiesTransaction
                inner join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
                inner join FINANCIALSERVICEACCOUNT financialServiceAccount1 on oSecuritiesTransaction.ISFACILITATEDBY = financialServiceAccount1.FINANCIALSERVICEACCOUNTID
                inner join PERSON oPerson on financialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
                where oSecuritiesTransaction.HASTYPE = '1'
                  and oSecuritiesTransaction.HASSETTLEMENTDATE >= datetime 2016-01-01 00:00:00
                  and oSecuritiesTransaction.HASSETTLEMENTDATE <= datetime 2016-12-31 23:59:00
                  and oListedSecurity.HASLEGALNAME in (
                    select oInnerListedSecurity.HASLEGALNAME
                    from SECURITIESTRANSACTION oInnerSecuritiesTransaction
                    inner join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
                    inner join FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 on oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                    inner join PERSON oInnerPerson on innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
                    where oInnerSecuritiesTransaction.HASTYPE = '2'
                      and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
                      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= datetime 2016-01-01 00:00:00
                      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= datetime 2016-12-31 23:59:00
                  )
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: Fiben118.jpql | JpqlQuery
```jpql
select oPerson.HASPERSONNAME as oPerson_hasPersonName,
       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
       oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
       oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate,
       oSecuritiesTransaction.HASCOUNT as oSecuritiesTransaction_hasCount
from SECURITIESTRANSACTION oSecuritiesTransaction
inner join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
inner join FINANCIALSERVICEACCOUNT financialServiceAccount1 on oSecuritiesTransaction.ISFACILITATEDBY = financialServiceAccount1.FINANCIALSERVICEACCOUNTID
inner join PERSON oPerson on financialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
where oSecuritiesTransaction.HASTYPE = '1'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= datetime 2016-01-01 00:00:00
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= datetime 2016-12-31 23:59:00
  and oListedSecurity.HASLEGALNAME in (
    select oInnerListedSecurity.HASLEGALNAME
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction
    inner join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
    inner join FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 on oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    inner join PERSON oInnerPerson on innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
    where oInnerSecuritiesTransaction.HASTYPE = '2'
      and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= datetime 2016-01-01 00:00:00
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= datetime 2016-12-31 23:59:00
  )
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address (value omitted here); it was not used in the translation.",
    "The interface supplied environment details: working directory, platform, shell, OS version, current date and model name; only the model name was used, for this report.",
    "The interface supplied general system instructions (agent identity, time estimates, handling of downloaded files); they did not affect the translation."
  ],
  "assumptions": [
    "The package is Fiben, the namespace of the input, with its capitalisation kept.",
    "Class and property names keep the upper-case spelling of the input; the annotations are on the fields, so the attribute names in the query are exactly those names.",
    "Foreign key columns stay plain Long attributes, as in the input classes, and the query uses entity joins with explicit on conditions instead of mapped associations.",
    "DateTime? is mapped to java.time.LocalDateTime, long and long? to Long, int? to Integer, double? to Double; the identifiers use the wrapper type Long.",
    "The NVARCHAR columns are mapped as plain String without a Hibernate-specific nationalized annotation, because the SQL Server driver reads them correctly with getString; the literals in the query are ASCII only.",
    "The date strings of the source are written as HQL datetime literals with the same values; their zero milliseconds are dropped.",
    "The query uses Hibernate's HQL extensions to JPQL (entity joins and datetime literals), so no native SQL file is needed.",
    "The query class and the .jpql file are named Fiben118 after the source file Fiben118.sql, and the method is named fiben118 as the caller names it.",
    "The alias FinancialServiceAccount1 is written financialServiceAccount1, and the column alias inside the IN subquery is omitted; neither affects the result.",
    "The code was not compiled or run."
  ]
}
```