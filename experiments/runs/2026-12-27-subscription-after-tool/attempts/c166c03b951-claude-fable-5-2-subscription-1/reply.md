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
    @Column(name = "ADDRESSID")
    private Long ADDRESSID;

    @Column(name = "ISINDEXTO", nullable = true)
    private Long ISINDEXTO;

    @Column(name = "POSTALADDRESS", nullable = true)
    private Long POSTALADDRESS;

    @Column(name = "VIRTUALADDRESS", nullable = true)
    private Long VIRTUALADDRESS;

    public Long getADDRESSID() {
        return ADDRESSID;
    }

    public void setADDRESSID(Long value) {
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
    @Column(name = "AUTONOMOUSAGENTID")
    private Long AUTONOMOUSAGENTID;

    public Long getAUTONOMOUSAGENTID() {
        return AUTONOMOUSAGENTID;
    }

    public void setAUTONOMOUSAGENTID(Long value) {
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "COUNTRY", schema = "{{schema}}")
public class COUNTRY {

    @Id
    @Column(name = "COUNTRYID")
    private Long COUNTRYID;

    @Column(name = "HASNAME", length = 1024, nullable = true)
    @Nationalized
    private String HASNAME;

    @Column(name = "HASNUMERICCOUNTRYCODE", length = 1024, nullable = true)
    @Nationalized
    private String HASNUMERICCOUNTRYCODE;

    public Long getCOUNTRYID() {
        return COUNTRYID;
    }

    public void setCOUNTRYID(Long value) {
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "PERSON", schema = "{{schema}}")
public class PERSON {

    @Id
    @Column(name = "PERSONID")
    private Long PERSONID;

    @Column(name = "HASPLACEOFBIRTH", nullable = true)
    private Long HASPLACEOFBIRTH;

    @Column(name = "HASCITIZENSHIP", nullable = true)
    private Long HASCITIZENSHIP;

    @Column(name = "HASGENDER", length = 1024, nullable = true)
    @Nationalized
    private String HASGENDER;

    @Column(name = "HASDATEOFBIRTH", secondPrecision = 6, nullable = true)
    private LocalDateTime HASDATEOFBIRTH;

    @Column(name = "HASPERSONNAME", length = 1024, nullable = true)
    @Nationalized
    private String HASPERSONNAME;

    @Column(name = "HASLASTNAME", length = 1024, nullable = true)
    @Nationalized
    private String HASLASTNAME;

    @Column(name = "HASFIRSTNAME", length = 1024, nullable = true)
    @Nationalized
    private String HASFIRSTNAME;

    @Column(name = "HASMIDDLENAMEORINITIAL", length = 1024, nullable = true)
    @Nationalized
    private String HASMIDDLENAMEORINITIAL;

    public Long getPERSONID() {
        return PERSONID;
    }

    public void setPERSONID(Long value) {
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
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "POSTALADDRESS", schema = "{{schema}}")
public class POSTALADDRESS {

    @Id
    @Column(name = "POSTALADDRESSID")
    private Long POSTALADDRESSID;

    @Column(name = "HASCOUNTRY", nullable = true)
    private Long HASCOUNTRY;

    @Column(name = "HASADDRESSLINE1", length = 1024, nullable = true)
    @Nationalized
    private String HASADDRESSLINE1;

    @Column(name = "HASADDRESSLINE2", length = 1024, nullable = true)
    @Nationalized
    private String HASADDRESSLINE2;

    @Column(name = "HASCITY", length = 1024, nullable = true)
    @Nationalized
    private String HASCITY;

    @Column(name = "HASPOSTALCODE", length = 1024, nullable = true)
    @Nationalized
    private String HASPOSTALCODE;

    @Column(name = "HASSTATE", length = 1024, nullable = true)
    @Nationalized
    private String HASSTATE;

    public Long getPOSTALADDRESSID() {
        return POSTALADDRESSID;
    }

    public void setPOSTALADDRESSID(Long value) {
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

FILE: Fiben199Query.java | JavaQuery
```java
package Fiben;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class Fiben199Query {
public static Query fiben199(EntityManager em) {
    return em.createQuery("""
        select oPerson.HASPERSONNAME as oPerson_hasPersonName, oCountry.HASNUMERICCOUNTRYCODE as oCountry_hasNumericCountryCode, oCountry.HASNAME as oCountry_hasName
        from PERSON oPerson
            join COUNTRY oCountry on oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
        where not (oCountry.HASNAME in (select oInnerCountry.HASNAME as oInnerCountry_hasName from ADDRESS oInnerAddress join Fiben.POSTALADDRESS oInnerPostalAddress on oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID join AUTONOMOUSAGENT oInnerAutonomousAgent on oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID join PERSON oInnerPerson on oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID join COUNTRY oInnerCountry on (oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME)))
        """);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select oPerson.HASPERSONNAME as oPerson_hasPersonName, oCountry.HASNUMERICCOUNTRYCODE as oCountry_hasNumericCountryCode, oCountry.HASNAME as oCountry_hasName
from PERSON oPerson
    join COUNTRY oCountry on oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
where not (oCountry.HASNAME in (select oInnerCountry.HASNAME as oInnerCountry_hasName from ADDRESS oInnerAddress join Fiben.POSTALADDRESS oInnerPostalAddress on oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID join AUTONOMOUSAGENT oInnerAutonomousAgent on oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID join PERSON oInnerPerson on oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID join COUNTRY oInnerCountry on (oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID and oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME)))
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (ADDRESS): Table name 'ADDRESS' supplied by the database catalog.",
    "Supplied (ADDRESS): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ADDRESS.ADDRESSID): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.ADDRESSID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.ISINDEXTO): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.ISINDEXTO): Nullability (NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.POSTALADDRESS): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.POSTALADDRESS): Nullability (NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.VIRTUALADDRESS): Database type BigInt supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS.VIRTUALADDRESS): Nullability (NULL) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (ADDRESS): Primary key (ADDRESSID) supplied by the database catalog from '{{schema}}.ADDRESS'.",
    "Supplied (AUTONOMOUSAGENT): Table name 'AUTONOMOUSAGENT' supplied by the database catalog.",
    "Supplied (AUTONOMOUSAGENT): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (AUTONOMOUSAGENT.AUTONOMOUSAGENTID): Database type BigInt supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (AUTONOMOUSAGENT.AUTONOMOUSAGENTID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (AUTONOMOUSAGENT): Primary key (AUTONOMOUSAGENTID) supplied by the database catalog from '{{schema}}.AUTONOMOUSAGENT'.",
    "Supplied (COUNTRY): Table name 'COUNTRY' supplied by the database catalog.",
    "Supplied (COUNTRY): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (COUNTRY.COUNTRYID): Database type BigInt supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.COUNTRYID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNAME): Database type VarChar supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNAME): Length 1024 supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNUMERICCOUNTRYCODE): Database type VarChar supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNUMERICCOUNTRYCODE): Length 1024 supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY.HASNUMERICCOUNTRYCODE): Nullability (NULL) supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (COUNTRY): Primary key (COUNTRYID) supplied by the database catalog from '{{schema}}.COUNTRY'.",
    "Supplied (PERSON): Table name 'PERSON' supplied by the database catalog.",
    "Supplied (PERSON): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (PERSON.PERSONID): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.PERSONID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPLACEOFBIRTH): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPLACEOFBIRTH): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASCITIZENSHIP): Database type BigInt supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASCITIZENSHIP): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASGENDER): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Database type Timestamp supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Precision and scale (6, ) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASDATEOFBIRTH): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASPERSONNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASLASTNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASFIRSTNAME): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Database type VarChar supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Length 1024 supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON.HASMIDDLENAMEORINITIAL): Nullability (NULL) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (PERSON): Primary key (PERSONID) supplied by the database catalog from '{{schema}}.PERSON'.",
    "Supplied (POSTALADDRESS): Table name 'POSTALADDRESS' supplied by the database catalog.",
    "Supplied (POSTALADDRESS): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (POSTALADDRESS.POSTALADDRESSID): Database type BigInt supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.POSTALADDRESSID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCOUNTRY): Database type BigInt supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCOUNTRY): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE1): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE1): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE1): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE2): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE2): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASADDRESSLINE2): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCITY): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCITY): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASCITY): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASPOSTALCODE): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASPOSTALCODE): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASPOSTALCODE): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASSTATE): Database type VarChar supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASSTATE): Length 1024 supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS.HASSTATE): Nullability (NULL) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Supplied (POSTALADDRESS): Primary key (POSTALADDRESSID) supplied by the database catalog from '{{schema}}.POSTALADDRESS'.",
    "Incompleteness (ADDRESS): The catalog states the foreign key FK_ADDRESS_ISINDEXTO_AUTONOMOUSAGENT towards 'AUTONOMOUSAGENT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ADDRESS): The catalog states the foreign key FK_ADDRESS_POSTALADDRESS towards 'POSTALADDRESS', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (PERSON): The catalog states the foreign key FK_AUTONOMOUSAGENT_PERSON towards 'AUTONOMOUSAGENT', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (PERSON): The catalog states the foreign key FK_PERSON_HASCITIZENSHIP_COUNTRY towards 'COUNTRY', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (PERSON): The catalog states the foreign key FK_PERSON_HASPLACEOFBIRTH_COUNTRY towards 'COUNTRY', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (POSTALADDRESS): The catalog states the foreign key FK_POSTALADDRESS_HASCOUNTRY_COUNTRY towards 'COUNTRY', but the entity has no navigation property of that type; the relation is not generated."
  ]
}
```
