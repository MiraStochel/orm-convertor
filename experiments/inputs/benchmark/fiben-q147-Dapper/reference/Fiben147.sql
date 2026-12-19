SELECT MAX(oMonetaryAmount.HASAMOUNT) AS AggResult1, oListedSecurity.HASLEGALNAME AS oListedSecurity_HASLEGALNAME
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
GROUP BY oListedSecurity.HASLEGALNAME
HAVING MAX(oMonetaryAmount.HASAMOUNT) = (
    SELECT MAX(oInnerMonetaryAmount.HASAMOUNT)
    FROM {{schema}}.LISTEDSECURITY oInnerListedSecurity
    INNER JOIN {{schema}}.MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE=oInnerMonetaryAmount.MONETARYAMOUNTID
)
