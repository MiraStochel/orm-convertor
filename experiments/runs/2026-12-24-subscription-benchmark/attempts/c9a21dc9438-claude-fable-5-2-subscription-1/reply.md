FILE: LISTEDSECURITY.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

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

    @Nationalized
    @Column(name = "HASTICKERSYMBOL", length = 1024)
    private String HASTICKERSYMBOL;

    @Nationalized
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

FILE: SECURITIESTRANSACTION.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity(name = "SECURITIESTRANSACTION")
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

    @Nationalized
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

FILE: Fiben65.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben65 {

    public static Query fiben65(EntityManager em) {
        String jpql =
            "select sum(oSecuritiesTransaction.HASCOUNT), "
            + "oListedSecurity.HASTICKERSYMBOL, "
            + "oListedSecurity.HASLEGALNAME "
            + "from SECURITIESTRANSACTION oSecuritiesTransaction "
            + "join LISTEDSECURITY oListedSecurity "
            + "on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID "
            + "where oSecuritiesTransaction.HASTYPE = '1' "
            + "and oListedSecurity.HASLEGALNAME = 'Microsoft' "
            + "group by oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME";
        return em.createQuery(jpql);
    }
}
```

FILE: Fiben65.jpql | JpqlQuery
```
select sum(oSecuritiesTransaction.HASCOUNT), oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME from SECURITIESTRANSACTION oSecuritiesTransaction join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID where oSecuritiesTransaction.HASTYPE = '1' and oListedSecurity.HASLEGALNAME = 'Microsoft' group by oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached an account context note holding the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface's system prompt supplied an environment description (working directory, platform, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The Java package is `Fiben`, the namespace of the input, rather than the example name `Shop`.",
    "The query class is named `Fiben65` after the source file Fiben65.sql and its static method is named `fiben65` after the query name the caller uses; the JPQL file is Fiben65.jpql.",
    "The entity classes use field access (annotations on the fields), so the persistent attribute names are exactly the property names of the input (e.g. HASLEGALNAME); getters and setters follow the pattern getHASLEGALNAME / setHASLEGALNAME.",
    "REFERSTO is kept as a basic Long attribute, as in the input, rather than a @ManyToOne association; the join is written as a Hibernate entity join with an explicit ON condition, which renders as an inner join.",
    "DateTime? is mapped to java.time.LocalDateTime, long? to Long, double? to Double, and the non-nullable long keys to primitive long.",
    "The NVARCHAR columns are marked @Nationalized so that Hibernate treats them as NVARCHAR; the comparison uses the column collation Latin1_General_100_BIN2 either way, as in the source SQL.",
    "The literals '1' and 'Microsoft' are kept as literals in the JPQL, as in the source SQL, since the source query has no parameters.",
    "sum over the Double attribute HASCOUNT returns a Double, matching the double that the source returns for SUM over a FLOAT column.",
    "No native SQL was needed, so there is no SqlQuery file.",
    "Each projection row comes back as Object[] in the order AggResult1, oListedSecurity_hasTickerSymbol, oListedSecurity_hasLegalName; JPQL select aliases were left out because the caller reads the fields by position."
  ]
}
```