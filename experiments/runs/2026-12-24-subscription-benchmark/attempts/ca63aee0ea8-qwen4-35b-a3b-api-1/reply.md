FILE: ADDRESS.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.ADDRESS")
public class ADDRESS {

    @Id
    @Column(name = "ADDRESSID")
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
@Table(name = "{{schema}}.AUTONOMOUSAGENT")
public class AUTONOMOUSAGENT {

    @Id
    @Column(name = "AUTONOMOUSAGENTID")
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
@Table(name = "{{schema}}.COUNTRY")
public class COUNTRY {

    @Id
    @Column(name = "COUNTRYID")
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "{{schema}}.PERSON")
public class PERSON {

    @Id
    @Column(name = "PERSONID")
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.POSTALADDRESS")
public class POSTALADDRESS {

    @Id
    @Column(name = "POSTALADDRESSID")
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class Fiben199 {

    private static final String SQL = """
            SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName,
                   oCountry.HASNUMERICCOUNTRYCODE AS oCountry_hasNumericCountryCode,
                   oCountry.HASNAME AS oCountry_hasName
            FROM {{schema}}.PERSON oPerson
            INNER JOIN {{schema}}.COUNTRY oCountry ON oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
            WHERE oCountry.HASNAME NOT IN (
                SELECT oInnerCountry.HASNAME
                FROM {{schema}}.ADDRESS oInnerAddress
                INNER JOIN {{schema}}.POSTALADDRESS oInnerPostalAddress ON oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID
                INNER JOIN {{schema}}.AUTONOMOUSAGENT oInnerAutonomousAgent ON oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID
                INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID
                INNER JOIN {{schema}}.COUNTRY oInnerCountry ON oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID
                    AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
            )
            """;

    public static Query fiben199(EntityManager em) {
        Query query = em.createNativeQuery(SQL);
        return query;
    }
}
```

FILE: Fiben199.sql | SqlQuery

```sql
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName,
       oCountry.HASNUMERICCOUNTRYCODE AS oCountry_hasNumericCountryCode,
       oCountry.HASNAME AS oCountry_hasName
FROM {{schema}}.PERSON oPerson
INNER JOIN {{schema}}.COUNTRY oCountry ON oPerson.HASCITIZENSHIP = oCountry.COUNTRYID
WHERE oCountry.HASNAME NOT IN (
    SELECT oInnerCountry.HASNAME
    FROM {{schema}}.ADDRESS oInnerAddress
    INNER JOIN {{schema}}.POSTALADDRESS oInnerPostalAddress ON oInnerAddress.POSTALADDRESS = oInnerPostalAddress.POSTALADDRESSID
    INNER JOIN {{schema}}.AUTONOMOUSAGENT oInnerAutonomousAgent ON oInnerAddress.ISINDEXTO = oInnerAutonomousAgent.AUTONOMOUSAGENTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerAutonomousAgent.AUTONOMOUSAGENTID = oInnerPerson.PERSONID
    INNER JOIN {{schema}}.COUNTRY oInnerCountry ON oInnerPostalAddress.HASCOUNTRY = oInnerCountry.COUNTRYID
        AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
```

REPORT:

```json
{
  "model": "Qwen3.7-Max",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the instruction states the literal package 'package Shop;' for all classes, while also saying it should be the input's namespace; the input namespace is 'Fiben'. I used 'package Shop;' everywhere (entities and query) so that all files are consistent and compile together.",
    "The query is written as native SQL (em.createNativeQuery) instead of JPQL, so there is no Fiben199.jpql file: Fiben199.sql holds the statement. Reason: the T-SQL 'NOT IN' uses three-valued logic (if the correlated subquery yields any NULL oInnerCountry.HASNAME the row is filtered out), and a JPQL 'NOT IN' could be rendered by Hibernate as an anti-join / 'NOT EXISTS' or otherwise lose that NULL behaviour; the subquery also correlates the outer alias oPerson inside a join ON condition. Native SQL reproduces the source rows exactly.",
    "The method name is 'fiben199' as given in 'How the query is called'; the class is named after its file, 'Fiben199'. The source query has no parameters, so the method takes only the EntityManager.",
    "The projection is returned as an untyped Query so that each row comes back as an Object[] of the three selected fields in the order HASPERSONNAME, HASNUMERICCOUNTRYCODE, HASNAME; the query is created but not executed.",
    "'{{schema}}' is written directly in every @Table(name = ...) and in the SQL text, unquoted. Column names are given explicitly with @Column(name = ...); since SQL Server is case-insensitive here and the names contain no lower-to-upper transition, the default physical naming strategy leaves both the schema-qualified table names and the column names unchanged.",
    "Type mapping: BIGINT NOT NULL primary keys and identity-like columns are mapped as primitive 'long'; nullable BIGINT columns as 'Long'; NVARCHAR(1024) as 'String' (no length restriction, since the tables are created and kept by the database); DATETIME2(6) as 'java.time.LocalDateTime'.",
    "No relationships, fetch types, converters or lifecycle callbacks were added: the input classes carry only scalar properties, so no associations are mapped and the entity names used by Hibernate are the simple class names (ADDRESS, AUTONOMOUSAGENT, COUNTRY, PERSON, POSTALADDRESS).",
    "The classes are plain POJOs with a public no-arg constructor, private fields annotated with @Id/@Column (field access) plus one getter and one setter per field, and they work unenhanced."
  ]
}
```