SELECT COUNT(oListedSecurity.HASLEGALNAME) AS AggResult1
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT < 1
  AND oMonetaryAmount.HASAMOUNT < 1.0
