SELECT MAX(oMonetaryAmount.HASAMOUNT) AS AggResult1, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction ON oListedSecurity.LISTEDSECURITYID=oSecuritiesTransaction.REFERSTO
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
INNER JOIN {{schema}}.SECURITY Security1 ON oListedSecurity.LISTEDSECURITYID=Security1.SECURITYID
INNER JOIN {{schema}}.FINANCIALMARKET oFinancialMarket ON Security1.ISTRADEDON=oFinancialMarket.FINANCIALMARKETID
WHERE oFinancialMarket.HASNAME = 'NYSE'
GROUP BY oListedSecurity.HASLEGALNAME
