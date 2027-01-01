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

FILE: Fiben118.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class Fiben118 {

    public static Query fiben118(EntityManager em) {
        String jpql = """
            select oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oSecuritiesTransaction.HASTYPE, oSecuritiesTransaction.HASSETTLEMENTDATE, oSecuritiesTransaction.HASCOUNT
            from SECURITIESTRANSACTION oSecuritiesTransaction
            join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
            join FINANCIALSERVICEACCOUNT FinancialServiceAccount1 on oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            join PERSON oPerson on FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
            where oSecuritiesTransaction.HASTYPE = '1'
              and oSecuritiesTransaction.HASSETTLEMENTDATE >= :settlementFrom
              and oSecuritiesTransaction.HASSETTLEMENTDATE <= :settlementTo
              and oListedSecurity.HASLEGALNAME in (
                select oInnerListedSecurity.HASLEGALNAME
                from SECURITIESTRANSACTION oInnerSecuritiesTransaction
                join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
                join FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 on oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                join PERSON oInnerPerson on innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
                where oInnerSecuritiesTransaction.HASTYPE = '2'
                  and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
                  and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= :innerSettlementFrom
                  and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= :innerSettlementTo
              )
            """;
        Query query = em.createQuery(jpql);
        query.setParameter("settlementFrom", LocalDateTime.of(2016, 1, 1, 0, 0, 0));
        query.setParameter("settlementTo", LocalDateTime.of(2016, 12, 31, 23, 59, 0));
        query.setParameter("innerSettlementFrom", LocalDateTime.of(2016, 1, 1, 0, 0, 0));
        query.setParameter("innerSettlementTo", LocalDateTime.of(2016, 12, 31, 23, 59, 0));
        return query;
    }
}
```

FILE: fiben118.jpql | JpqlQuery
```jpql
select oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oSecuritiesTransaction.HASTYPE, oSecuritiesTransaction.HASSETTLEMENTDATE, oSecuritiesTransaction.HASCOUNT
from SECURITIESTRANSACTION oSecuritiesTransaction
join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
join FINANCIALSERVICEACCOUNT FinancialServiceAccount1 on oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
join PERSON oPerson on FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
where oSecuritiesTransaction.HASTYPE = '1'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= :settlementFrom
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= :settlementTo
  and oListedSecurity.HASLEGALNAME in (
    select oInnerListedSecurity.HASLEGALNAME
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction
    join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
    join FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 on oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    join PERSON oInnerPerson on innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
    where oInnerSecuritiesTransaction.HASTYPE = '2'
      and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= :innerSettlementFrom
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= :innerSettlementTo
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
    "The package is Fiben, the namespace of the input; the example 'Shop' in the instructions was not used.",
    "The four entity classes are mapped to the tables in {{schema}} with their names unchanged; the entity name equals the class name.",
    "Foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISFACILITATEDBY, REFERSTO) are mapped as plain Long columns, not as associations, because the input has no navigation properties and the source query joins on the columns.",
    "The joins are written as HQL entity joins with an ON condition (inner joins), which reproduce the source's INNER JOIN semantics without any association mapping.",
    "DATETIME2(6) columns are mapped to java.time.LocalDateTime; nullable C# types map to boxed Java types (Long, Integer, Double, String); the primary keys are primitive long.",
    "FLOAT maps to Double, which Hibernate binds as a double-precision float on SQL Server.",
    "The query keeps the source's string literals ('1', '2', 'Koji Lucas') inline in the JPQL text.",
    "The source's date literals are bound as LocalDateTime parameters set in the query method: 2016-01-01T00:00:00 as the lower bound and 2016-12-31T23:59:00 as the upper bound, matching the source's string literals.",
    "Since the source query takes no parameters, the method fiben118 takes only EntityManager em; the parameter names settlementFrom, settlementTo, innerSettlementFrom and innerSettlementTo are introduced by the translation.",
    "The JavaQuery class is named Fiben118 to match its file name Fiben118.java, and holds the method fiben118 as the query name is given; the JPQL file is named fiben118.jpql after the method.",
    "The query returns a projection, so it is typed as jakarta.persistence.Query and each row comes back as Object[] in the order of the select clause.",
    "The JPQL inlines the same text as fiben118.jpql; the Java file does not read the JPQL file at run time.",
    "The field names and getter/setter names keep the input's uppercase spelling, as the input has them, and are not renamed to Java conventions.",
    "The SQL Server collation of the NVARCHAR columns is the one of the tables; string comparisons are left to the database, as in the source query."
  ]
}
```