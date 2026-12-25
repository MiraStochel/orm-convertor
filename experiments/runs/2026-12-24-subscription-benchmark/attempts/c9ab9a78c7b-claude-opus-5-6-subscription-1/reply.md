FILE: LISTEDSECURITY.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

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

    public void setLISTEDSECURITYID(long value) {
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

    public void setMONETARYAMOUNTID(long value) {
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

FILE: Fiben11.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben11 {

    private static final String JPQL = """
            select max(oMonetaryAmount.HASAMOUNT) as AggResult1
            from LISTEDSECURITY oListedSecurity
            inner join MONETARYAMOUNT oMonetaryAmount on oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
            where oListedSecurity.HASTICKERSYMBOL = 'MSFT'
            order by AggResult1 desc
            """;

    public static Query fiben11(EntityManager em) {
        return em.createQuery(JPQL, Object[].class)
                .setMaxResults(1);
    }
}
```

FILE: Fiben11.jpql | JpqlQuery
```
select max(oMonetaryAmount.HASAMOUNT) as AggResult1
from LISTEDSECURITY oListedSecurity
inner join MONETARYAMOUNT oMonetaryAmount on oListedSecurity.HASLASTTRADEDVALUE = oMonetaryAmount.MONETARYAMOUNTID
where oListedSecurity.HASTICKERSYMBOL = 'MSFT'
order by AggResult1 desc
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) supplied a system prompt with environment details (working directory, platform, shell, OS version, current date, model name) and general instructions on time estimates and on handling downloaded files; none of it was used for the translation.",
    "The interface supplied the user's e-mail address as automatic context; it was not used for the translation."
  ],
  "assumptions": [
    "The package is Fiben, taken from the namespace of the input classes.",
    "The query class and the JPQL file are named Fiben11 after the source file Fiben11.sql; the method is named fiben11 as in the calling description.",
    "TOP (1) is translated as setMaxResults(1) in the Java method, so the row limit does not appear in the .jpql file. The aggregate without GROUP BY returns exactly one row in any case.",
    "The query is created with the result class Object[].class, because an untyped query with a single select item would return the bare Double instead of an Object[]. The method still returns Query, as asked for a projection.",
    "HASLASTTRADEDVALUE is kept as a plain Long attribute, as in the input class, and not mapped as an association; the join is therefore an entity join with an ON condition.",
    "DATETIME2(6) is mapped to java.time.LocalDateTime, FLOAT to Double and nullable BIGINT to Long.",
    "The NVARCHAR columns are marked with Hibernate's @Nationalized annotation, so that they are bound and read as national character data.",
    "The annotations are placed on the fields (field access), so the attribute names in JPQL are exactly the property names of the input.",
    "The code was not compiled or run."
  ]
}
```