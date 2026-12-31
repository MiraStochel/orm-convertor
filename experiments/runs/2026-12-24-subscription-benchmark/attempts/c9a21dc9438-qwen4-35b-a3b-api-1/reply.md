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

FILE: SECURITIESTRANSACTION.java | JavaEntity

```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "SECURITIESTRANSACTION", schema = "{{schema}}")
public class SECURITIESTRANSACTION {

    @Id
    @Column(name = "SECURITIESTRANSACTIONID")
    private long SECURITIESTRANSACTIONID;

    @Column(name = "ISFACILITATEDBY")
    private Long ISFACILITATEDBY;

    @Column(name = "HASPRICE")
    private Long HASPRICE;

    @ManyToOne
    @JoinColumn(name = "REFERSTO")
    private LISTEDSECURITY REFERSTO;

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

    public LISTEDSECURITY getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(LISTEDSECURITY REFERSTO) {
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

FILE: Fiben65.java | JavaQuery

```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben65 {

    public static final String JPQL =
            "SELECT SUM(t.HASCOUNT), s.HASTICKERSYMBOL, s.HASLEGALNAME "
            + "FROM SECURITIESTRANSACTION t "
            + "INNER JOIN t.REFERSTO s "
            + "WHERE t.HASTYPE = '1' "
            + "AND s.HASLEGALNAME = 'Microsoft' "
            + "GROUP BY s.HASTICKERSYMBOL, s.HASLEGALNAME";

    public static Query fiben65(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: Fiben65.jpql | JpqlQuery

```
SELECT SUM(t.HASCOUNT), s.HASTICKERSYMBOL, s.HASLEGALNAME FROM SECURITIESTRANSACTION t INNER JOIN t.REFERSTO s WHERE t.HASTYPE = '1' AND s.HASLEGALNAME = 'Microsoft' GROUP BY s.HASTICKERSYMBOL, s.HASLEGALNAME
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as served through this assistant interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is 'Fiben', taken from the namespace of the input files (the template's 'Shop' is only a placeholder, and the rules say to use the input's namespace).",
    "Entity and property names are kept exactly as in the input, including their all-uppercase spelling and the getters/setters spelled getFIELD/setFIELD; field access is used because @Id sits on the field.",
    "BIGINT is mapped as Long/long (long for the non-nullable primary keys), DATETIME2(6) as java.time.LocalDateTime, FLOAT as java.lang.Double, NVARCHAR(1024) as String with length 1024.",
    "The schema '{{schema}}' is written in every @Table annotation; no table, column or constraint is generated by the code.",
    "SECURITIESTRANSACTION.REFERSTO is mapped as a unidirectional @ManyToOne to LISTEDSECURITY with @JoinColumn(name = \"REFERSTO\"), matching the declared foreign key; no inverse collection is mapped in LISTEDSECURITY because no query needs it.",
    "The source query is translated to JPQL rather than native SQL: the INNER JOIN is expressed through the REFERSTO association, and the two literals ('1' and 'Microsoft') are left inline exactly as in the source because the query has no parameters.",
    "The query is a projection, so em.createQuery(jpql) is used and returns a raw jakarta.persistence.Query; because the select clause lists three items, each row comes back as an Object[] in the order SUM(HASCOUNT), HASTICKERSYMBOL, HASLEGALNAME, i.e. AggResult1, oListedSecurity_hasTickerSymbol, oListedSecurity_hasLegalName. JPQL has no select-item aliases, so the source column aliases cannot be carried over.",
    "No row ordering is produced, since the caller does not compare the order of the rows.",
    "String literals are sent as NVARCHAR parameters by the driver (sendStringParametersAsUnicode = true); the column collation of the target columns governs the comparison, exactly as in the source T-SQL."
  ]
}
```