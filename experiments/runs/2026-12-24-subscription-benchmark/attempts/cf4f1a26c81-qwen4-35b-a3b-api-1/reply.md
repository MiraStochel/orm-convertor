FILE: FINANCIALSERVICEACCOUNT.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class FINANCIALSERVICEACCOUNT
{
    private long FINANCIALSERVICEACCOUNTID;

    private Long ISOWNEDBY;

    private Long ISMANAGEDBY;

    private Integer HASACCOUNTNUMBER;

    private LocalDateTime HASSTARTDATE;

    public long getFINANCIALSERVICEACCOUNTID()
    {
        return FINANCIALSERVICEACCOUNTID;
    }

    public void setFINANCIALSERVICEACCOUNTID(long FINANCIALSERVICEACCOUNTID)
    {
        this.FINANCIALSERVICEACCOUNTID = FINANCIALSERVICEACCOUNTID;
    }

    public Long getISOWNEDBY()
    {
        return ISOWNEDBY;
    }

    public void setISOWNEDBY(Long ISOWNEDBY)
    {
        this.ISOWNEDBY = ISOWNEDBY;
    }

    public Long getISMANAGEDBY()
    {
        return ISMANAGEDBY;
    }

    public void setISMANAGEDBY(Long ISMANAGEDBY)
    {
        this.ISMANAGEDBY = ISMANAGEDBY;
    }

    public Integer getHASACCOUNTNUMBER()
    {
        return HASACCOUNTNUMBER;
    }

    public void setHASACCOUNTNUMBER(Integer HASACCOUNTNUMBER)
    {
        this.HASACCOUNTNUMBER = HASACCOUNTNUMBER;
    }

    public LocalDateTime getHASSTARTDATE()
    {
        return HASSTARTDATE;
    }

    public void setHASSTARTDATE(LocalDateTime HASSTARTDATE)
    {
        this.HASSTARTDATE = HASSTARTDATE;
    }
}
```

FILE: HOLDING.java | JavaEntity
```java
package Shop;

public class HOLDING
{
    private long HOLDINGID;

    private Long ISHELDBY;

    private Long REFERSTO;

    private String HASDESCRIPTION;

    private Double HASCOUNT;

    public long getHOLDINGID()
    {
        return HOLDINGID;
    }

    public void setHOLDINGID(long HOLDINGID)
    {
        this.HOLDINGID = HOLDINGID;
    }

    public Long getISHELDBY()
    {
        return ISHELDBY;
    }

    public void setISHELDBY(Long ISHELDBY)
    {
        this.ISHELDBY = ISHELDBY;
    }

    public Long getREFERSTO()
    {
        return REFERSTO;
    }

    public void setREFERSTO(Long REFERSTO)
    {
        this.REFERSTO = REFERSTO;
    }

    public String getHASDESCRIPTION()
    {
        return HASDESCRIPTION;
    }

    public void setHASDESCRIPTION(String HASDESCRIPTION)
    {
        this.HASDESCRIPTION = HASDESCRIPTION;
    }

    public Double getHASCOUNT()
    {
        return HASCOUNT;
    }

    public void setHASCOUNT(Double HASCOUNT)
    {
        this.HASCOUNT = HASCOUNT;
    }
}
```

FILE: LISTEDSECURITY.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class LISTEDSECURITY
{
    private long LISTEDSECURITYID;

    private Long HASLASTTRADEDVALUE;

    private LocalDateTime HASLISTINGDATE;

    private String HASTICKERSYMBOL;

    private String HASLEGALNAME;

    public long getLISTEDSECURITYID()
    {
        return LISTEDSECURITYID;
    }

    public void setLISTEDSECURITYID(long LISTEDSECURITYID)
    {
        this.LISTEDSECURITYID = LISTEDSECURITYID;
    }

    public Long getHASLASTTRADEDVALUE()
    {
        return HASLASTTRADEDVALUE;
    }

    public void setHASLASTTRADEDVALUE(Long HASLASTTRADEDVALUE)
    {
        this.HASLASTTRADEDVALUE = HASLASTTRADEDVALUE;
    }

    public LocalDateTime getHASLISTINGDATE()
    {
        return HASLISTINGDATE;
    }

    public void setHASLISTINGDATE(LocalDateTime HASLISTINGDATE)
    {
        this.HASLISTINGDATE = HASLISTINGDATE;
    }

    public String getHASTICKERSYMBOL()
    {
        return HASTICKERSYMBOL;
    }

    public void setHASTICKERSYMBOL(String HASTICKERSYMBOL)
    {
        this.HASTICKERSYMBOL = HASTICKERSYMBOL;
    }

    public String getHASLEGALNAME()
    {
        return HASLEGALNAME;
    }

    public void setHASLEGALNAME(String HASLEGALNAME)
    {
        this.HASLEGALNAME = HASLEGALNAME;
    }
}
```

FILE: PERSON.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PERSON
{
    private long PERSONID;

    private Long HASPLACEOFBIRTH;

    private Long HASCITIZENSHIP;

    private String HASGENDER;

    private LocalDateTime HASDATEOFBIRTH;

    private String HASPERSONNAME;

    private String HASLASTNAME;

    private String HASFIRSTNAME;

    private String HASMIDDLENAMEORINITIAL;

    public long getPERSONID()
    {
        return PERSONID;
    }

    public void setPERSONID(long PERSONID)
    {
        this.PERSONID = PERSONID;
    }

    public Long getHASPLACEOFBIRTH()
    {
        return HASPLACEOFBIRTH;
    }

    public void setHASPLACEOFBIRTH(Long HASPLACEOFBIRTH)
    {
        this.HASPLACEOFBIRTH = HASPLACEOFBIRTH;
    }

    public Long getHASCITIZENSHIP()
    {
        return HASCITIZENSHIP;
    }

    public void setHASCITIZENSHIP(Long HASCITIZENSHIP)
    {
        this.HASCITIZENSHIP = HASCITIZENSHIP;
    }

    public String getHASGENDER()
    {
        return HASGENDER;
    }

    public void setHASGENDER(String HASGENDER)
    {
        this.HASGENDER = HASGENDER;
    }

    public LocalDateTime getHASDATEOFBIRTH()
    {
        return HASDATEOFBIRTH;
    }

    public void setHASDATEOFBIRTH(LocalDateTime HASDATEOFBIRTH)
    {
        this.HASDATEOFBIRTH = HASDATEOFBIRTH;
    }

    public String getHASPERSONNAME()
    {
        return HASPERSONNAME;
    }

    public void setHASPERSONNAME(String HASPERSONNAME)
    {
        this.HASPERSONNAME = HASPERSONNAME;
    }

    public String getHASLASTNAME()
    {
        return HASLASTNAME;
    }

    public void setHASLASTNAME(String HASLASTNAME)
    {
        this.HASLASTNAME = HASLASTNAME;
    }

    public String getHASFIRSTNAME()
    {
        return HASFIRSTNAME;
    }

    public void setHASFIRSTNAME(String HASFIRSTNAME)
    {
        this.HASFIRSTNAME = HASFIRSTNAME;
    }

    public String getHASMIDDLENAMEORINITIAL()
    {
        return HASMIDDLENAMEORINITIAL;
    }

    public void setHASMIDDLENAMEORINITIAL(String HASMIDDLENAMEORINITIAL)
    {
        this.HASMIDDLENAMEORINITIAL = HASMIDDLENAMEORINITIAL;
    }
}
```

FILE: Fiben211Mapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
  "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben211Mapper">

  <select id="fiben211" resultType="map">
SELECT SUM(oHolding.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.HOLDING oHolding
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISMANAGEDBY=oPerson.PERSONID
WHERE oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
GROUP BY oPerson.HASPERSONNAME
HAVING SUM(oHolding.HASCOUNT) > (
    SELECT SUM(oInnerHolding.HASCOUNT)
    FROM {{schema}}.HOLDING oInnerHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerHolding.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerHolding.ISHELDBY=innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISMANAGEDBY=oInnerPerson.PERSONID
    WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'MSFT'
      AND oPerson.HASPERSONNAME = oInnerPerson.HASPERSONNAME
)
  </select>

</mapper>
```

FILE: Fiben211Mapper.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben211Mapper
{
    List<Map<String, Object>> fiben211();
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package Shop replaces the input namespace Fiben everywhere; class, property and query names are kept unchanged.",
    "The single query is exposed as method id 'fiben211' (the name the caller uses), in mapper interface and document named Fiben211Mapper (namespace Shop.Fiben211Mapper), files Fiben211Mapper.java and Fiben211Mapper.xml; the input gives no mapper type name, only the SQL file Fiben211.sql.",
    "The method takes no argument because the source query has no parameters; the two string literals of the source query stay inline in the SQL text instead of becoming #{} parameters.",
    "resultType=\"map\" is used for the projection, so the row keys are the column labels AggResult1 and oPerson_hasPersonName exactly as the driver returns them; with mapUnderscoreToCamelCase=false MyBatis does not alter those keys.",
    "C# to Java type mapping: long -> long (columns are NOT NULL), long? -> Long, int? -> Integer, double? -> Double, string? -> String, DateTime? -> java.time.LocalDateTime for DATETIME2(6); nullable members are boxed so that NULL is representable.",
    "Every table reference keeps the {{schema}} placeholder verbatim; the T-SQL text (joins, aliases, GROUP BY, HAVING with the correlated subquery) is copied unchanged so the same rows are returned.",
    "No result map and no entity resultType were written, because the only query of the input returns a projection; the four entity classes are translated as plain classes for completeness.",
    "The mapper document declares the standard MyBatis 3 mapper DOCTYPE; MyBatis resolves it from its own jar, so no network access is needed and nothing is created, altered or dropped."
  ]
}
```