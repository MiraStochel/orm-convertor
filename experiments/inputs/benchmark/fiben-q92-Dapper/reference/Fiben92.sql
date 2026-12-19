SELECT SUM(oSecuritiesTransaction.HASCOUNT) AS AggResult1, oCorporation.HASLEGALNAME AS oCorporation_hasLegalName
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY ListedSecurity1 ON oSecuritiesTransaction.REFERSTO=ListedSecurity1.LISTEDSECURITYID
INNER JOIN {{schema}}.SECURITY Security1 ON ListedSecurity1.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN {{schema}}.CORPORATION oCorporation ON Security1.ISPROVIDEDBY=oCorporation.CORPORATIONID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
GROUP BY oCorporation.HASLEGALNAME
