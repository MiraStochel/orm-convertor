FILE: FINANCIALMARKET.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "FINANCIALMARKET")
@Table(name = "FINANCIALMARKET", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class FINANCIALMARKET {

    @Id
    @Column(name = "FINANCIALMARKETID", nullable = false)
    private Long FINANCIALMARKETID;

    @Column(name = "HASNAME", length = 1024)
    private String HASNAME;

    public FINANCIALMARKET() {
    }

    public Long getFINANCIALMARKETID() {
        return FINANCIALMARKETID;
    }

    public void setFINANCIALMARKETID(Long value) {
        this.FINANCIALMARKETID = value;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String value) {
        this.HASNAME = value;
    }
}
```

FILE: LISTEDSECURITY.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity(name = "LISTEDSECURITY")
@Table(name = "LISTEDSECURITY", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class LISTEDSECURITY {

    @Id
    @Column(name = "LISTEDSECURITYID", nullable = false)
    private Long LISTEDSECURITYID;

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

FILE: MONETARYAMOUNT.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "MONETARYAMOUNT")
@Table(name = "MONETARYAMOUNT", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class MONETARYAMOUNT {

    @Id
    @Column(name = "MONETARYAMOUNTID", nullable = false)
    private Long MONETARYAMOUNTID;

    @Column(name = "HASCURRENCY")
    private Long HASCURRENCY;

    @Column(name = "HASAMOUNT")
    private Double HASAMOUNT;

    public MONETARYAMOUNT() {
    }

    public Long getMONETARYAMOUNTID() {
        return MONETARYAMOUNTID;
    }

    public void setMONETARYAMOUNTID(Long value) {
        this.MONETARYAMOUNTID = value;
    }

    public Long getHASCURRENCY() {
        return HASCURRENCY;
    }

    public void setHASCURRENCY(Long value) {
        this.HASCURRENCY = value;
    }

    public Double getHASAMOUNT() {
        return HASAMOUNT;
    }

    public void setHASAMOUNT(Double value) {
        this.HASAMOUNT = value;
    }
}
```

FILE: SECURITY.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "SECURITY")
@Table(name = "SECURITY", schema = "{{schema}}")
@Access(AccessType.FIELD)
public class SECURITY {

    @Id
    @Column(name = "SECURITYID", nullable = false)
    private Long SECURITYID;

    @Column(name = "ISTRADEDON")
    private Long ISTRADEDON;

    @Column(name = "ISPROVIDEDBY")
    private Long ISPROVIDEDBY;

    public SECURITY() {
    }

    public Long getSECURITYID() {
        return SECURITYID;
    }

    public void setSECURITYID(Long value) {
        this.SECURITYID = value;
    }

    public Long getISTRADEDON() {
        return ISTRADEDON;
    }

    public void setISTRADEDON(Long value) {
        this.ISTRADEDON = value;
    }

    public Long getISPROVIDEDBY() {
        return ISPROVIDEDBY;
    }

    public void setISPROVIDEDBY(Long value) {
        this.ISPROVIDEDBY = value;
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
                SELECT oMonetaryAmount.HASAMOUNT AS oMonetaryAmount_hasAmount, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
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
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: Fiben113.jpql | JpqlQuery
```jpql
SELECT oMonetaryAmount.HASAMOUNT AS oMonetaryAmount_hasAmount, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder with the user's account email address, supplied by the interface; ignored, not used in the translation",
    "An environment description supplied by the interface (agent framework, working directory, operating system, shell, current date, model name); not used in the translation, except that the model name is given in this report"
  ],
  "assumptions": [
    "The package is Fiben, the namespace of the input, rather than the example name Shop.",
    "The query class and its files are named Fiben113 after the input file Fiben113.sql, and the method is named fiben113 as in the calling description.",
    "The Java fields keep the upper-case property names of the input; getters and setters are get/set followed by that name, and the entities use field access.",
    "Foreign key columns are mapped as plain Long attributes, as in the input, and not as relationships.",
    "The key properties, non-nullable long in the input, are mapped as the wrapper type Long; DateTime? is mapped as java.time.LocalDateTime for DATETIME2(6).",
    "The INNER JOINs are written as comma-separated range variables with the join conditions in the WHERE clause, which is equivalent for inner joins and is standard JPQL for entities without mapped relationships.",
    "The column alias inside the scalar subquery is omitted because it has no effect on the result.",
    "As in the source, the scalar subquery is expected to return at most one row; if several listed securities had the ticker 'ADBE', SQL Server would raise the same error for both versions.",
    "The code was neither compiled nor run."
  ]
}
```