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

FILE: Fiben199Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Fiben.Fiben199Mapper">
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

FILE: Fiben199Mapper.java | JavaQuery
```java
package Fiben;

import java.util.List;
import java.util.Map;

public interface Fiben199Mapper {
    List<Map<String, Object>> fiben199();
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, operating system, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "The package is Fiben, the namespace of the input classes.",
    "The query Fiben199.sql becomes the mapper Fiben199Mapper with the method fiben199, the name given in the section on how the query is called.",
    "Non-nullable long becomes the primitive long, long? becomes Long, string? becomes String and DateTime? becomes java.time.LocalDateTime.",
    "The SQL text is kept unchanged, because it is already T-SQL and names the schema placeholder on every table.",
    "With callSettersOnNulls = false, a NULL column has no key in the row map; the caller is assumed to read it with Map.get, which returns null.",
    "With returnInstanceForEmptyRow = false, a row whose three columns are all NULL is returned by MyBatis as a null element of the list, so the row count is kept; the caller is assumed to treat such an element as a row of NULLs.",
    "The code was not compiled or run."
  ]
}
```