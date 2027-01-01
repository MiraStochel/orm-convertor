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
    private long FINANCIALSERVICEACCOUNTID;

    @Column(name = "ISOWNEDBY")
    private Long ISOWNEDBY;

    @Column(name = "ISMANAGEDBY")
    private Long ISMANAGEDBY;

    @Column(name = "HASACCOUNTNUMBER")
    private Integer HASACCOUNTNUMBER;

    @Column(name = "HASSTARTDATE")
    private LocalDateTime HASSTARTDATE;

    public long getFINANCIALSERVICEACCOUNTID() {
        return FINANCIALSERVICEACCOUNTID;
    }

    public void setFINANCIALSERVICEACCOUNTID(long FINANCIALSERVICEACCOUNTID) {
        this.FINANCIALSERVICEACCOUNTID = FINANCIALSERVICEACCOUNTID;
    }

    public Long getISOWNEDBY() {
        return ISOWNEDBY;
    }

    public void setISOWNEDBY(Long ISOWNEDBY) {
        this.ISOWNEDBY = ISOWNEDBY;
    }

    public Long getISMANAGEDBY() {
        return ISMANAGEDBY;
    }

    public void setISMANAGEDBY(Long ISMANAGEDBY) {
        this.ISMANAGEDBY = ISMANAGEDBY;
    }

    public Integer getHASACCOUNTNUMBER() {
        return HASACCOUNTNUMBER;
    }

    public void setHASACCOUNTNUMBER(Integer HASACCOUNTNUMBER) {
        this.HASACCOUNTNUMBER = HASACCOUNTNUMBER;
    }

    public LocalDateTime getHASSTARTDATE() {
        return HASSTARTDATE;
    }

    public void setHASSTARTDATE(LocalDateTime HASSTARTDATE) {
        this.HASSTARTDATE = HASSTARTDATE;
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
    private long LISTEDSECURITYID;

    @Column(name = "HASLASTTRADEDVALUE")
    private Long HASLASTTRADEDVALUE;

    @Column(name = "HASLISTINGDATE")
    private LocalDateTime HASLISTINGDATE;

    @Column(name = "HASTICKERSYMBOL")
    private String HASTICKERSYMBOL;

    @Column(name = "HASLEGALNAME")
    private String HASLEGALNAME;

    public long getLISTEDSECURITYID() {
        return LISTEDSECURITYID;
    }

    public void setLISTEDSECURITYID(long LISTEDSECURITYID) {
        this.LISTEDSECURITYID = LISTEDSECURITYID;
    }

    public Long getHASLASTTRADEDVALUE() {
        return HASLASTTRADEDVALUE;
    }

    public void setHASLASTTRADEDVALUE(Long HASLASTTRADEDVALUE) {
        this.HASLASTTRADEDVALUE = HASLASTTRADEDVALUE;
    }

    public LocalDateTime getHASLISTINGDATE() {
        return HASLISTINGDATE;
    }

    public void setHASLISTINGDATE(LocalDateTime HASLISTINGDATE) {
        this.HASLISTINGDATE = HASLISTINGDATE;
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
    private long PERSONID;

    @Column(name = "HASPLACEOFBIRTH")
    private Long HASPLACEOFBIRTH;

    @Column(name = "HASCITIZENSHIP")
    private Long HASCITIZENSHIP;

    @Column(name = "HASGENDER")
    private String HASGENDER;

    @Column(name = "HASDATEOFBIRTH")
    private LocalDateTime HASDATEOFBIRTH;

    @Column(name = "HASPERSONNAME")
    private String HASPERSONNAME;

    @Column(name = "HASLASTNAME")
    private String HASLASTNAME;

    @Column(name = "HASFIRSTNAME")
    private String HASFIRSTNAME;

    @Column(name = "HASMIDDLENAMEORINITIAL")
    private String HASMIDDLENAMEORINITIAL;

    public long getPERSONID() {
        return PERSONID;
    }

    public void setPERSONID(long PERSONID) {
        this.PERSONID = PERSONID;
    }

    public Long getHASPLACEOFBIRTH() {
        return HASPLACEOFBIRTH;
    }

    public void setHASPLACEOFBIRTH(Long HASPLACEOFBIRTH) {
        this.HASPLACEOFBIRTH = HASPLACEOFBIRTH;
    }

    public Long getHASCITIZENSHIP() {
        return HASCITIZENSHIP;
    }

    public void setHASCITIZENSHIP(Long HASCITIZENSHIP) {
        this.HASCITIZENSHIP = HASCITIZENSHIP;
    }

    public String getHASGENDER() {
        return HASGENDER;
    }

    public void setHASGENDER(String HASGENDER) {
        this.HASGENDER = HASGENDER;
    }

    public LocalDateTime getHASDATEOFBIRTH() {
        return HASDATEOFBIRTH;
    }

    public void setHASDATEOFBIRTH(LocalDateTime HASDATEOFBIRTH) {
        this.HASDATEOFBIRTH = HASDATEOFBIRTH;
    }

    public String getHASPERSONNAME() {
        return HASPERSONNAME;
    }

    public void setHASPERSONNAME(String HASPERSONNAME) {
        this.HASPERSONNAME = HASPERSONNAME;
    }

    public String getHASLASTNAME() {
        return HASLASTNAME;
    }

    public void setHASLASTNAME(String HASLASTNAME) {
        this.HASLASTNAME = HASLASTNAME;
    }

    public String getHASFIRSTNAME() {
        return HASFIRSTNAME;
    }

    public void setHASFIRSTNAME(String HASFIRSTNAME) {
        this.HASFIRSTNAME = HASFIRSTNAME;
    }

    public String getHASMIDDLENAMEORINITIAL() {
        return HASMIDDLENAMEORINITIAL;
    }

    public void setHASMIDDLENAMEORINITIAL(String HASMIDDLENAMEORINITIAL) {
        this.HASMIDDLENAMEORINITIAL = HASMIDDLENAMEORINITIAL;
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
    private long SECURITIESTRANSACTIONID;

    @Column(name = "ISFACILITATEDBY")
    private Long ISFACILITATEDBY;

    @Column(name = "HASPRICE")
    private Long HASPRICE;

    @Column(name = "REFERSTO")
    private Long REFERSTO;

    @Column(name = "HASTYPE")
    private String HASTYPE;

    @Column(name = "HASSETTLEMENTDATE")
    private LocalDateTime HASSETTLEMENTDATE;

    @Column(name = "HASCOUNT")
    private Double HASCOUNT;

    public long getSECURITIESTRANSACTIONID() {
        return SECURITIESTRANSACTIONID;
    }

    public void setSECURITIESTRANSACTIONID(long SECURITIESTRANSACTIONID) {
        this.SECURITIESTRANSACTIONID = SECURITIESTRANSACTIONID;
    }

    public Long getISFACILITATEDBY() {
        return ISFACILITATEDBY;
    }

    public void setISFACILITATEDBY(Long ISFACILITATEDBY) {
        this.ISFACILITATEDBY = ISFACILITATEDBY;
    }

    public Long getHASPRICE() {
        return HASPRICE;
    }

    public void setHASPRICE(Long HASPRICE) {
        this.HASPRICE = HASPRICE;
    }

    public Long getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(Long REFERSTO) {
        this.REFERSTO = REFERSTO;
    }

    public String getHASTYPE() {
        return HASTYPE;
    }

    public void setHASTYPE(String HASTYPE) {
        this.HASTYPE = HASTYPE;
    }

    public LocalDateTime getHASSETTLEMENTDATE() {
        return HASSETTLEMENTDATE;
    }

    public void setHASSETTLEMENTDATE(LocalDateTime HASSETTLEMENTDATE) {
        this.HASSETTLEMENTDATE = HASSETTLEMENTDATE;
    }

    public Double getHASCOUNT() {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double HASCOUNT) {
        this.HASCOUNT = HASCOUNT;
    }
}
```

FILE: Fiben186.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben186 {

    public static Query fiben186(EntityManager em) {
        String jpql = """
            select oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
                   oFinancialServiceAccount.HASACCOUNTNUMBER as oFinancialServiceAccount_hasAccountNumber,
                   oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
                   oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
                   oPerson.HASPERSONNAME as oPerson_hasPersonName
            from SECURITIESTRANSACTION oSecuritiesTransaction
            join FINANCIALSERVICEACCOUNT oFinancialServiceAccount on oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            join PERSON oPerson on oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
            join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
            where oSecuritiesTransaction.HASTYPE = '1'
              and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
              and not exists (
                select oInnerSecuritiesTransaction.SECURITIESTRANSACTIONID
                from SECURITIESTRANSACTION oInnerSecuritiesTransaction
                join FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount on oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
                join PERSON oInnerPerson on oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
                join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
                where oInnerSecuritiesTransaction.HASTYPE = '2'
                  and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
                  and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
              )
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: fiben186.jpql | JpqlQuery
```text
select oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
       oFinancialServiceAccount.HASACCOUNTNUMBER as oFinancialServiceAccount_hasAccountNumber,
       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
       oPerson.HASPERSONNAME as oPerson_hasPersonName
from SECURITIESTRANSACTION oSecuritiesTransaction
join FINANCIALSERVICEACCOUNT oFinancialServiceAccount on oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
join PERSON oPerson on oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
where oSecuritiesTransaction.HASTYPE = '1'
  and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  and not exists (
    select oInnerSecuritiesTransaction.SECURITIESTRANSACTIONID
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction
    join FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount on oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    join PERSON oInnerPerson on oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
    join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
    where oInnerSecuritiesTransaction.HASTYPE = '2'
      and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
      and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
  )
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, taken from the namespace of the input; the entity and query classes all use it.",
    "Entity class names, property names and query names are kept as in the input, so Java property names and getters/setters keep the uppercase column-style names (for example getHASTYPE()).",
    "Each table is mapped to an entity with @Table(name, schema = \"{{schema}}\") and explicit @Column names taken from the DDL; no naming strategy is relied on.",
    "Primary keys are primitive long fields; the nullable BIGINT foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISFACILITATEDBY, REFERSTO, ...) are mapped as plain Long fields, not as @ManyToOne associations, so the queries join explicitly on those columns.",
    "BIGINT nullable columns map to Long, INT to Integer, FLOAT to Double, DATETIME2(6) to LocalDateTime, NVARCHAR to String; no nationalized-character annotation is used, since reads return the same values and the schema is not changed.",
    "The input's NOT IN subquery selects the outer query's FINANCIALSERVICEACCOUNT.HASACCOUNTNUMBER, because the subquery does not define that alias and so it is a correlated reference. For each outer row this value either equals itself (when a matching inner row exists) or the set is empty (when none exists). Under SQL three-valued logic, a row is kept exactly when no matching inner row exists, in the NULL case too. The translation therefore uses NOT EXISTS with the same inner joins and correlated predicates, which returns the same rows and avoids relying on correlated references inside a subquery select list.",
    "The query is written as JPQL with explicit entity joins (join Entity alias on condition), which Hibernate ORM 6 and later support; no native SQL is used, so no SqlQuery file is produced.",
    "The select aliases are kept with 'as', and the method returns an untyped jakarta.persistence.Query, so each row is an Object[] in the order the fields are listed.",
    "The JPQL text is embedded in the Java method as a text block and is also written alone as fiben186.jpql; the two are identical.",
    "The Java class file is Fiben186.java (class Fiben186) and the JPQL file is fiben186.jpql, named after the method as the role requires.",
    "Literal comparisons ('1', '2', the company name) are kept as literals; the column collations (Latin1_General_100_BIN2) apply to the comparisons as in the source.",
    "The id fields are declared without generation strategies, since the caller does not insert rows and the ids are assigned by the data."
  ]
}
```