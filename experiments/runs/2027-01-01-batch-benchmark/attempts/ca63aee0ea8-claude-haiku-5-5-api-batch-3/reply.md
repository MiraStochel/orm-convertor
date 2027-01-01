FILE: ADDRESS.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ADDRESS", schema = "{{schema}}")
public class ADDRESS {

    @Id
    @Column(name = "ADDRESSID", nullable = false)
    private long ADDRESSID;

    @Column(name = "ISINDEXTO")
    private Long ISINDEXTO;

    @Column(name = "POSTALADDRESS")
    private Long POSTALADDRESS;

    @Column(name = "VIRTUALADDRESS")
    private Long VIRTUALADDRESS;

    public long getADDRESSID() {
        return ADDRESSID;
    }

    public void setADDRESSID(long ADDRESSID) {
        this.ADDRESSID = ADDRESSID;
    }

    public Long getISINDEXTO() {
        return ISINDEXTO;
    }

    public void setISINDEXTO(Long ISINDEXTO) {
        this.ISINDEXTO = ISINDEXTO;
    }

    public Long getPOSTALADDRESS() {
        return POSTALADDRESS;
    }

    public void setPOSTALADDRESS(Long POSTALADDRESS) {
        this.POSTALADDRESS = POSTALADDRESS;
    }

    public Long getVIRTUALADDRESS() {
        return VIRTUALADDRESS;
    }

    public void setVIRTUALADDRESS(Long VIRTUALADDRESS) {
        this.VIRTUALADDRESS = VIRTUALADDRESS;
    }
}
```

FILE: AUTONOMOUSAGENT.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "AUTONOMOUSAGENT", schema = "{{schema}}")
public class AUTONOMOUSAGENT {

    @Id
    @Column(name = "AUTONOMOUSAGENTID", nullable = false)
    private long AUTONOMOUSAGENTID;

    public long getAUTONOMOUSAGENTID() {
        return AUTONOMOUSAGENTID;
    }

    public void setAUTONOMOUSAGENTID(long AUTONOMOUSAGENTID) {
        this.AUTONOMOUSAGENTID = AUTONOMOUSAGENTID;
    }
}
```

FILE: COUNTRY.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "COUNTRY", schema = "{{schema}}")
public class COUNTRY {

    @Id
    @Column(name = "COUNTRYID", nullable = false)
    private long COUNTRYID;

    @Column(name = "HASNAME")
    private String HASNAME;

    @Column(name = "HASNUMERICCOUNTRYCODE")
    private String HASNUMERICCOUNTRYCODE;

    public long getCOUNTRYID() {
        return COUNTRYID;
    }

    public void setCOUNTRYID(long COUNTRYID) {
        this.COUNTRYID = COUNTRYID;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String HASNAME) {
        this.HASNAME = HASNAME;
    }

    public String getHASNUMERICCOUNTRYCODE() {
        return HASNUMERICCOUNTRYCODE;
    }

    public void setHASNUMERICCOUNTRYCODE(String HASNUMERICCOUNTRYCODE) {
        this.HASNUMERICCOUNTRYCODE = HASNUMERICCOUNTRYCODE;
    }
}
```

FILE: PERSON.java | JavaEntity
```java
package Fiben;

import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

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

    @Column(name = "HASGENDER")
    private String HASGENDER;

    @Column(name = "HASDATEOFBIRTH")
    private LocalDateTime HASDATEOFBIRTH;

    @Column(name = "HASPERSONNAME")
    private String HASPERSONNAME;

    @Column(name = "HASLASTNAME")
    private String HASLASTNAME;

    @Column(name = "HASFIRSTNAME")
    private String HASFIRSTNAME;

    @Column(name = "HASMIDDLENAMEORINITIAL")
    private String HASMIDDLENAMEORINITIAL;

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

FILE: POSTALADDRESS.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "POSTALADDRESS", schema = "{{schema}}")
public class POSTALADDRESS {

    @Id
    @Column(name = "POSTALADDRESSID", nullable = false)
    private long POSTALADDRESSID;

    @Column(name = "HASCOUNTRY")
    private Long HASCOUNTRY;

    @Column(name = "HASADDRESSLINE1")
    private String HASADDRESSLINE1;

    @Column(name = "HASADDRESSLINE2")
    private String HASADDRESSLINE2;

    @Column(name = "HASCITY")
    private String HASCITY;

    @Column(name = "HASPOSTALCODE")
    private String HASPOSTALCODE;

    @Column(name = "HASSTATE")
    private String HASSTATE;

    public long getPOSTALADDRESSID() {
        return POSTALADDRESSID;
    }

    public void setPOSTALADDRESSID(long POSTALADDRESSID) {
        this.POSTALADDRESSID = POSTALADDRESSID;
    }

    public Long getHASCOUNTRY() {
        return HASCOUNTRY;
    }

    public void setHASCOUNTRY(Long HASCOUNTRY) {
        this.HASCOUNTRY = HASCOUNTRY;
    }

    public String getHASADDRESSLINE1() {
        return HASADDRESSLINE1;
    }

    public void setHASADDRESSLINE1(String HASADDRESSLINE1) {
        this.HASADDRESSLINE1 = HASADDRESSLINE1;
    }

    public String getHASADDRESSLINE2() {
        return HASADDRESSLINE2;
    }

    public void setHASADDRESSLINE2(String HASADDRESSLINE2) {
        this.HASADDRESSLINE2 = HASADDRESSLINE2;
    }

    public String getHASCITY() {
        return HASCITY;
    }

    public void setHASCITY(String HASCITY) {
        this.HASCITY = HASCITY;
    }

    public String getHASPOSTALCODE() {
        return HASPOSTALCODE;
    }

    public void setHASPOSTALCODE(String HASPOSTALCODE) {
        this.HASPOSTALCODE = HASPOSTALCODE;
    }

    public String getHASSTATE() {
        return HASSTATE;
    }

    public void setHASSTATE(String HASSTATE) {
        this.HASSTATE = HASSTATE;
    }
}
```

FILE: Fiben199.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben199 {

    public static Query fiben199(EntityManager em) {
        String jpql = """
SELECT oPerson.HASPERSONNAME, oCountry.HASNUMERICCOUNTRYCODE, oCountry.HASNAME
FROM PERSON oPerson
INNER JOIN COUNTRY oCountry ON oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
WHERE oCountry.HASNAME NOT IN (
    SELECT oInnerCountry.HASNAME
    FROM ADDRESS oInnerAddress
    INNER JOIN POSTALADDRESS oInnerPostalAddress ON oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID
    INNER JOIN AUTONOMOUSAGENT oInnerAutonomousAgent ON oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID
    INNER JOIN PERSON oInnerPerson ON oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID
    INNER JOIN COUNTRY oInnerCountry ON oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
""";
        return em.createQuery(jpql);
    }
}
```

FILE: fiben199.jpql | JpqlQuery
```text
SELECT oPerson.HASPERSONNAME, oCountry.HASNUMERICCOUNTRYCODE, oCountry.HASNAME
FROM PERSON oPerson
INNER JOIN COUNTRY oCountry ON oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
WHERE oCountry.HASNAME NOT IN (
    SELECT oInnerCountry.HASNAME
    FROM ADDRESS oInnerAddress
    INNER JOIN POSTALADDRESS oInnerPostalAddress ON oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID
    INNER JOIN AUTONOMOUSAGENT oInnerAutonomousAgent ON oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID
    INNER JOIN PERSON oInnerPerson ON oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID
    INNER JOIN COUNTRY oInnerCountry ON oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not determined",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package is Fiben, the namespace of the input, not Shop, because the input has a namespace and the rule says to use it.",
    "Associations are not mapped. Foreign-key columns (ISINDEXTO, POSTALADDRESS, VIRTUALADDRESS, HASCOUNTRY, HASCITIZENSHIP, HASPLACEOFBIRTH) are scalar basic attributes. The source query joins with explicit ON conditions, so JPQL entity joins with ON reproduce its joins without relationship mappings.",
    "Java field and property names keep the input spelling (for example getHASPERSONNAME()). The entity classes keep the input class names, which are also the JPQL entity names.",
    "Primary keys are mapped as primitive long with no @GeneratedValue, because the tables have no identity or sequence.",
    "Nullable BIGINT columns map to Long, nullable NVARCHAR columns map to String, and DATETIME2(6) maps to java.time.LocalDateTime.",
    "The JPQL is written without select-item aliases, because the projection is read by position and JPA does not define select aliases.",
    "fiben199 returns jakarta.persistence.Query, as the projection rule requires, and the caller reads each row as Object[] in the order of the select clause.",
    "The JPQL text is embedded in the Java file as a local text block, and fiben199.jpql holds the same text. The file is named after the method (fiben199.jpql), and the Java class is named Fiben199, after the source file name.",
    "The correlated reference oPerson.HASPERSONNAME inside the ON clause of the NOT IN subquery is assumed to be accepted by Hibernate ORM 7.4.5 HQL. It is not verified, and it is the main risk of this translation.",
    "The NOT IN semantics, including NULL handling, are preserved because the SQL Server engine executes the generated SQL with the same joins and predicates.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "The class is not enhanced, and no persistence.xml or other configuration is written, as the rules require."
  ]
}
```