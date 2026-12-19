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
