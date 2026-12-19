SELECT TOP (3) COUNT(oSecuritiesTransaction.HASTYPE) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1
INNER JOIN {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction ON FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID=oSecuritiesTransaction.ISFACILITATEDBY
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
GROUP BY oPerson.HASPERSONNAME
ORDER BY AggResult1 DESC, oPerson.HASPERSONNAME
