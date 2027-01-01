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

    private static final String JPQL = """
        SELECT oMonetaryAmount.HASAMOUNT, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
        FROM LISTEDSECURITY oListedSecurity
        INNER JOIN MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
        WHERE oMonetaryAmount.HASAMOUNT > (
            SELECT oInnerMonetaryAmount.HASAMOUNT
            FROM LISTEDSECURITY oInnerListedSecurity
            INNER JOIN MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID
            INNER JOIN SECURITY oInnerSecurity ON oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID
            INNER JOIN FINANCIALMARKET oInnerFinancialMarket ON oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID
            WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'
        )
        """;

    public static Query fiben113(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: fiben113.jpql | JpqlQuery
```text
SELECT oMonetaryAmount.HASAMOUNT, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
FROM LISTEDSECURITY oListedSecurity
INNER JOIN MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT > (
    SELECT oInnerMonetaryAmount.HASAMOUNT
    FROM LISTEDSECURITY oInnerListedSecurity
    INNER JOIN MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID
    INNER JOIN SECURITY oInnerSecurity ON oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID
    INNER JOIN FINANCIALMARKET oInnerFinancialMarket ON oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID
    WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE'
)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input files.",
    "Entity class names, property names and query names are kept as in the input; the table names are the input's table names in {{schema}}.",
    "No relationships are mapped. The joins of the source SQL are written as JPQL entity joins with an ON clause over the basic key attributes (JPA 2.1 style), so the entities carry only basic attributes.",
    "The source SQL is translated to JPQL, not to native SQL, so no SqlQuery file is written.",
    "The query method is fiben113 and its Java class is Fiben113, named after the file. Its JPQL file is named fiben113.jpql after the method, following the MethodName.jpql rule. The JPQL text is also embedded as a Java text block, so the Java file does not read the .jpql file.",
    "The projection lists the three fields in the order of the source select clause without result-variable aliases, because the caller reads the rows by position.",
    "The result type is Query, since the query returns a projection. The method takes only EntityManager em, since the source has no parameters.",
    "Primitive long is used for the non-null BIGINT primary keys; nullable columns use wrapper types (Long, Double, String). HASAMOUNT FLOAT maps to Double, and HASLISTINGDATE DATETIME2(6) maps to LocalDateTime.",
    "The literal 'ADBE' is kept as a JPQL literal, as in the source, so the column collation decides the comparison in both versions.",
    "The scalar subquery is kept as written. If it returns more than one row, SQL Server raises the same error as for the source SQL, and the translation does not change this behaviour.",
    "INNER JOIN is used in JPQL to match the source's INNER JOIN keyword. The FINANCIALMARKET join in the subquery is kept although no column of it is selected, as in the source.",
    "Each entity class is annotated with @Table(schema = \"{{schema}}\") and has an @Id on its primary key column."
  ]
}
```