SELECT SUM(oSecuritiesTransaction.HASCOUNT) AS AggResult1, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
WHERE oListedSecurity.HASLEGALNAME = 'Microsoft'
  AND oSecuritiesTransaction.HASTYPE = '1'
GROUP BY oListedSecurity.HASTICKERSYMBOL,oListedSecurity.HASLEGALNAME
