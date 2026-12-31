FILE: FINANCIALMARKET.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "FINANCIALMARKET", schema = "{{schema}}")
public class FINANCIALMARKET {

    @Id
    @Column(name = "FINANCIALMARKETID", nullable = false)
    private long FINANCIALMARKETID;

    @Column(name = "HASNAME", length = 1024)
    private String HASNAME;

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
package Shop;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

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

FILE: MONETARYAMOUNT.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "MONETARYAMOUNT", schema = "{{schema}}")
public class MONETARYAMOUNT {

    @Id
    @Column(name = "MONETARYAMOUNTID", nullable = false)
    private long MONETARYAMOUNTID;

    @Column(name = "HASCURRENCY")
    private Long HASCURRENCY;

    @Column(name = "HASAMOUNT")
    private Double HASAMOUNT;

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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "SECURITY", schema = "{{schema}}")
public class SECURITY {

    @Id
    @Column(name = "SECURITYID", nullable = false)
    private long SECURITYID;

    @Column(name = "ISTRADEDON")
    private Long ISTRADEDON;

    @Column(name = "ISPROVIDEDBY")
    private Long ISPROVIDEDBY;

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

FILE: fiben113.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class fiben113 {

    public static Query fiben113(EntityManager em) {
        String jpql =
            "SELECT oMonetaryAmount.HASAMOUNT, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME"
            + " FROM LISTEDSECURITY oListedSecurity, MONETARYAMOUNT oMonetaryAmount"
            + " WHERE oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID"
            + " AND oMonetaryAmount.HASAMOUNT > ("
            + "   SELECT oInnerMonetaryAmount.HASAMOUNT"
            + "   FROM LISTEDSECURITY oInnerListedSecurity, MONETARYAMOUNT oInnerMonetaryAmount, SECURITY oInnerSecurity, FINANCIALMARKET oInnerFinancialMarket"
            + "   WHERE oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID"
            + "   AND oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID"
            + "   AND oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID"
            + "   AND oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'"
            + " )";
        return em.createQuery(jpql);
    }
}
```

FILE: fiben113.jpql | JpqlQuery

```
SELECT oMonetaryAmount.HASAMOUNT, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
FROM LISTEDSECURITY oListedSecurity, MONETARYAMOUNT oMonetaryAmount
WHERE oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
AND oMonetaryAmount.HASAMOUNT > (
    SELECT oInnerMonetaryAmount.HASAMOUNT
    FROM LISTEDSECURITY oInnerListedSecurity, MONETARYAMOUNT oInnerMonetaryAmount, SECURITY oInnerSecurity, FINANCIALMARKET oInnerFinancialMarket
    WHERE oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID
    AND oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID
    AND oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID
    AND oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'
)
```

REPORT:

```json
{
  "model": "claude-opus-4-1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace Fiben was mapped to the required package Shop.",
    "The input has no relationship mappings, so the JOINs of the source query are expressed as JPQL theta joins (comma-separated entity ranges with the join predicates in the WHERE clause); this yields the same rows as the INNER JOINs.",
    "DATETIME2(6) is mapped to java.time.LocalDateTime; FLOAT to Double; BIGINT to Long (nullable) or long (key).",
    "The column aliases of the SELECT clause (oMonetaryAmount_hasAmount, ...) are dropped: the projection is read positionally from the Object[], and a JPQL multi-selection has no place for such aliases.",
    "The scalar subquery alias in the source SELECT clause carries no meaning and is dropped; the subquery is kept as a JPQL scalar subquery, so a comparison with NULL (no matching 'ADBE' row) is unknown/false exactly as in T-SQL.",
    "The literal 'ADBE' is kept inline because the source query has no parameters; the query method therefore takes only the EntityManager.",
    "Field access is used (annotations on the fields) because eclipselink.weaving is false; column and table names are written exactly as in the DDL, always qualified with the schema {{schema}}.",
    "No associations, no foreign-key mappings and no schema generation were declared; the query is compiled from the entity names (FINANCIALMARKET, LISTEDSECURITY, MONETARYAMOUNT, SECURITY) and their attribute names."
  ]
}
```