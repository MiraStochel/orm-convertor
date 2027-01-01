FILE: FINANCIALMARKET.java | JavaEntity
```java
package Fiben;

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

    @Column(name = "HASNAME")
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
package Fiben;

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

FILE: MONETARYAMOUNT.java | JavaEntity
```java
package Fiben;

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
package Fiben;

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

FILE: Fiben113.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben113 {

    public static Query fiben113(EntityManager em) {
        return em.createQuery("""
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
            """);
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
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input; the example name Shop in the rules was treated as a placeholder.",
    "The source SQL is not a native query, so it is translated to JPQL and no SqlQuery file is written.",
    "The source query has no parameters, so fiben113 takes only EntityManager em and returns a raw Query whose rows are Object[] of the three selected paths in order.",
    "JPQL select items cannot carry aliases, so the column aliases of the source (oMonetaryAmount_hasAmount and the others) are dropped; the caller reads the rows by position, as the rules allow.",
    "The entities carry no navigation properties, as in the source classes; the foreign key columns stay basic attributes, and the source inner joins are written as theta joins in the WHERE clause, which gives the same inner-join semantics.",
    "The JPQL text is written inline in the Java method and also in fiben113.jpql, following the MethodName.jpql rule; the Java file is Fiben113.java, named after the source file Fiben113.sql.",
    "The scalar subquery is kept as in the source; if it returns more than one value, SQL Server raises the same error as for the source query.",
    "The string literal 'ADBE' is kept as a literal in the JPQL, so SQL Server applies the column collation Latin1_General_100_BIN2 to it as in the source.",
    "DATETIME2(6) is mapped to java.time.LocalDateTime for HASLISTINGDATE; the other types follow the C# types (long to long, long? to Long, double? to Double, string to String).",
    "Primary keys are mapped with @Id on the long fields; the FK column LISTEDSECURITYID to SECURITY is not mapped as a relationship.",
    "Entity names default to the class names, which are also the names used in the JPQL.",
    "Every table annotation uses the schema placeholder {{schema}} literally, as the rules require."
  ]
}
```