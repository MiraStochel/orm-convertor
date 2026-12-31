FILE: ADDRESS.java | JavaEntity
```java
package Shop;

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
package Shop;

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
package Shop;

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

    @Column(name = "HASNAME", length = 1024)
    private String HASNAME;

    @Column(name = "HASNUMERICCOUNTRYCODE", length = 1024)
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
package Shop;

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
package Shop;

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

    @Column(name = "HASADDRESSLINE1", length = 1024)
    private String HASADDRESSLINE1;

    @Column(name = "HASADDRESSLINE2", length = 1024)
    private String HASADDRESSLINE2;

    @Column(name = "HASCITY", length = 1024)
    private String HASCITY;

    @Column(name = "HASPOSTALCODE", length = 1024)
    private String HASPOSTALCODE;

    @Column(name = "HASSTATE", length = 1024)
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben199 {

    public static Query fiben199(EntityManager em) {
        String jpql =
            "SELECT oPerson.HASPERSONNAME, oCountry.HASNUMERICCOUNTRYCODE, oCountry.HASNAME " +
            "FROM PERSON oPerson, COUNTRY oCountry " +
            "WHERE oPerson.HASCITIZENSHIP = oCountry.COUNTRYID " +
            "AND oCountry.HASNAME NOT IN (" +
            "SELECT oInnerCountry.HASNAME " +
            "FROM ADDRESS oInnerAddress, POSTALADDRESS oInnerPostalAddress, " +
            "AUTONOMOUSAGENT oInnerAutonomousAgent, PERSON oInnerPerson, COUNTRY oInnerCountry " +
            "WHERE oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID " +
            "AND oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID " +
            "AND oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID " +
            "AND oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID " +
            "AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME" +
            ")";
        return em.createQuery(jpql);
    }
}
```

FILE: fiben199.jpql | JpqlQuery
```text
SELECT oPerson.HASPERSONNAME, oCountry.HASNUMERICCOUNTRYCODE, oCountry.HASNAME
FROM PERSON oPerson, COUNTRY oCountry
WHERE oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
AND oCountry.HASNAME NOT IN (
SELECT oInnerCountry.HASNAME
FROM ADDRESS oInnerAddress, POSTALADDRESS oInnerPostalAddress, AUTONOMOUSAGENT oInnerAutonomousAgent, PERSON oInnerPerson, COUNTRY oInnerCountry
WHERE oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID
AND oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID
AND oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID
AND oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID
AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (exact model version not specified by this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Used package Shop as explicitly specified in the output requirements, despite the input C# namespace being Fiben.",
    "Mapped foreign-key columns as scalar fields rather than JPA associations, matching the input data classes and preserving the SQL joins through JPQL path comparisons.",
    "Represented DATETIME2(6) as java.time.LocalDateTime and BIGINT columns as long when non-nullable and Long when nullable.",
    "Used the literal schema placeholder {{schema}} in every @Table annotation as required.",
    "Named the query class Fiben199 and its static method fiben199, following the input query file name and the query name given by the caller.",
    "Used comma-separated JPQL roots with equality predicates as equivalent translations of the input INNER JOIN ... ON clauses."
  ]
}
```