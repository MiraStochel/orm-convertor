SELECT oEmailAddress.HASVALUE AS oEmailAddress_hasValue, oFinancialServiceAccount.HASACCOUNTNUMBER AS oFinancialServiceAccount_hasAccountNumber, oPostalAddress.HASSTATE AS oPostalAddress_hasState, oPostalAddress.HASADDRESSLINE2 AS oPostalAddress_hasAddressLine2, oPostalAddress.HASADDRESSLINE1 AS oPostalAddress_hasAddressLine1, oPostalAddress.HASPOSTALCODE AS oPostalAddress_hasPostalCode, oPostalAddress.HASCITY AS oPostalAddress_hasCity, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
INNER JOIN {{schema}}.COUNTRY Country1 ON oPerson.HASPLACEOFBIRTH=Country1.COUNTRYID
INNER JOIN {{schema}}.POSTALADDRESS oPostalAddress ON Country1.COUNTRYID=oPostalAddress.HASCOUNTRY
INNER JOIN {{schema}}.AUTONOMOUSAGENT oAutonomousAgent ON oPerson.PERSONID=oAutonomousAgent.AUTONOMOUSAGENTID
INNER JOIN {{schema}}.ADDRESS Address1 ON oAutonomousAgent.AUTONOMOUSAGENTID=Address1.ISINDEXTO
INNER JOIN {{schema}}.VIRTUALADDRESS VirtualAddress1 ON Address1.VIRTUALADDRESS=VirtualAddress1.VIRTUALADDRESSID
INNER JOIN {{schema}}.EMAILADDRESS oEmailAddress ON VirtualAddress1.VIRTUALADDRESSID=oEmailAddress.EMAILADDRESSID
WHERE oPostalAddress.HASSTATE = 'California'
