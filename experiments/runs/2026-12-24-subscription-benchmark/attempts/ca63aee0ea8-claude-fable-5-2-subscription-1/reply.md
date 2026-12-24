FILE: ADDRESS.java | JavaEntity
```java
package Fiben;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ADDRESS")
@Table(name = "ADDRESS", schema = "{{schema}}")
public class ADDRESS {

    @Id
    @Column(name = "ADDRESSID", nullable = false)
    private Long ADDRESSID;

    @Column(name = "ISINDEXTO")
    private Long ISINDEXTO;

    @Column(name = "POSTALADDRESS")
    private Long POSTALADDRESS;

    @Column(name = "VIRTUALADDRESS")
    private Long VIRTUALADDRESS;

    public ADDRESS() {
    }

    public Long getADDRESSID() {
        return ADDRESSID;
    }

    public void setADDRESSID(Long ADDRESSID) {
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

@Entity(name = "AUTONOMOUSAGENT")
@Table(name = "AUTONOMOUSAGENT", schema = "{{schema}}")
public class AUTONOMOUSAGENT {

    @Id
    @Column(name = "AUTONOMOUSAGENTID", nullable = false)
    private Long AUTONOMOUSAGENTID;

    public AUTONOMOUSAGENT() {
    }

    public Long getAUTONOMOUSAGENTID() {
        return AUTONOMOUSAGENTID;
    }

    public void setAUTONOMOUSAGENTID(Long AUTONOMOUSAGENTID) {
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

@Entity(name = "COUNTRY")
@Table(name = "COUNTRY", schema = "{{schema}}")
public class COUNTRY {

    @Id
    @Column(name = "COUNTRYID", nullable = false)
    private Long COUNTRYID;

    @Column(name = "HASNAME", length = 1024)
    private String HASNAME;

    @Column(name = "HASNUMERICCOUNTRYCODE", length = 1024)
    private String HASNUMERICCOUNTRYCODE;

    public COUNTRY() {
    }

    public Long getCOUNTRYID() {
        return COUNTRYID;
    }

    public void setCOUNTRYID(Long COUNTRYID) {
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity(name = "PERSON")
@Table(name = "PERSON", schema = "{{schema}}")
public class PERSON {

    @Id
    @Column(name = "PERSONID", nullable = false)
    private Long PERSONID;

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

    public Long getPERSONID() {
        return PERSONID;
    }

    public void setPERSONID(Long PERSONID) {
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

@Entity(name = "POSTALADDRESS")
@Table(name = "POSTALADDRESS", schema = "{{schema}}")
public class POSTALADDRESS {

    @Id
    @Column(name = "POSTALADDRESSID", nullable = false)
    private Long POSTALADDRESSID;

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

    public Long getPOSTALADDRESSID() {
        return POSTALADDRESSID;
    }

    public void setPOSTALADDRESSID(Long POSTALADDRESSID) {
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

    public static final String JPQL =
        "select oPerson.HASPERSONNAME as oPerson_hasPersonName, "
        + "oCountry.HASNUMERICCOUNTRYCODE as oCountry_hasNumericCountryCode, "
        + "oCountry.HASNAME as oCountry_hasName "
        + "from PERSON oPerson "
        + "inner join COUNTRY oCountry on oPerson.HASCITIZENSHIP = oCountry.COUNTRYID "
        + "where oCountry.HASNAME not in ("
        + "select oInnerCountry.HASNAME "
        + "from ADDRESS oInnerAddress "
        + "inner join POSTALADDRESS oInnerPostalAddress on oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID "
        + "inner join AUTONOMOUSAGENT oInnerAutonomousAgent on oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID "
        + "inner join PERSON oInnerPerson on oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID "
        + "inner join COUNTRY oInnerCountry on oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID "
        + "where oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME"
        + ")";

    public static Query fiben199(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: Fiben199.jpql | JpqlQuery
```
select oPerson.HASPERSONNAME as oPerson_hasPersonName, oCountry.HASNUMERICCOUNTRYCODE as oCountry_hasNumericCountryCode, oCountry.HASNAME as oCountry_hasName from PERSON oPerson inner join COUNTRY oCountry on oPerson.HASCITIZENSHIP = oCountry.COUNTRYID where oCountry.HASNAME not in (select oInnerCountry.HASNAME from ADDRESS oInnerAddress inner join POSTALADDRESS oInnerPostalAddress on oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID inner join AUTONOMOUSAGENT oInnerAutonomousAgent on oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID inner join PERSON oInnerPerson on oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID inner join COUNTRY oInnerCountry on oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID where oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a note carrying the user's account email address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported here."
  ],
  "assumptions": [
    "The package is `Fiben`, the namespace of the input, not the example `Shop` given in the task text.",
    "The query class is `Fiben199` (named after the input file Fiben199.sql) in Fiben199.java, its public static method is `fiben199(EntityManager em)` (the name the caller uses), and the JPQL file is Fiben199.jpql.",
    "The entities keep the scalar foreign-key columns as plain `Long` properties, as the Dapper classes do, with no association mappings; the query joins them with HQL entity joins (`join Entity alias on ...`).",
    "Field access is used (annotations on fields); field and accessor names keep the upper-case spelling of the input (e.g. `getPERSONID`/`setPERSONID`), and every column name is given explicitly in `@Column`.",
    "C# `long`/`long?` are mapped to `java.lang.Long`, `string?` to `String`, and `DateTime?` on DATETIME2(6) to `java.time.LocalDateTime`.",
    "The correlation predicate `oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME`, which the source writes in the ON clause of the last inner join of the subquery, is moved to the WHERE clause of the subquery; with inner joins only, this is semantically identical and avoids referencing an outer alias inside a join predicate.",
    "The column alias of the subquery select item (`oInnerCountry_hasName`) is dropped because it has no effect on the result.",
    "`NOT IN (subquery)` is kept as HQL `not in (subquery)`, which Hibernate renders as SQL `NOT IN`, so the NULL semantics of the source are preserved.",
    "The query returns a projection, so the method returns `jakarta.persistence.Query` created with `em.createQuery(jpql)`; each row comes back as `Object[]` in the order oPerson_hasPersonName, oCountry_hasNumericCountryCode, oCountry_hasName.",
    "No native SQL is used, so there is no SqlQuery file.",
    "Nothing was compiled or run; the translation is untested."
  ]
}
```