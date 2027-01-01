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
                select oPerson.HASPERSONNAME as oPerson_hasPersonName, oCountry.HASNUMERICCOUNTRYCODE as oCountry_hasNumericCountryCode, oCountry.HASNAME as oCountry_hasName
                from PERSON oPerson
                inner join COUNTRY oCountry on oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
                where oCountry.HASNAME not in (
                    select oInnerCountry.HASNAME
                    from ADDRESS oInnerAddress
                    inner join POSTALADDRESS oInnerPostalAddress on oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID
                    inner join AUTONOMOUSAGENT oInnerAutonomousAgent on oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID
                    inner join PERSON oInnerPerson on oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID
                    inner join COUNTRY oInnerCountry on oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID
                        and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
                )
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: fiben199.jpql | JpqlQuery
```jpql
select oPerson.HASPERSONNAME as oPerson_hasPersonName, oCountry.HASNUMERICCOUNTRYCODE as oCountry_hasNumericCountryCode, oCountry.HASNAME as oCountry_hasName
from PERSON oPerson
inner join COUNTRY oCountry on oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
where oCountry.HASNAME not in (
    select oInnerCountry.HASNAME
    from ADDRESS oInnerAddress
    inner join POSTALADDRESS oInnerPostalAddress on oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID
    inner join AUTONOMOUSAGENT oInnerAutonomousAgent on oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID
    inner join PERSON oInnerPerson on oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID
    inner join COUNTRY oInnerCountry on oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID
        and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me with certainty)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input files.",
    "Each input class maps to one entity with the same name, mapped to the table of the same name in schema {{schema}}; the entity name in JPQL is the unqualified class name.",
    "Every table has a single primary key, mapped with @Id and no @GeneratedValue, since the input assigns ids and the schema has no identity columns.",
    "Non-null BIGINT columns are mapped as primitive long; nullable BIGINT columns as Long; nullable NVARCHAR(1024) columns as String with length 1024; DATETIME2(6) as LocalDateTime.",
    "Foreign-key columns are mapped as plain scalar columns, not as associations, because the query only reads scalar columns and the input declares no associations.",
    "The query is translated to JPQL with entity joins (join Entity alias on condition), since no associations are mapped; the join and subquery structure is kept one to one with the SQL.",
    "The NOT IN subquery is kept as NOT IN, so its NULL semantics are the same as in the SQL source.",
    "The select-clause aliases are kept with 'as'; the alias in the subquery select list is dropped because a subquery in an IN predicate needs a single unaliased expression.",
    "The query class is Fiben199 in file Fiben199.java with method fiben199(EntityManager em) returning Query; the JPQL text is embedded in the Java file as a text block and also provided as fiben199.jpql, with identical content.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "String columns are mapped without @JdbcTypeCode(NVARCHAR); this affects only how String parameters are bound, and the query has no parameters, so read results are unaffected.",
    "Column and table names are used exactly as written in the database; no naming strategy or quoting is configured."
  ]
}
```