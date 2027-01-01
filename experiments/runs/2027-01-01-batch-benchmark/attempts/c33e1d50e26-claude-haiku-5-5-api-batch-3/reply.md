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

    @Column(name = "HASTICKERSYMBOL", length = 1024)
    private String HASTICKERSYMBOL;

    @Column(name = "HASLEGALNAME", length = 1024)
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

    @Column(name = "HASTYPE", length = 1024)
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

FILE: fiben118.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class fiben118 {

    public static Query fiben118(EntityManager em) {
        String jpql = """
            select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate, oSecuritiesTransaction.HASCOUNT as oSecuritiesTransaction_hasCount
            from SECURITIESTRANSACTION oSecuritiesTransaction
            inner join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
            inner join FINANCIALSERVICEACCOUNT FinancialServiceAccount1 on oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
            inner join PERSON oPerson on FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
            where oSecuritiesTransaction.HASTYPE = '1'
              and oSecuritiesTransaction.HASSETTLEMENTDATE >= :settlementFrom
              and oSecuritiesTransaction.HASSETTLEMENTDATE <= :settlementTo
              and oListedSecurity.HASLEGALNAME in (
                select oInnerListedSecurity.HASLEGALNAME
                from SECURITIESTRANSACTION oInnerSecuritiesTransaction
                inner join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
                inner join FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 on oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                inner join PERSON oInnerPerson on innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
                where oInnerSecuritiesTransaction.HASTYPE = '2'
                  and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
                  and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= :settlementFrom
                  and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= :settlementTo
              )
            """;
        Query query = em.createQuery(jpql);
        query.setParameter("settlementFrom", LocalDateTime.of(2016, 1, 1, 0, 0, 0));
        query.setParameter("settlementTo", LocalDateTime.of(2016, 12, 31, 23, 59, 0));
        return query;
    }
}
```

FILE: fiben118.jpql | JpqlQuery
```text
select oPerson.HASPERSONNAME as oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE as oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE as oSecuritiesTransaction_hasSettlementDate, oSecuritiesTransaction.HASCOUNT as oSecuritiesTransaction_hasCount
from SECURITIESTRANSACTION oSecuritiesTransaction
inner join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
inner join FINANCIALSERVICEACCOUNT FinancialServiceAccount1 on oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
inner join PERSON oPerson on FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
where oSecuritiesTransaction.HASTYPE = '1'
  and oSecuritiesTransaction.HASSETTLEMENTDATE >= :settlementFrom
  and oSecuritiesTransaction.HASSETTLEMENTDATE <= :settlementTo
  and oListedSecurity.HASLEGALNAME in (
    select oInnerListedSecurity.HASLEGALNAME
    from SECURITIESTRANSACTION oInnerSecuritiesTransaction
    inner join LISTEDSECURITY oInnerListedSecurity on oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
    inner join FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 on oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    inner join PERSON oInnerPerson on innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
    where oInnerSecuritiesTransaction.HASTYPE = '2'
      and oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= :settlementFrom
      and oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= :settlementTo
  )
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input classes.",
    "The input contains no Dapper code; the query is taken from Fiben118.sql and the entity classes from the four .cs files. The query is named fiben118, so its method, class and files carry that name.",
    "The input's C# property names are kept as Java field names and as the names of the getters and setters (getX/setX with the input name), so JPQL attribute paths use the uppercase names such as HASSETTLEMENTDATE.",
    "C# long (non-null) maps to primitive long for the key; C# long?, int?, double?, string? map to Long, Integer, Double and String; C# DateTime? maps to LocalDateTime (DATETIME2(6)).",
    "Foreign-key columns (ISOWNEDBY, ISMANAGEDBY, ISFACILITATEDBY, REFERSTO) are mapped as plain basic columns, not as associations, so the query joins with explicit entity joins and ON conditions. This keeps the same inner-join semantics and avoids lazy loading.",
    "Every table is mapped with the schema placeholder {{schema}} in its @Table annotation; the JPQL has no schema because it uses entity names.",
    "The query has no parameters in the source; its two date bounds are written as named parameters :settlementFrom and :settlementTo and set inside fiben118 to 2016-01-01T00:00:00 and 2016-12-31T23:59:00, which equal the source literals. The method signature takes only EntityManager, as the caller requires.",
    "The string literals '1', '2' and 'Koji Lucas' stay inline in the JPQL. Column collation (Latin1_General_100_BIN2 on the text columns) is unchanged, so comparisons keep the source's binary, case- and accent-sensitive semantics.",
    "The projection keeps the select aliases of the source (written with 'as'), and the rows come back as Object[] in the source order. The subquery's select item carries no alias, since the alias is not used.",
    "The source's lowercase references (hasSettlementDate) are written with the entity attribute's exact name, HASSETTLEMENTDATE; SQL Server's case-insensitive naming would give the same columns in the native query.",
    "The query is written in JPQL, not as native SQL, so no SqlQuery file is supplied.",
    "Hibernate's default naming strategies are used with explicit table and column names, so the SQL names equal the input names. The class-level entity name equals the class name.",
    "The DATETIME2 bounds carry zero milliseconds, matching the literals in the source, so the inclusive range comparisons give the same rows.",
    "The answer provides no persistence unit, configuration or connection string, as required."
  ]
}
```