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
    @Column(name = "FINANCIALMARKETID")
    private Long FINANCIALMARKETID;

    @Column(name = "HASNAME", length = 1024, nullable = true, columnDefinition = "nvarchar(1024)")
    private String HASNAME;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "LISTEDSECURITY", schema = "{{schema}}")
public class LISTEDSECURITY {

    @Id
    @Column(name = "LISTEDSECURITYID")
    private Long LISTEDSECURITYID;

    @Column(name = "HASLASTTRADEDVALUE", nullable = true)
    private Long HASLASTTRADEDVALUE;

    @Column(name = "HASLISTINGDATE", secondPrecision = 6, nullable = true)
    private LocalDateTime HASLISTINGDATE;

    @Column(name = "HASTICKERSYMBOL", length = 1024, nullable = true, columnDefinition = "nvarchar(1024)")
    private String HASTICKERSYMBOL;

    @Column(name = "HASLEGALNAME", length = 1024, nullable = true, columnDefinition = "nvarchar(1024)")
    private String HASLEGALNAME;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "MONETARYAMOUNT", schema = "{{schema}}")
public class MONETARYAMOUNT {

    @Id
    @Column(name = "MONETARYAMOUNTID")
    private Long MONETARYAMOUNTID;

    @Column(name = "HASCURRENCY", nullable = true)
    private Long HASCURRENCY;

    @Column(name = "HASAMOUNT", nullable = true)
    private Double HASAMOUNT;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "SECURITY", schema = "{{schema}}")
public class SECURITY {

    @Id
    @Column(name = "SECURITYID")
    private Long SECURITYID;

    @Column(name = "ISTRADEDON", nullable = true)
    private Long ISTRADEDON;

    @Column(name = "ISPROVIDEDBY", nullable = true)
    private Long ISPROVIDEDBY;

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

FILE: Fiben113Query.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class Fiben113Query {
public static Query fiben113(EntityManager em) {
    return em.createQuery("""
        select oMonetaryAmount.HASAMOUNT as oMonetaryAmount_hasAmount, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName
        from LISTEDSECURITY oListedSecurity
            join MONETARYAMOUNT oMonetaryAmount on oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
        where oMonetaryAmount.HASAMOUNT > (select oInnerMonetaryAmount.HASAMOUNT as oInnerMonetaryAmount_hasAmount from LISTEDSECURITY oInnerListedSecurity, MONETARYAMOUNT oInnerMonetaryAmount, SECURITY oInnerSecurity, FINANCIALMARKET oInnerFinancialMarket where oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID and oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID and oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID and oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE')
        """);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select oMonetaryAmount.HASAMOUNT as oMonetaryAmount_hasAmount, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName
from LISTEDSECURITY oListedSecurity
    join MONETARYAMOUNT oMonetaryAmount on oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
where oMonetaryAmount.HASAMOUNT > (select oInnerMonetaryAmount.HASAMOUNT as oInnerMonetaryAmount_hasAmount from LISTEDSECURITY oInnerListedSecurity, MONETARYAMOUNT oInnerMonetaryAmount, SECURITY oInnerSecurity, FINANCIALMARKET oInnerFinancialMarket where oInnerListedSecurity.HASLASTTRADEDVALUE = oInnerMonetaryAmount.MONETARYAMOUNTID and oInnerListedSecurity.LISTEDSECURITYID = oInnerSecurity.SECURITYID and oInnerSecurity.ISTRADEDON = oInnerFinancialMarket.FINANCIALMARKETID and oInnerListedSecurity.HASTICKERSYMBOL = 'ADBE')
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (FINANCIALMARKET): Table name 'FINANCIALMARKET' supplied by the database catalog.",
    "Supplied (FINANCIALMARKET): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (FINANCIALMARKET.FINANCIALMARKETID): Database type BigInt supplied by the database catalog from '{{schema}}.FINANCIALMARKET'.",
    "Supplied (FINANCIALMARKET.FINANCIALMARKETID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.FINANCIALMARKET'.",
    "Supplied (FINANCIALMARKET.HASNAME): Database type VarChar supplied by the database catalog from '{{schema}}.FINANCIALMARKET'.",
    "Supplied (FINANCIALMARKET.HASNAME): Length 1024 supplied by the database catalog from '{{schema}}.FINANCIALMARKET'.",
    "Supplied (FINANCIALMARKET.HASNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.FINANCIALMARKET'.",
    "Supplied (FINANCIALMARKET): Primary key (FINANCIALMARKETID) supplied by the database catalog from '{{schema}}.FINANCIALMARKET'.",
    "Supplied (LISTEDSECURITY): Table name 'LISTEDSECURITY' supplied by the database catalog.",
    "Supplied (LISTEDSECURITY): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (LISTEDSECURITY.LISTEDSECURITYID): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.LISTEDSECURITYID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLASTTRADEDVALUE): Database type BigInt supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLASTTRADEDVALUE): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Database type Timestamp supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLISTINGDATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Length 1024 supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASTICKERSYMBOL): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Database type VarChar supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Length 1024 supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY.HASLEGALNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (LISTEDSECURITY): Primary key (LISTEDSECURITYID) supplied by the database catalog from '{{schema}}.LISTEDSECURITY'.",
    "Supplied (MONETARYAMOUNT): Table name 'MONETARYAMOUNT' supplied by the database catalog.",
    "Supplied (MONETARYAMOUNT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (MONETARYAMOUNT.MONETARYAMOUNTID): Database type BigInt supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.MONETARYAMOUNTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.HASCURRENCY): Database type BigInt supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.HASCURRENCY): Nullability (NULL) supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.HASAMOUNT): Database type DoublePrecision supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT.HASAMOUNT): Nullability (NULL) supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (MONETARYAMOUNT): Primary key (MONETARYAMOUNTID) supplied by the database catalog from '{{schema}}.MONETARYAMOUNT'.",
    "Supplied (SECURITY): Table name 'SECURITY' supplied by the database catalog.",
    "Supplied (SECURITY): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (SECURITY.SECURITYID): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.SECURITYID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.ISTRADEDON): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.ISTRADEDON): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.ISPROVIDEDBY): Database type BigInt supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY.ISPROVIDEDBY): Nullability (NULL) supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Supplied (SECURITY): Primary key (SECURITYID) supplied by the database catalog from '{{schema}}.SECURITY'.",
    "Incompleteness (LISTEDSECURITY): The catalog states the foreign key FK_LISTEDSECURITY_HASLASTTRADEDVALUE_MONETARYAMOUNT towards 'MONETARYAMOUNT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (LISTEDSECURITY): The catalog states the foreign key FK_SECURITY_LISTEDSECURITY towards 'SECURITY', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (SECURITY): The catalog states the foreign key FK_SECURITY_ISTRADEDON_FINANCIALMARKET towards 'FINANCIALMARKET', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```
