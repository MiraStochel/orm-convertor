FILE: FINANCIALMARKET.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "FINANCIALMARKET")
@Table(name = "FINANCIALMARKET", schema = "{{schema}}")
public class FINANCIALMARKET {

    @Id
    @Column(name = "FINANCIALMARKETID", nullable = false)
    private long FINANCIALMARKETID;

    @Column(name = "HASNAME", length = 1024)
    private String HASNAME;

    public FINANCIALMARKET() {
    }

    public long getFINANCIALMARKETID() {
        return FINANCIALMARKETID;
    }

    public void setFINANCIALMARKETID(long FINANCIALMARKETID) {
        this.FINANCIALMARKETID = FINANCIALMARKETID;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String HASNAME) {
        this.HASNAME = HASNAME;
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

@Entity(name = "LISTEDSECURITY")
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

FILE: MONETARYAMOUNT.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "MONETARYAMOUNT")
@Table(name = "MONETARYAMOUNT", schema = "{{schema}}")
public class MONETARYAMOUNT {

    @Id
    @Column(name = "MONETARYAMOUNTID", nullable = false)
    private long MONETARYAMOUNTID;

    @Column(name = "HASCURRENCY")
    private Long HASCURRENCY;

    @Column(name = "HASAMOUNT")
    private Double HASAMOUNT;

    public MONETARYAMOUNT() {
    }

    public long getMONETARYAMOUNTID() {
        return MONETARYAMOUNTID;
    }

    public void setMONETARYAMOUNTID(long MONETARYAMOUNTID) {
        this.MONETARYAMOUNTID = MONETARYAMOUNTID;
    }

    public Long getHASCURRENCY() {
        return HASCURRENCY;
    }

    public void setHASCURRENCY(Long HASCURRENCY) {
        this.HASCURRENCY = HASCURRENCY;
    }

    public Double getHASAMOUNT() {
        return HASAMOUNT;
    }

    public void setHASAMOUNT(Double HASAMOUNT) {
        this.HASAMOUNT = HASAMOUNT;
    }
}
```

FILE: SECURITY.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "SECURITY")
@Table(name = "SECURITY", schema = "{{schema}}")
public class SECURITY {

    @Id
    @Column(name = "SECURITYID", nullable = false)
    private long SECURITYID;

    @Column(name = "ISTRADEDON")
    private Long ISTRADEDON;

    @Column(name = "ISPROVIDEDBY")
    private Long ISPROVIDEDBY;

    public SECURITY() {
    }

    public long getSECURITYID() {
        return SECURITYID;
    }

    public void setSECURITYID(long SECURITYID) {
        this.SECURITYID = SECURITYID;
    }

    public Long getISTRADEDON() {
        return ISTRADEDON;
    }

    public void setISTRADEDON(Long ISTRADEDON) {
        this.ISTRADEDON = ISTRADEDON;
    }

    public Long getISPROVIDEDBY() {
        return ISPROVIDEDBY;
    }

    public void setISPROVIDEDBY(Long ISPROVIDEDBY) {
        this.ISPROVIDEDBY = ISPROVIDEDBY;
    }
}
```

FILE: Fiben113.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben113 {

    public static Query fiben113(EntityManager em) {
        String jpql =
            "SELECT oMonetaryAmount.HASAMOUNT, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME "
            + "FROM LISTEDSECURITY oListedSecurity, MONETARYAMOUNT oMonetaryAmount "
            + "WHERE oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID "
            + "AND oMonetaryAmount.HASAMOUNT > ("
            + "SELECT oInnerMonetaryAmount.HASAMOUNT "
            + "FROM LISTEDSECURITY oInnerListedSecurity, MONETARYAMOUNT oInnerMonetaryAmount, "
            + "SECURITY oInnerSecurity, FINANCIALMARKET oInnerFinancialMarket "
            + "WHERE oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID "
            + "AND oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID "
            + "AND oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID "
            + "AND oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'"
            + ")";
        return em.createQuery(jpql);
    }
}
```

FILE: Fiben113.jpql | JpqlQuery
```
SELECT oMonetaryAmount.HASAMOUNT, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME FROM LISTEDSECURITY oListedSecurity, MONETARYAMOUNT oMonetaryAmount WHERE oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID AND oMonetaryAmount.HASAMOUNT > (SELECT oInnerMonetaryAmount.HASAMOUNT FROM LISTEDSECURITY oInnerListedSecurity, MONETARYAMOUNT oInnerMonetaryAmount, SECURITY oInnerSecurity, FINANCIALMARKET oInnerFinancialMarket WHERE oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID AND oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID AND oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID AND oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE')
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached the user's e-mail address as account context; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name stated in this report."
  ],
  "assumptions": [
    "The package of all Java files is `Fiben`, the namespace of the input, following the rule 'the namespace of the input where it has one'.",
    "The query file is named Fiben113.java / Fiben113.jpql after the source file Fiben113.sql; its public class is `Fiben113` and its static method is `fiben113(EntityManager em)`, returning `jakarta.persistence.Query` because the query is a projection.",
    "The entities carry no relationship mappings: the foreign-key columns are mapped as plain basic attributes (Long), as the Dapper classes have them, so the joins are written on the key values.",
    "The INNER JOIN ... ON clauses of the outer query and of the subquery are written as comma-separated FROM entries with the join conditions in the WHERE clause. This is equivalent for inner joins and avoids relying on EclipseLink's handling of JOIN ... ON between unrelated entities inside a subquery.",
    "The subquery keeps its joins to SECURITY and FINANCIALMARKET even though it selects nothing from them, because they filter the rows as in the source.",
    "The scalar subquery is expected to return at most one row, as the source T-SQL requires; if it returns more, both the source and the translation fail with the same SQL Server error.",
    "The column aliases of the source (oMonetaryAmount_hasAmount, ...) are left out of the JPQL because the caller reads each row positionally as an Object[]; the select order is HASAMOUNT, HASTICKERSYMBOL, HASLEGALNAME.",
    "The literal 'ADBE' is kept as a JPQL string literal. EclipseLink may send it as a bound NVARCHAR parameter; the comparison still uses the column's collation Latin1_General_100_BIN2, as in the source.",
    "DATETIME2(6) is mapped to java.time.LocalDateTime, FLOAT to java.lang.Double, nullable BIGINT to java.lang.Long and the BIGINT primary keys to primitive long.",
    "Field access is used (annotations on fields) with the fields named exactly as the source properties (upper case), so the JPQL paths use the source property names; getters and setters are named get/set plus the upper-case name.",
    "`{{schema}}` is written literally as the schema in every @Table annotation and is replaced by the caller before compilation.",
    "No tool was used and no search was performed; the answer rests only on the message and on prior knowledge."
  ]
}
```