SELECT TOP (1000) COUNT(oFinancialServiceAccount.HASACCOUNTNUMBER) AS AggResult1
FROM {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISMANAGEDBY=oPerson.PERSONID
WHERE oPerson.HASPERSONNAME = 'Yue Gorn'
