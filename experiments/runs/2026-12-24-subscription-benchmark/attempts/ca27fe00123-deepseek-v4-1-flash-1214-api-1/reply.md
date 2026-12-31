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

    public FINANCIALSERVICEACCOUNT() {
    }

    public long getFINANCIALSERVICEACCOUNTID() {
        return FINANCIALSERVICEACCOUNTID;
    }

    public void setFINANCIALSERVICEACCOUNTID(long value) {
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
    private long LISTEDSECURITYID;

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

    public long getLISTEDSECURITYID() {
        return LISTEDSECURITYID;
    }

    public void setLISTEDSECURITYID(long value) {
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

    public PERSON() {
    }

    public long getPERSONID() {
        return PERSONID;
    }

    public void setPERSONID(long value) {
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

    public SECURITIESTRANSACTION() {
    }

    public long getSECURITIESTRANSACTIONID() {
        return SECURITIESTRANSACTIONID;
    }

    public void setSECURITIESTRANSACTIONID(long value) {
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

FILE: Fiben116.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben116 {

    public static Query fiben116(EntityManager em) {
        return em.createNativeQuery("""
                SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName,
                       oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol,
                       oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName,
                       oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType,
                       oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate,
                       oSecuritiesTransaction.HASCOUNT AS oSecuritiesTransaction_hasCount
                FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
                INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity
                    ON oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
                INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1
                    ON oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                INNER JOIN {{schema}}.PERSON oPerson
                    ON FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
                WHERE oSecuritiesTransaction.HASTYPE = '1'
                  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
                  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
                  AND oListedSecurity.HASLEGALNAME IN (
                      SELECT oInnerListedSecurity.HASLEGALNAME
                      FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
                      INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity
                          ON oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
                      INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1
                          ON oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
                      INNER JOIN {{schema}}.PERSON oInnerPerson
                          ON innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
                      WHERE oInnerSecuritiesTransaction.HASTYPE = '1'
                        AND oInnerPerson.HASPERSONNAME = 'Koji Lucas'
                        AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
                        AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
                  )
                """);
    }
}
```

FILE: fiben116.jpql | JpqlQuery
```jpql
SELECT oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME, oSecuritiesTransaction.HASTYPE, oSecuritiesTransaction.HASSETTLEMENTDATE, oSecuritiesTransaction.HASCOUNT
FROM SECURITIESTRANSACTION oSecuritiesTransaction, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson
WHERE oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
  AND oSecuritiesTransaction.ISFACILITATEDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
  AND FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID
  AND oSecuritiesTransaction.HASTYPE = '1'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= {ts '2016-01-01 00:00:00.000'}
  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= {ts '2016-12-31 23:59:00.000'}
  AND oListedSecurity.HASLEGALNAME IN (
    SELECT oInnerListedSecurity.HASLEGALNAME
    FROM SECURITIESTRANSACTION oInnerSecuritiesTransaction, LISTEDSECURITY oInnerListedSecurity, FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1, PERSON oInnerPerson
    WHERE oInnerSecuritiesTransaction.REFERSTO = oInnerListedSecurity.LISTEDSECURITYID
      AND oInnerSecuritiesTransaction.ISFACILITATEDBY = innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
      AND innerFinancialServiceAccount1.ISOWNEDBY = oInnerPerson.PERSONID
      AND oInnerSecuritiesTransaction.HASTYPE = '1'
      AND oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= {ts '2016-01-01 00:00:00.000'}
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= {ts '2016-12-31 23:59:00.000'}
  )
```

FILE: Fiben116.sql | SqlQuery
```sql
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName,oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate, oSecuritiesTransaction.HASCOUNT AS oSecuritiesTransaction_hasCount
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oSecuritiesTransaction.ISFACILITATEDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oSecuritiesTransaction.hasSettlementDate >= '2016-01-01 00:00:00.000'
  AND oSecuritiesTransaction.hasSettlementDate <= '2016-12-31 23:59:00.000'
  AND oListedSecurity.HASLEGALNAME IN (
    SELECT oInnerListedSecurity.HASLEGALNAME AS oInnerListedSecurity_hasLegalName
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY=innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISOWNEDBY=oInnerPerson.PERSONID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '1'
      AND oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      AND oInnerSecuritiesTransaction.hasSettlementDate >= '2016-01-01 00:00:00.000'
      AND oInnerSecuritiesTransaction.hasSettlementDate <= '2016-12-31 23:59:00.000'
)
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben was used as the Java package; the occurrences of Shop in the template were treated as a placeholder for the input namespace.",
    "The query class is Fiben116 and its method is fiben116, matching the query name and the caller's method name respectively.",
    "The query method uses native SQL so that the original T-SQL joins, date literals, string comparison, and IN-subquery semantics are preserved exactly; an equivalent JPQL file is also supplied.",
    "Nullable SQL columns were mapped to Java wrapper types, non-nullable BIGINT primary keys to primitive long, and DATETIME2 columns to java.time.LocalDateTime.",
    "Foreign-key columns were mapped as ordinary scalar columns rather than JPA relationships, preserving all input property names and table columns."
  ]
}
```