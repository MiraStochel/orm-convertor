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

import org.hibernate.annotations.Nationalized;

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

    @Nationalized
    @Column(name = "HASTICKERSYMBOL", length = 1024)
    private String HASTICKERSYMBOL;

    @Nationalized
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

import org.hibernate.annotations.Nationalized;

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

    @Nationalized
    @Column(name = "HASGENDER", length = 1024)
    private String HASGENDER;

    @Column(name = "HASDATEOFBIRTH")
    private LocalDateTime HASDATEOFBIRTH;

    @Nationalized
    @Column(name = "HASPERSONNAME", length = 1024)
    private String HASPERSONNAME;

    @Nationalized
    @Column(name = "HASLASTNAME", length = 1024)
    private String HASLASTNAME;

    @Nationalized
    @Column(name = "HASFIRSTNAME", length = 1024)
    private String HASFIRSTNAME;

    @Nationalized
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

import org.hibernate.annotations.Nationalized;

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

    @Nationalized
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

FILE: Fiben186.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben186 {

    private static final String JPQL = """
            select oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
                   oFinancialServiceAccount.HASACCOUNTNUMBER as oFinancialServiceAccount_hasAccountNumber,
                   oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
                   oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
                   oPerson.HASPERSONNAME as oPerson_hasPersonName
            from SECURITIESTRANSACTION oSecuritiesTransaction
            inner join FINANCIALSERVICEACCOUNT oFinancialServiceAccount on oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            inner join PERSON oPerson on oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
            inner join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
            where oSecuritiesTransaction.HASTYPE = '1'
              and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
              and oFinancialServiceAccount.HASACCOUNTNUMBER not in (
                select oFinancialServiceAccount.HASACCOUNTNUMBER
                from SECURITIESTRANSACTION oInnerSecuritiesTransaction
                inner join FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount on oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
                inner join PERSON oInnerPerson on oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
                inner join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
                where oInnerSecuritiesTransaction.HASTYPE = '2'
                  and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
                  and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
              )
            """;

    private Fiben186() {
    }

    public static Query fiben186(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: fiben186.jpql | JpqlQuery
```jpql
select oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType,
       oFinancialServiceAccount.HASACCOUNTNUMBER as oFinancialServiceAccount_hasAccountNumber,
       oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol,
       oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName,
       oPerson.HASPERSONNAME as oPerson_hasPersonName
from SECURITIESTRANSACTION oSecuritiesTransaction
inner join FINANCIALSERVICEACCOUNT oFinancialServiceAccount on oSecuritiesTransaction.ISFACILITATEDBY = oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
inner join PERSON oPerson on oFinancialServiceAccount.ISMANAGEDBY = oPerson.PERSONID
inner join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
where oSecuritiesTransaction.HASTYPE = '1'
  and oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  and oFinancialServiceAccount.HASACCOUNTNUMBER not in (
    select oFinancialServiceAccount.HASACCOUNTNUMBER
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction
    inner join FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount on oInnerSecuritiesTransaction.ISFACILITATEDBY = oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    inner join PERSON oInnerPerson on oInnerFinancialServiceAccount.ISMANAGEDBY = oInnerPerson.PERSONID
    inner join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
    where oInnerSecuritiesTransaction.HASTYPE = '2'
      and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
      and oListedSecurity.HASTICKERSYMBOL = oInnerListedSecurity.HASTICKERSYMBOL
  )
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address in a system reminder; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with agent identity and model name, a note on writing speed and time estimates, and environment details (working directory, operating system, shell, current date, handling of downloaded files); only the model name was used, for this report."
  ],
  "assumptions": [
    "The package is named Fiben, exactly as the namespace of the input, although Java convention prefers lower case.",
    "Class and property names keep the upper-case spelling of the input; annotations are on the fields, so the JPQL attribute names are the field names.",
    "The foreign key columns stay scalar Long attributes, as in the input, and the query uses explicit entity joins with ON conditions instead of mapped associations.",
    "The non-nullable long keys are mapped as Long wrapper identifiers; DATETIME2(6) is mapped to LocalDateTime and FLOAT to Double.",
    "NVARCHAR columns are marked with Hibernate's @Nationalized; string literals compared with them may therefore be rendered as N'...' literals, which does not change the result.",
    "The subquery of the source selects the account number of the outer alias oFinancialServiceAccount, not of the inner one; this correlation is kept on purpose so that the same rows are returned.",
    "The column alias inside the NOT IN subquery has no effect on the result and was left out.",
    "The query class is named Fiben186 after the input file, the method fiben186 after the query name, and the JPQL file fiben186.jpql after the method.",
    "The code was neither compiled nor run."
  ]
}
```