FILE: FINANCIALSERVICEACCOUNT.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class FINANCIALSERVICEACCOUNT {
    private long FINANCIALSERVICEACCOUNTID;
    private Long ISOWNEDBY;
    private Long ISMANAGEDBY;
    private Integer HASACCOUNTNUMBER;
    private LocalDateTime HASSTARTDATE;

    public long getFINANCIALSERVICEACCOUNTID() { return FINANCIALSERVICEACCOUNTID; }
    public void setFINANCIALSERVICEACCOUNTID(long value) { this.FINANCIALSERVICEACCOUNTID = value; }

    public Long getISOWNEDBY() { return ISOWNEDBY; }
    public void setISOWNEDBY(Long value) { this.ISOWNEDBY = value; }

    public Long getISMANAGEDBY() { return ISMANAGEDBY; }
    public void setISMANAGEDBY(Long value) { this.ISMANAGEDBY = value; }

    public Integer getHASACCOUNTNUMBER() { return HASACCOUNTNUMBER; }
    public void setHASACCOUNTNUMBER(Integer value) { this.HASACCOUNTNUMBER = value; }

    public LocalDateTime getHASSTARTDATE() { return HASSTARTDATE; }
    public void setHASSTARTDATE(LocalDateTime value) { this.HASSTARTDATE = value; }
}
```

FILE: HOLDING.java | JavaEntity
```java
package Shop;

public class HOLDING {
    private long HOLDINGID;
    private Long ISHELDBY;
    private Long REFERSTO;
    private String HASDESCRIPTION;
    private Double HASCOUNT;

    public long getHOLDINGID() { return HOLDINGID; }
    public void setHOLDINGID(long value) { this.HOLDINGID = value; }

    public Long getISHELDBY() { return ISHELDBY; }
    public void setISHELDBY(Long value) { this.ISHELDBY = value; }

    public Long getREFERSTO() { return REFERSTO; }
    public void setREFERSTO(Long value) { this.REFERSTO = value; }

    public String getHASDESCRIPTION() { return HASDESCRIPTION; }
    public void setHASDESCRIPTION(String value) { this.HASDESCRIPTION = value; }

    public Double getHASCOUNT() { return HASCOUNT; }
    public void setHASCOUNT(Double value) { this.HASCOUNT = value; }
}
```

FILE: LISTEDSECURITY.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class LISTEDSECURITY {
    private long LISTEDSECURITYID;
    private Long HASLASTTRADEDVALUE;
    private LocalDateTime HASLISTINGDATE;
    private String HASTICKERSYMBOL;
    private String HASLEGALNAME;

    public long getLISTEDSECURITYID() { return LISTEDSECURITYID; }
    public void setLISTEDSECURITYID(long value) { this.LISTEDSECURITYID = value; }

    public Long getHASLASTTRADEDVALUE() { return HASLASTTRADEDVALUE; }
    public void setHASLASTTRADEDVALUE(Long value) { this.HASLASTTRADEDVALUE = value; }

    public LocalDateTime getHASLISTINGDATE() { return HASLISTINGDATE; }
    public void setHASLISTINGDATE(LocalDateTime value) { this.HASLISTINGDATE = value; }

    public String getHASTICKERSYMBOL() { return HASTICKERSYMBOL; }
    public void setHASTICKERSYMBOL(String value) { this.HASTICKERSYMBOL = value; }

    public String getHASLEGALNAME() { return HASLEGALNAME; }
    public void setHASLEGALNAME(String value) { this.HASLEGALNAME = value; }
}
```

FILE: PERSON.java | JavaEntity
```java
package Shop;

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

    public long getPERSONID() { return PERSONID; }
    public void setPERSONID(long value) { this.PERSONID = value; }

    public Long getHASPLACEOFBIRTH() { return HASPLACEOFBIRTH; }
    public void setHASPLACEOFBIRTH(Long value) { this.HASPLACEOFBIRTH = value; }

    public Long getHASCITIZENSHIP() { return HASCITIZENSHIP; }
    public void setHASCITIZENSHIP(Long value) { this.HASCITIZENSHIP = value; }

    public String getHASGENDER() { return HASGENDER; }
    public void setHASGENDER(String value) { this.HASGENDER = value; }

    public LocalDateTime getHASDATEOFBIRTH() { return HASDATEOFBIRTH; }
    public void setHASDATEOFBIRTH(LocalDateTime value) { this.HASDATEOFBIRTH = value; }

    public String getHASPERSONNAME() { return HASPERSONNAME; }
    public void setHASPERSONNAME(String value) { this.HASPERSONNAME = value; }

    public String getHASLASTNAME() { return HASLASTNAME; }
    public void setHASLASTNAME(String value) { this.HASLASTNAME = value; }

    public String getHASFIRSTNAME() { return HASFIRSTNAME; }
    public void setHASFIRSTNAME(String value) { this.HASFIRSTNAME = value; }

    public String getHASMIDDLENAMEORINITIAL() { return HASMIDDLENAMEORINITIAL; }
    public void setHASMIDDLENAMEORINITIAL(String value) { this.HASMIDDLENAMEORINITIAL = value; }
}
```

FILE: SECURITIESTRANSACTION.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class SECURITIESTRANSACTION {
    private long SECURITIESTRANSACTIONID;
    private Long ISFACILITATEDBY;
    private Long HASPRICE;
    private Long REFERSTO;
    private String HASTYPE;
    private LocalDateTime HASSETTLEMENTDATE;
    private Double HASCOUNT;

    public long getSECURITIESTRANSACTIONID() { return SECURITIESTRANSACTIONID; }
    public void setSECURITIESTRANSACTIONID(long value) { this.SECURITIESTRANSACTIONID = value; }

    public Long getISFACILITATEDBY() { return ISFACILITATEDBY; }
    public void setISFACILITATEDBY(Long value) { this.ISFACILITATEDBY = value; }

    public Long getHASPRICE() { return HASPRICE; }
    public void setHASPRICE(Long value) { this.HASPRICE = value; }

    public Long getREFERSTO() { return REFERSTO; }
    public void setREFERSTO(Long value) { this.REFERSTO = value; }

    public String getHASTYPE() { return HASTYPE; }
    public void setHASTYPE(String value) { this.HASTYPE = value; }

    public LocalDateTime getHASSETTLEMENTDATE() { return HASSETTLEMENTDATE; }
    public void setHASSETTLEMENTDATE(LocalDateTime value) { this.HASSETTLEMENTDATE = value; }

    public Double getHASCOUNT() { return HASCOUNT; }
    public void setHASCOUNT(Double value) { this.HASCOUNT = value; }
}
```

FILE: Fiben158.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.Fiben158">
  <select id="fiben158" resultType="map">
SELECT SUM(oHolding.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.HOLDING oHolding
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
WHERE oListedSecurity.HASLEGALNAME = 'Citigroup Inc.'
GROUP BY oPerson.HASPERSONNAME
HAVING SUM(oHolding.HASCOUNT) &lt; (
    SELECT SUM(oInnerSecuritiesTransaction.HASCOUNT) AS AggResult1
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON FinancialServiceAccount1.ISOWNEDBY=oInnerPerson.PERSONID
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    WHERE oInnerPerson.HASPERSONNAME = 'Aad Heyker'
)
  </select>
</mapper>
```

FILE: Fiben158.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface Fiben158 {
    List<Map<String, Object>> fiben158();
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written literally in every SQL text, as required; it is not substituted.",
    "The mapper namespace is Shop.Fiben158, the package plus the interface name; the statement id is fiben158, the method name.",
    "The query has no parameters, so the interface method has no arguments and no @Param import.",
    "resultType=\"map\" yields one map per row keyed by the column labels AggResult1 and oPerson_hasPersonName, as SQL Server returns them; no key conversion is applied.",
    "SUM over the FLOAT column HASCOUNT yields a Double value in the map; no type handler or conversion is configured.",
    "The SQL text is kept as in the source, with identifiers, aliases and the literals 'Citigroup Inc.' and 'Aad Heyker' unchanged; the < operator is escaped as &lt; so the XML parses.",
    "Entity types: BIGINT as long (non-nullable) or Long (nullable), INT as Integer, FLOAT as Double, NVARCHAR as String, DATETIME2(6) as java.time.LocalDateTime; nullable columns use wrapper types, as the C# nullable types do.",
    "The entity classes carry no annotations and no result maps, as required; they are not used as result types by the only query.",
    "The DTD is the standard MyBatis 3 mapper DTD, which MyBatis resolves from its own classpath resources during validation.",
    "The DDL, foreign keys and table names are not translated, since the translation creates nothing and maps the tables only through the SQL text."
  ]
}
```