SELECT COUNT(oListedSecurity.HASLEGALNAME) AS AggResult1
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.SECURITY Security1 ON oListedSecurity.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN {{schema}}.FINANCIALMARKET oFinancialMarket ON Security1.ISTRADEDON=oFinancialMarket.FINANCIALMARKETID
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT < 1.0
  AND oFinancialMarket.HASNAME = 'NYSE'
