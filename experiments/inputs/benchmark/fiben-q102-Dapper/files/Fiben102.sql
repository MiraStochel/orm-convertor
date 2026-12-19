SELECT oFinancialServiceAccount.HASACCOUNTNUMBER AS oFinancialServiceAccount_hasAccountNumber, oPerson.HASPERSONNAME AS oPerson_hasPersonName, oPostalAddress.HASSTATE AS oPostalAddress_hasState
FROM {{schema}}.ADDRESS Address1
INNER JOIN {{schema}}.POSTALADDRESS oPostalAddress ON Address1.POSTALADDRESS=oPostalAddress.POSTALADDRESSID
INNER JOIN {{schema}}.AUTONOMOUSAGENT AutonomousAgent1 ON Address1.ISINDEXTO=AutonomousAgent1.AUTONOMOUSAGENTID
INNER JOIN {{schema}}.PERSON oPerson ON AutonomousAgent1.AUTONOMOUSAGENTID=oPerson.PERSONID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oPerson.PERSONID=oFinancialServiceAccount.ISOWNEDBY
WHERE oPostalAddress.HASSTATE IN ('Michigan', 'California')
