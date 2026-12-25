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

    public ADDRESS() {
    }

    public long getADDRESSID() {
        return ADDRESSID;
    }

    public void setADDRESSID(long value) {
        this.ADDRESSID = value;
    }

    public Long getISINDEXTO() {
        return ISINDEXTO;
    }

    public void setISINDEXTO(Long value) {
        this.ISINDEXTO = value;
    }

    public Long getPOSTALADDRESS() {
        return POSTALADDRESS;
    }

    public void setPOSTALADDRESS(Long value) {
        this.POSTALADDRESS = value;
    }

    public Long getVIRTUALADDRESS() {
        return VIRTUALADDRESS;
    }

    public void setVIRTUALADDRESS(Long value) {
        this.VIRTUALADDRESS = value;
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

    public AUTONOMOUSAGENT() {
    }

    public long getAUTONOMOUSAGENTID() {
        return AUTONOMOUSAGENTID;
    }

    public void setAUTONOMOUSAGENTID(long value) {
        this.AUTONOMOUSAGENTID = value;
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

    @Column(name = "HASNAME", length = 1024)
    private String HASNAME;

    @Column(name = "HASNUMERICCOUNTRYCODE", length = 1024)
    private String HASNUMERICCOUNTRYCODE;

    public COUNTRY() {
    }

    public long getCOUNTRYID() {
        return COUNTRYID;
    }

    public void setCOUNTRYID(long value) {
        this.COUNTRYID = value;
    }

    public String getHASNAME() {
        return HASNAME;
    }

    public void setHASNAME(String value) {
        this.HASNAME = value;
    }

    public String getHASNUMERICCOUNTRYCODE() {
        return HASNUMERICCOUNTRYCODE;
    }

    public void setHASNUMERICCOUNTRYCODE(String value) {
        this.HASNUMERICCOUNTRYCODE = value;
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

    public void setPERSONID(long value) {
        this.PERSONID = value;
    }

    public Long getHASPLACEOFBIRTH() {
        return HASPLACEOFBIRTH;
    }

    public void setHASPLACEOFBIRTH(Long value) {
        this.HASPLACEOFBIRTH = value;
    }

    public Long getHASCITIZENSHIP() {
        return HASCITIZENSHIP;
    }

    public void setHASCITIZENSHIP(Long value) {
        this.HASCITIZENSHIP = value;
    }

    public String getHASGENDER() {
        return HASGENDER;
    }

    public void setHASGENDER(String value) {
        this.HASGENDER = value;
    }

    public LocalDateTime getHASDATEOFBIRTH() {
        return HASDATEOFBIRTH;
    }

    public void setHASDATEOFBIRTH(LocalDateTime value) {
        this.HASDATEOFBIRTH = value;
    }

    public String getHASPERSONNAME() {
        return HASPERSONNAME;
    }

    public void setHASPERSONNAME(String value) {
        this.HASPERSONNAME = value;
    }

    public String getHASLASTNAME() {
        return HASLASTNAME;
    }

    public void setHASLASTNAME(String value) {
        this.HASLASTNAME = value;
    }

    public String getHASFIRSTNAME() {
        return HASFIRSTNAME;
    }

    public void setHASFIRSTNAME(String value) {
        this.HASFIRSTNAME = value;
    }

    public String getHASMIDDLENAMEORINITIAL() {
        return HASMIDDLENAMEORINITIAL;
    }

    public void setHASMIDDLENAMEORINITIAL(String value) {
        this.HASMIDDLENAMEORINITIAL = value;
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

    public POSTALADDRESS() {
    }

    public long getPOSTALADDRESSID() {
        return POSTALADDRESSID;
    }

    public void setPOSTALADDRESSID(long value) {
        this.POSTALADDRESSID = value;
    }

    public Long getHASCOUNTRY() {
        return HASCOUNTRY;
    }

    public void setHASCOUNTRY(Long value) {
        this.HASCOUNTRY = value;
    }

    public String getHASADDRESSLINE1() {
        return HASADDRESSLINE1;
    }

    public void setHASADDRESSLINE1(String value) {
        this.HASADDRESSLINE1 = value;
    }

    public String getHASADDRESSLINE2() {
        return HASADDRESSLINE2;
    }

    public void setHASADDRESSLINE2(String value) {
        this.HASADDRESSLINE2 = value;
    }

    public String getHASCITY() {
        return HASCITY;
    }

    public void setHASCITY(String value) {
        this.HASCITY = value;
    }

    public String getHASPOSTALCODE() {
        return HASPOSTALCODE;
    }

    public void setHASPOSTALCODE(String value) {
        this.HASPOSTALCODE = value;
    }

    public String getHASSTATE() {
        return HASSTATE;
    }

    public void setHASSTATE(String value) {
        this.HASSTATE = value;
    }
}
```

FILE: Fiben199.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben199 {

    private static final String JPQL = """
            select oPerson.HASPERSONNAME as oPerson_hasPersonName, oCountry.HASNUMERICCOUNTRYCODE as oCountry_hasNumericCountryCode, oCountry.HASNAME as oCountry_hasName
            from PERSON oPerson
            join COUNTRY oCountry on oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
            where oCountry.HASNAME not in (
                select oInnerCountry.HASNAME
                from ADDRESS oInnerAddress
                join POSTALADDRESS oInnerPostalAddress on oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID
                join AUTONOMOUSAGENT oInnerAutonomousAgent on oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID
                join PERSON oInnerPerson on oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID
                join COUNTRY oInnerCountry on oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID
                where oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
            )
            """;

    public static Query fiben199(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: Fiben199.jpql | JpqlQuery
```jpql
select oPerson.HASPERSONNAME as oPerson_hasPersonName, oCountry.HASNUMERICCOUNTRYCODE as oCountry_hasNumericCountryCode, oCountry.HASNAME as oCountry_hasName
from PERSON oPerson
join COUNTRY oCountry on oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
where oCountry.HASNAME not in (
    select oInnerCountry.HASNAME
    from ADDRESS oInnerAddress
    join POSTALADDRESS oInnerPostalAddress on oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID
    join AUTONOMOUSAGENT oInnerAutonomousAgent on oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID
    join PERSON oInnerPerson on oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID
    join COUNTRY oInnerCountry on oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID
    where oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, platform, shell, operating system, current date, general instructions); only the model name was taken from it, for this report."
  ],
  "assumptions": [
    "The namespace Fiben of the input becomes the Java package Fiben, with its spelling kept.",
    "Class and property names keep the upper-case spelling of the input; the accessors are get/set followed by the unchanged property name, and Hibernate uses field access because @Id stands on the field.",
    "Foreign key columns are mapped as plain Long attributes, as in the input, and not as associations; the query joins entities explicitly with ON conditions.",
    "The correlated condition oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME was moved from the ON clause of the last inner join of the subquery to the WHERE clause of the subquery. This is equivalent for inner joins and avoids a reference to an outer query root in a join predicate.",
    "NOT IN was kept as NOT IN, so its three-valued behaviour with NULL names is the same as in the source; duplicate rows are kept as well.",
    "The select alias inside the subquery was dropped because it has no effect.",
    "DATETIME2(6) is mapped to java.time.LocalDateTime.",
    "NVARCHAR columns are mapped as plain String without @Nationalized, because the driver reads them correctly and sends string parameters as Unicode by default.",
    "The query class and the JPQL file are named Fiben199 after the source file, and the method is named fiben199 as in the call description.",
    "The code was not compiled or run."
  ]
}
```