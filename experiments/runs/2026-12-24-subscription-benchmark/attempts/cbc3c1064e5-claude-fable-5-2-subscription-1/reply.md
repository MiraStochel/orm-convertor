FILE: FINANCIALSERVICEACCOUNT.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "FINANCIALSERVICEACCOUNT", schema = "{{schema}}")
public class FINANCIALSERVICEACCOUNT {

    @Id
    @Column(name = "FINANCIALSERVICEACCOUNTID", nullable = false)
    private long FINANCIALSERVICEACCOUNTID;

    @Column(name = "ISOWNEDBY")
    private Long ISOWNEDBY;

    @Column(name = "ISMANAGEDBY")
    private Long ISMANAGEDBY;

    @Column(name = "HASACCOUNTNUMBER")
    private Integer HASACCOUNTNUMBER;

    @Column(name = "HASSTARTDATE")
    private LocalDateTime HASSTARTDATE;

    public FINANCIALSERVICEACCOUNT() {
    }

    public long getFINANCIALSERVICEACCOUNTID() {
        return FINANCIALSERVICEACCOUNTID;
    }

    public void setFINANCIALSERVICEACCOUNTID(long FINANCIALSERVICEACCOUNTID) {
        this.FINANCIALSERVICEACCOUNTID = FINANCIALSERVICEACCOUNTID;
    }

    public Long getISOWNEDBY() {
        return ISOWNEDBY;
    }

    public void setISOWNEDBY(Long ISOWNEDBY) {
        this.ISOWNEDBY = ISOWNEDBY;
    }

    public Long getISMANAGEDBY() {
        return ISMANAGEDBY;
    }

    public void setISMANAGEDBY(Long ISMANAGEDBY) {
        this.ISMANAGEDBY = ISMANAGEDBY;
    }

    public Integer getHASACCOUNTNUMBER() {
        return HASACCOUNTNUMBER;
    }

    public void setHASACCOUNTNUMBER(Integer HASACCOUNTNUMBER) {
        this.HASACCOUNTNUMBER = HASACCOUNTNUMBER;
    }

    public LocalDateTime getHASSTARTDATE() {
        return HASSTARTDATE;
    }

    public void setHASSTARTDATE(LocalDateTime HASSTARTDATE) {
        this.HASSTARTDATE = HASSTARTDATE;
    }
}
```

FILE: HOLDING.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "HOLDING", schema = "{{schema}}")
public class HOLDING {

    @Id
    @Column(name = "HOLDINGID", nullable = false)
    private long HOLDINGID;

    @Column(name = "ISHELDBY")
    private Long ISHELDBY;

    @Column(name = "REFERSTO")
    private Long REFERSTO;

    @Column(name = "HASDESCRIPTION", length = 1024)
    private String HASDESCRIPTION;

    @Column(name = "HASCOUNT")
    private Double HASCOUNT;

    public HOLDING() {
    }

    public long getHOLDINGID() {
        return HOLDINGID;
    }

    public void setHOLDINGID(long HOLDINGID) {
        this.HOLDINGID = HOLDINGID;
    }

    public Long getISHELDBY() {
        return ISHELDBY;
    }

    public void setISHELDBY(Long ISHELDBY) {
        this.ISHELDBY = ISHELDBY;
    }

    public Long getREFERSTO() {
        return REFERSTO;
    }

    public void setREFERSTO(Long REFERSTO) {
        this.REFERSTO = REFERSTO;
    }

    public String getHASDESCRIPTION() {
        return HASDESCRIPTION;
    }

    public void setHASDESCRIPTION(String HASDESCRIPTION) {
        this.HASDESCRIPTION = HASDESCRIPTION;
    }

    public Double getHASCOUNT() {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double HASCOUNT) {
        this.HASCOUNT = HASCOUNT;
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

FILE: PERSON.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PERSON", schema = "{{schema}}")
public class PERSON {

    @Id
    @Column(name = "PERSONID", nullable = false)
    private long PERSONID;

    @Column(name = "HASPLACEOFBIRTH")
    private Long HASPLACEOFBIRTH;

    @Column(name = "HASCITIZENSHIP")
    private Long HASCITIZENSHIP;

    @Column(name = "HASGENDER", length = 1024)
    private String HASGENDER;

    @Column(name = "HASDATEOFBIRTH")
    private LocalDateTime HASDATEOFBIRTH;

    @Column(name = "HASPERSONNAME", length = 1024)
    private String HASPERSONNAME;

    @Column(name = "HASLASTNAME", length = 1024)
    private String HASLASTNAME;

    @Column(name = "HASFIRSTNAME", length = 1024)
    private String HASFIRSTNAME;

    @Column(name = "HASMIDDLENAMEORINITIAL", length = 1024)
    private String HASMIDDLENAMEORINITIAL;

    public PERSON() {
    }

    public long getPERSONID() {
        return PERSONID;
    }

    public void setPERSONID(long PERSONID) {
        this.PERSONID = PERSONID;
    }

    public Long getHASPLACEOFBIRTH() {
        return HASPLACEOFBIRTH;
    }

    public void setHASPLACEOFBIRTH(Long HASPLACEOFBIRTH) {
        this.HASPLACEOFBIRTH = HASPLACEOFBIRTH;
    }

    public Long getHASCITIZENSHIP() {
        return HASCITIZENSHIP;
    }

    public void setHASCITIZENSHIP(Long HASCITIZENSHIP) {
        this.HASCITIZENSHIP = HASCITIZENSHIP;
    }

    public String getHASGENDER() {
        return HASGENDER;
    }

    public void setHASGENDER(String HASGENDER) {
        this.HASGENDER = HASGENDER;
    }

    public LocalDateTime getHASDATEOFBIRTH() {
        return HASDATEOFBIRTH;
    }

    public void setHASDATEOFBIRTH(LocalDateTime HASDATEOFBIRTH) {
        this.HASDATEOFBIRTH = HASDATEOFBIRTH;
    }

    public String getHASPERSONNAME() {
        return HASPERSONNAME;
    }

    public void setHASPERSONNAME(String HASPERSONNAME) {
        this.HASPERSONNAME = HASPERSONNAME;
    }

    public String getHASLASTNAME() {
        return HASLASTNAME;
    }

    public void setHASLASTNAME(String HASLASTNAME) {
        this.HASLASTNAME = HASLASTNAME;
    }

    public String getHASFIRSTNAME() {
        return HASFIRSTNAME;
    }

    public void setHASFIRSTNAME(String HASFIRSTNAME) {
        this.HASFIRSTNAME = HASFIRSTNAME;
    }

    public String getHASMIDDLENAMEORINITIAL() {
        return HASMIDDLENAMEORINITIAL;
    }

    public void setHASMIDDLENAMEORINITIAL(String HASMIDDLENAMEORINITIAL) {
        this.HASMIDDLENAMEORINITIAL = HASMIDDLENAMEORINITIAL;
    }
}
```

FILE: Fiben161.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben161 {

    public static Query fiben161(EntityManager em) {
        String jpql =
            "SELECT COUNT(oOuterPerson.HASPERSONNAME) AS AggResult1 "
            + "FROM PERSON oOuterPerson "
            + "WHERE oOuterPerson.HASPERSONNAME IN ("
            + "SELECT oPerson.HASPERSONNAME "
            + "FROM HOLDING oHolding, LISTEDSECURITY oListedSecurity, "
            + "FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson "
            + "WHERE oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID "
            + "AND oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID "
            + "AND FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID "
            + "GROUP BY oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME "
            + "HAVING SUM(oHolding.HASCOUNT) < 100.0)";
        Query query = em.createQuery(jpql);
        // Makes every row an Object[] even though the select clause has a single item.
        query.setHint("eclipselink.result-type", "Array");
        return query;
    }
}
```

FILE: Fiben161.jpql | JpqlQuery
```jpql
SELECT COUNT(oOuterPerson.HASPERSONNAME) AS AggResult1 FROM PERSON oOuterPerson WHERE oOuterPerson.HASPERSONNAME IN (SELECT oPerson.HASPERSONNAME FROM HOLDING oHolding, LISTEDSECURITY oListedSecurity, FINANCIALSERVICEACCOUNT FinancialServiceAccount1, PERSON oPerson WHERE oHolding.REFERSTO = oListedSecurity.LISTEDSECURITYID AND oHolding.ISHELDBY = FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID AND FinancialServiceAccount1.ISOWNEDBY = oPerson.PERSONID GROUP BY oPerson.HASPERSONNAME, oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME HAVING SUM(oHolding.HASCOUNT) < 100.0)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder from the interface carrying the user's e-mail address; ignored and not used in the translation.",
    "An environment description from the interface (working directory, platform, shell, OS version, model name, current date); ignored except for naming the model in this report."
  ],
  "assumptions": [
    "The package of all files is Fiben, the namespace of the input, in place of the example package Shop.",
    "The query file is Fiben161.java with the public class Fiben161 and the static method fiben161(EntityManager em); the JPQL text is in Fiben161.jpql.",
    "The entities use field access with fields named exactly as the C# properties (upper case), so the JPQL attribute names equal the column names; getters and setters are getXXX/setXXX with the upper-case name.",
    "The foreign key columns are mapped as plain Long attributes, as in the input, with no relationship mappings; the INNER JOINs of the subquery are therefore written as theta joins with equality conditions in the WHERE clause, which is equivalent for inner joins.",
    "DATETIME2(6) columns are mapped to java.time.LocalDateTime, FLOAT to Double, INT to Integer, BIGINT to long (primary key) or Long (nullable), NVARCHAR to String.",
    "The hint eclipselink.result-type=Array is set so that each row comes back as an Object[] with the single element AggResult1; without it EclipseLink returns a bare scalar for a single-item select clause. Setting the hint makes EclipseLink parse the JPQL but does not run the query.",
    "COUNT comes back as a java.lang.Long, whereas the T-SQL COUNT is an int; the caller is assumed to compare the numeric values.",
    "The literal 100.0 is a JPQL double literal, which EclipseLink may bind as a float parameter; comparing the FLOAT sum with it gives the same result as comparing with the T-SQL numeric literal 100.0.",
    "The result variable AS AggResult1 is kept in the JPQL select clause to preserve the name of the projected field.",
    "The translation was not compiled or run, as the rules forbid running code."
  ]
}
```