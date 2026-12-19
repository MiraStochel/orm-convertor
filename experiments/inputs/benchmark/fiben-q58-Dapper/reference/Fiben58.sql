SELECT TOP (1) MIN(oMonetaryAmount.HASAMOUNT) AS AggResult1
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
ORDER BY AggResult1 ASC
