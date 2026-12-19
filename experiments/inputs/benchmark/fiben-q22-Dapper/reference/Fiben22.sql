SELECT TOP (1) COUNT(oFinancialServiceAccount.HASACCOUNTNUMBER) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
GROUP BY oPerson.HASPERSONNAME
ORDER BY AggResult1 DESC, oPerson.HASPERSONNAME
