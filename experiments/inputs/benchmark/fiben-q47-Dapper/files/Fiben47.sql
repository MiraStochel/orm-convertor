SELECT SUM(oSecuritiesTransaction.HASCOUNT) AS AggResult1, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  AND ((oSecuritiesTransaction.HASSETTLEMENTDATE >= '2020-01-13 00:00:00.000'
          AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2100-12-31 00:00:00.000'
    ) OR (oSecuritiesTransaction.HASSETTLEMENTDATE >= '1900-01-01 00:00:00.000'
          AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-08-22 23:59:00.000'
    )
)
GROUP BY oListedSecurity.HASTICKERSYMBOL,oListedSecurity.HASLEGALNAME
