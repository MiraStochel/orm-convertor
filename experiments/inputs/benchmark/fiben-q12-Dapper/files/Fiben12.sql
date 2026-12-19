SELECT TOP (1) MAX(oMonetaryAmount.HASAMOUNT) AS AggResult1
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
ORDER BY AggResult1 DESC
