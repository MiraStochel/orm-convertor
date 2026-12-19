SELECT MAX(oMonetaryAmount.HASAMOUNT) AS AggResult1, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
INNER JOIN {{schema}}.SECURITY Security1 ON oListedSecurity.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN {{schema}}.FINANCIALMARKET oFinancialMarket ON Security1.ISTRADEDON=oFinancialMarket.FINANCIALMARKETID
WHERE oFinancialMarket.HASNAME = 'NASDAQ'
GROUP BY oListedSecurity.HASTICKERSYMBOL
ORDER BY AggResult1 DESC
