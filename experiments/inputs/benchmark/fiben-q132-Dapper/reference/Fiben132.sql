SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.POSTALADDRESS oPostalAddress
INNER JOIN {{schema}}.COUNTRY oCountry ON oPostalAddress.HASCOUNTRY=oCountry.COUNTRYID
INNER JOIN {{schema}}.PERSON oPerson ON oCountry.COUNTRYID=oPerson.HASPLACEOFBIRTH
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oPerson.PERSONID=oFinancialServiceAccount.ISOWNEDBY
WHERE oPostalAddress.HASSTATE = 'California'
UNION
SELECT oInnerPerson.HASPERSONNAME AS oInnerPerson_hasPersonName
FROM {{schema}}.POSTALADDRESS oInnerPostalAddress
INNER JOIN {{schema}}.COUNTRY oInnerCountry ON oInnerPostalAddress.HASCOUNTRY=oInnerCountry.COUNTRYID
INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerCountry.COUNTRYID=oInnerPerson.HASPLACEOFBIRTH
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount ON oInnerPerson.PERSONID=oInnerFinancialServiceAccount.ISOWNEDBY
WHERE oInnerCountry.HASNAME = 'Canada'
