SELECT TOP (1) MAX(oMonetaryAmount.HASAMOUNT) AS AggResult1
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
INNER JOIN {{schema}}.SECURITY Security1 ON oListedSecurity.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN {{schema}}.FINANCIALMARKET oFinancialMarket ON Security1.ISTRADEDON=oFinancialMarket.FINANCIALMARKETID
WHERE oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
  AND oFinancialMarket.HASNAME = 'NYSE'
ORDER BY AggResult1 DESC
