SELECT COUNT(oFinancialServiceAccount.HASACCOUNTNUMBER) AS Count_oFinancialServiceAccount_hasAccountNumber, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISMANAGEDBY=oPerson.PERSONID
GROUP BY oPerson.HASPERSONNAME
HAVING COUNT(oFinancialServiceAccount.HASACCOUNTNUMBER) > 1000.0
