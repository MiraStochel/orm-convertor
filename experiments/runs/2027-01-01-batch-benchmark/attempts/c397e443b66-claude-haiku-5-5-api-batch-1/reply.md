FILE: ADDRESS.java | JavaEntity
```java
package Fiben;

public class ADDRESS {
    private long ADDRESSID;
    private Long ISINDEXTO;
    private Long POSTALADDRESS;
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

public class AUTONOMOUSAGENT {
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

public class COUNTRY {
    private long COUNTRYID;
    private String HASNAME;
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

public class PERSON {
    private long PERSONID;
    private Long HASPLACEOFBIRTH;
    private Long HASCITIZENSHIP;
    private String HASGENDER;
    private LocalDateTime HASDATEOFBIRTH;
    private String HASPERSONNAME;
    private String HASLASTNAME;
    private String HASFIRSTNAME;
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

public class POSTALADDRESS {
    private long POSTALADDRESSID;
    private Long HASCOUNTRY;
    private String HASADDRESSLINE1;
    private String HASADDRESSLINE2;
    private String HASCITY;
    private String HASPOSTALCODE;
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

FILE: Fiben199.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben199">
  <select id="fiben199" resultType="map">
SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oCountry.HASNUMERICCOUNTRYCODE AS oCountry_hasNumericCountryCode, oCountry.HASNAME AS oCountry_hasName
FROM {{schema}}.PERSON oPerson
INNER JOIN {{schema}}.COUNTRY oCountry ON oPerson.HASCITIZENSHIP=oCountry.COUNTRYID
WHERE oCountry.HASNAME NOT IN (
    SELECT oInnerCountry.HASNAME AS oInnerCountry_hasName
    FROM {{schema}}.ADDRESS oInnerAddress
    INNER JOIN {{schema}}.POSTALADDRESS oInnerPostalAddress ON oInnerAddress.POSTALADDRESS=oInnerPostalAddress.POSTALADDRESSID
    INNER JOIN {{schema}}.AUTONOMOUSAGENT oInnerAutonomousAgent ON oInnerAddress.ISINDEXTO=oInnerAutonomousAgent.AUTONOMOUSAGENTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerAutonomousAgent.AUTONOMOUSAGENTID=oInnerPerson.PERSONID
    INNER JOIN {{schema}}.COUNTRY oInnerCountry ON oInnerPostalAddress.HASCOUNTRY=oInnerCountry.COUNTRYID
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
  </select>
</mapper>
```

FILE: Fiben199.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben199 {
    List<Map<String, Object>> fiben199();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Fiben, the namespace of the input, not the Shop example in the rules, because the rules say to use the input's namespace where it has one.",
    "The five C# classes map to five Java classes with the same names and property names; nullable value types map to boxed Long, non-nullable long stays primitive long, nullable strings map to String.",
    "DATETIME2(6) (PERSON.HASDATEOFBIRTH, DateTime?) maps to java.time.LocalDateTime; the entity is not used by the only query.",
    "The only query, Fiben199.sql, is translated with its T-SQL kept as written; {{schema}} is written as the schema qualifier of every table, unbracketed as in the input.",
    "The query has no parameters, so the interface method takes no arguments and returns List<Map<String, Object>>, matching resultType=\"map\"; the map keys are the column aliases oPerson_hasPersonName, oCountry_hasNumericCountryCode and oCountry_hasName.",
    "The semantics of the source are kept exactly: NOT IN over a subquery returning nullable HASNAME keeps its SQL NULL behaviour, the correlated predicate in the subquery's last ON clause is kept, and no ORDER BY is added since row order is not compared.",
    "The XML escapes are unnecessary because the SQL text contains no <, > or & characters; the mapper declares the MyBatis 3.0 mapper DTD by its public identifier so that validation resolves it from the MyBatis jar.",
    "The mapper namespace is Fiben.Fiben199 and the interface is Fiben.Fiben199, so the names agree; the XML and interface files are both named after the mapper, Fiben199."
  ]
}
```