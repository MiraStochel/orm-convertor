SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.ADDRESS oAddress
INNER JOIN {{schema}}.POSTALADDRESS oPostalAddress ON oAddress.POSTALADDRESS=oPostalAddress.POSTALADDRESSID
INNER JOIN {{schema}}.AUTONOMOUSAGENT oAutonomousAgent ON oAddress.ISINDEXTO=oAutonomousAgent.AUTONOMOUSAGENTID
INNER JOIN {{schema}}.PERSON oPerson ON oAutonomousAgent.AUTONOMOUSAGENTID=oPerson.PERSONID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oPerson.PERSONID=oFinancialServiceAccount.ISOWNEDBY
WHERE oPostalAddress.HASSTATE = 'California'
UNION
SELECT oInnerPerson.HASPERSONNAME AS oInnerPerson_hasPersonName
FROM {{schema}}.HOLDING oInnerHolding
INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerHolding.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount ON oInnerHolding.ISHELDBY=oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerFinancialServiceAccount.ISOWNEDBY=oInnerPerson.PERSONID
WHERE oInnerListedSecurity.HASTICKERSYMBOL = 'IBM'
