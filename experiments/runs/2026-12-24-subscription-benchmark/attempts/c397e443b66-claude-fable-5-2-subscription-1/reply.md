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
<?xml version="1.0" encoding="UTF-8"?>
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context block holding the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform and OS, shell, model name and ID, current date); only the model name and ID were used, for the 'model' field of this report, and the rest was ignored."
  ],
  "assumptions": [
    "The package of all Java files is 'Fiben', the namespace of the input, in place of the example package 'Shop'.",
    "The mapper interface is named 'Fiben199Mapper' (namespace 'Fiben.Fiben199Mapper') and its single method is 'fiben199', after the query file Fiben199.sql and the query name the caller uses.",
    "The query has no parameters, so the method takes no argument and no @Param import is needed.",
    "The method returns List<Map<String, Object>>; with resultType=\"map\" the keys are the column labels exactly as the SQL aliases write them (oPerson_hasPersonName, oCountry_hasNumericCountryCode, oCountry_hasName).",
    "With the default callSettersOnNulls=false, a column whose value is NULL has no key in the row map, so the caller reads it as null; a row whose three columns are all NULL would be returned as a null element (returnInstanceForEmptyRow=false).",
    "The SQL text is kept as in the source, including the unbracketed '{{schema}}.TABLE' spelling and the correlated NOT IN subquery, so the NULL semantics of NOT IN are unchanged.",
    "Entity properties keep the upper-case names of the input; the accessors are get/set followed by the unchanged name (e.g. getADDRESSID).",
    "Non-nullable C# long maps to Java long, long? to java.lang.Long, string? to java.lang.String, DateTime? (DATETIME2(6)) to java.time.LocalDateTime.",
    "The entity classes are not referenced by the single projection query; they are translated because every input file must be translated.",
    "The mapper document declares the MyBatis 3 mapper DTD with the https system id, which MyBatis resolves from its own jar without network access."
  ]
}
```