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
        String jpql = """
            SELECT oMonetaryAmount.HASAMOUNT, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
            FROM LISTEDSECURITY oListedSecurity
            JOIN MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
            WHERE oMonetaryAmount.HASAMOUNT > (
                SELECT oInnerMonetaryAmount.HASAMOUNT
                FROM LISTEDSECURITY oInnerListedSecurity
                JOIN MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID
                JOIN SECURITY oInnerSecurity ON oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID
                JOIN FINANCIALMARKET oInnerFinancialMarket ON oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID
                WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'
            )
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: fiben113.jpql | JpqlQuery
```
SELECT oMonetaryAmount.HASAMOUNT, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
FROM LISTEDSECURITY oListedSecurity
JOIN MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT > (
    SELECT oInnerMonetaryAmount.HASAMOUNT
    FROM LISTEDSECURITY oInnerListedSecurity
    JOIN MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID
    JOIN SECURITY oInnerSecurity ON oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID
    JOIN FINANCIALMARKET oInnerFinancialMarket ON oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID
    WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'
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
    "The package is Fiben, the namespace of the input, since the input has one.",
    "Entity classes and properties keep the input names; each class is a JPA entity with @Table(name, schema = \"{{schema}}\") and a single @Id on its primary key column.",
    "Foreign-key columns (HASLASTTRADEDVALUE, ISTRADEDON, LISTEDSECURITYID as a join key) are mapped as plain columns, not as relationships, so that the joins are written as explicit JPQL entity joins with ON conditions, which reproduce the source's INNER JOIN semantics.",
    "DATETIME2 maps to java.time.LocalDateTime; nullable SQL columns map to boxed Java types (Long, Double, String, LocalDateTime).",
    "The projection query is a Query (not TypedQuery) returned by em.createQuery(jpql), and the select items carry no result-variable aliases, since the caller reads the rows by position.",
    "The query method is named fiben113 as the query is named; its class is Fiben113, in file Fiben113.java, as the class must be named after the file.",
    "The JPQL text file is named fiben113.jpql after the method name, following the rule MethodName.jpql; the text in the Java method is identical to the file content.",
    "The JPQL text uses the entity names that default to the class names (LISTEDSECURITY, MONETARYAMOUNT, SECURITY, FINANCIALMARKET).",
    "The literal 'ADBE' is kept as written; no parameter is introduced because the source has none.",
    "No native SQL is used, so no SqlQuery file is produced."
  ]
}
```