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

    public long getLISTEDSECURITYID() {
        return LISTEDSECURITYID;
    }

    public void setLISTEDSECURITYID(long lISTEDSECURITYID) {
        this.LISTEDSECURITYID = lISTEDSECURITYID;
    }

    public Long getHASLASTTRADEDVALUE() {
        return HASLASTTRADEDVALUE;
    }

    public void setHASLASTTRADEDVALUE(Long hASLASTTRADEDVALUE) {
        this.HASLASTTRADEDVALUE = hASLASTTRADEDVALUE;
    }

    public LocalDateTime getHASLISTINGDATE() {
        return HASLISTINGDATE;
    }

    public void setHASLISTINGDATE(LocalDateTime hASLISTINGDATE) {
        this.HASLISTINGDATE = hASLISTINGDATE;
    }

    public String getHASTICKERSYMBOL() {
        return HASTICKERSYMBOL;
    }

    public void setHASTICKERSYMBOL(String hASTICKERSYMBOL) {
        this.HASTICKERSYMBOL = hASTICKERSYMBOL;
    }

    public String getHASLEGALNAME() {
        return HASLEGALNAME;
    }

    public void setHASLEGALNAME(String hASLEGALNAME) {
        this.HASLEGALNAME = hASLEGALNAME;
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

    public long getSECURITIESTRANSACTIONID() {
        return SECURITIESTRANSACTIONID;
    }

    public void setSECURITIESTRANSACTIONID(long sECURITIESTRANSACTIONID) {
        this.SECURITIESTRANSACTIONID = sECURITIESTRANSACTIONID;
    }

    public Long getISFACILITATEDBY() {
        return ISFACILITATEDBY;
    }

    public void setISFACILITATEDBY(Long iSFACILITATEDBY) {
        this.ISFACILITATEDBY = iSFACILITATEDBY;
    }

    public Long getHASPRICE() {
        return HASPRICE;
    }

    public void setHASPRICE(Long hASPRICE) {
        this.HASPRICE = hASPRICE;
    }

    public Long getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(Long rEFERSTO) {
        this.REFERSTO = rEFERSTO;
    }

    public String getHASTYPE() {
        return HASTYPE;
    }

    public void setHASTYPE(String hASTYPE) {
        this.HASTYPE = hASTYPE;
    }

    public LocalDateTime getHASSETTLEMENTDATE() {
        return HASSETTLEMENTDATE;
    }

    public void setHASSETTLEMENTDATE(LocalDateTime hASSETTLEMENTDATE) {
        this.HASSETTLEMENTDATE = hASSETTLEMENTDATE;
    }

    public Double getHASCOUNT() {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double hASCOUNT) {
        this.HASCOUNT = hASCOUNT;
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
        String jpql = """
            select sum(oSecuritiesTransaction.HASCOUNT) as AggResult1, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName
            from SECURITIESTRANSACTION oSecuritiesTransaction
            inner join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
            where oSecuritiesTransaction.HASTYPE = '1'
              and oListedSecurity.HASLEGALNAME = 'Microsoft'
            group by oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: Fiben65.jpql | JpqlQuery
```jpql
select sum(oSecuritiesTransaction.HASCOUNT) as AggResult1, oListedSecurity.HASTICKERSYMBOL as oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME as oListedSecurity_hasLegalName
from SECURITIESTRANSACTION oSecuritiesTransaction
inner join LISTEDSECURITY oListedSecurity on oSecuritiesTransaction.REFERSTO = oListedSecurity.LISTEDSECURITYID
where oSecuritiesTransaction.HASTYPE = '1'
  and oListedSecurity.HASLEGALNAME = 'Microsoft'
group by oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace Fiben is used as the package of all files (package Fiben;).",
    "Entity classes keep the input class names and property names; the input's C# properties become private Java fields with getters and setters.",
    "Primary keys LISTEDSECURITYID and SECURITIESTRANSACTIONID are primitive long with no generation strategy, since the input assigns them.",
    "Nullable C# long? properties map to java.lang.Long; string? to String; DateTime? to java.time.LocalDateTime (DATETIME2(6)); double? to java.lang.Double (FLOAT).",
    "The REFERSTO foreign key is kept as a plain Long column, not as a @ManyToOne association, because the input exposes it as a plain long? property; the join in the query is therefore an explicit entity join with an ON condition.",
    "String columns carry length = 1024 as documentation only; no DDL is generated, so it has no effect on queries.",
    "Schema {{schema}} is written in each @Table annotation as required.",
    "The query fiben65 is a JPQL projection query: it takes only EntityManager, returns a Query without running it, and the JPQL text is both inlined in Fiben65.java (as a text block) and given as Fiben65.jpql; the two texts are identical in content.",
    "The class and file name Fiben65 follows the rule that the file is named after the class, and the method keeps the query name fiben65; the JPQL file is named Fiben65.jpql after the method with its first letter capitalized.",
    "The select aliases AggResult1, oListedSecurity_hasTickerSymbol and oListedSecurity_hasLegalName are kept as JPQL result variables; the caller reads the rows by position.",
    "The literal '1' and 'Microsoft' are kept as JPQL string literals; comparisons follow the column collation Latin1_General_100_BIN2 in both the source SQL and the translation.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "The entity names default to the simple class names, which equal the table names."
  ]
}
```