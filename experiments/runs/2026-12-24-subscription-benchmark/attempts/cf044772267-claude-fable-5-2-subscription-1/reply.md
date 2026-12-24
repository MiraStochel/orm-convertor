FILE: FINANCIALSERVICEACCOUNT.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity(name = "FINANCIALSERVICEACCOUNT")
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

FILE: PERSON.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import org.hibernate.annotations.Nationalized;

@Entity(name = "PERSON")
@Table(name = "PERSON", schema = "{{schema}}")
public class PERSON {

    @Id
    @Column(name = "PERSONID", nullable = false)
    private long PERSONID;

    @Column(name = "HASPLACEOFBIRTH")
    private Long HASPLACEOFBIRTH;

    @Column(name = "HASCITIZENSHIP")
    private Long HASCITIZENSHIP;

    @Nationalized
    @Column(name = "HASGENDER", length = 1024)
    private String HASGENDER;

    @Column(name = "HASDATEOFBIRTH")
    private LocalDateTime HASDATEOFBIRTH;

    @Nationalized
    @Column(name = "HASPERSONNAME", length = 1024)
    private String HASPERSONNAME;

    @Nationalized
    @Column(name = "HASLASTNAME", length = 1024)
    private String HASLASTNAME;

    @Nationalized
    @Column(name = "HASFIRSTNAME", length = 1024)
    private String HASFIRSTNAME;

    @Nationalized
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

FILE: Fiben22.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben22 {

    public static Query fiben22(EntityManager em) {
        String jpql = "select cast(count(oFinancialServiceAccount.HASACCOUNTNUMBER) as Integer) as AggResult1, "
                + "oPerson.HASPERSONNAME as oPerson_hasPersonName "
                + "from FINANCIALSERVICEACCOUNT oFinancialServiceAccount "
                + "join PERSON oPerson on oFinancialServiceAccount.ISOWNEDBY = oPerson.PERSONID "
                + "group by oPerson.HASPERSONNAME "
                + "order by count(oFinancialServiceAccount.HASACCOUNTNUMBER) desc, oPerson.HASPERSONNAME "
                + "fetch first 1 rows only";
        return em.createQuery(jpql);
    }
}
```

FILE: Fiben22.jpql | JpqlQuery
```
select cast(count(oFinancialServiceAccount.HASACCOUNTNUMBER) as Integer) as AggResult1, oPerson.HASPERSONNAME as oPerson_hasPersonName from FINANCIALSERVICEACCOUNT oFinancialServiceAccount join PERSON oPerson on oFinancialServiceAccount.ISOWNEDBY = oPerson.PERSONID group by oPerson.HASPERSONNAME order by count(oFinancialServiceAccount.HASACCOUNTNUMBER) desc, oPerson.HASPERSONNAME fetch first 1 rows only
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context entry with the user's e-mail address (userEmail); it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report, and the rest was ignored."
  ],
  "assumptions": [
    "The package is `Fiben`, the namespace of the input, following the rule that the namespace of the input is used where it has one.",
    "The query class is `Fiben22` (file Fiben22.java, named after the source file Fiben22.sql) and its static method is `fiben22`, the name the caller uses for the query; the JPQL text is in Fiben22.jpql.",
    "TOP (1) is written in the HQL text as `fetch first 1 rows only`, so that the .jpql file carries the whole query and no setMaxResults call is needed.",
    "COUNT returns INT in T-SQL, whereas HQL count() returns Long; the count is cast to Integer so the first field has the same type as in the source. Its value is the same.",
    "ORDER BY AggResult1 DESC is written as `order by count(...) desc`, repeating the aggregate instead of the alias; it sorts by the same value.",
    "The foreign-key columns ISOWNEDBY and ISMANAGEDBY are mapped as plain Long attributes, as in the input classes, not as @ManyToOne associations; the join is an HQL entity join with an explicit ON condition.",
    "C# `long` maps to primitive `long` for the keys, `long?` to Long, `int?` to Integer, `DateTime?` (DATETIME2(6)) to java.time.LocalDateTime, and `string?` to String.",
    "The NVARCHAR columns are marked with Hibernate's @Nationalized and length 1024; this affects only the JDBC binding and reading of the strings, and no DDL is generated.",
    "Field access is used (annotations on the fields), with the field names kept in upper case exactly as the input properties; getters and setters are named get/set plus the upper-case property name.",
    "The projection is returned as an untyped `Query` from `em.createQuery(jpql)`, each row an Object[] of {AggResult1, oPerson_hasPersonName}.",
    "The sort on HASPERSONNAME happens in the database with the column's collation (Latin1_General_100_BIN2) and SQL Server's default NULL ordering, as in the source; no nulls first/last clause is added."
  ]
}
```