SELECT MIN(oMonetaryAmount.HASAMOUNT) AS AggResult1, oListedSecurity.HASLEGALNAME AS oListedSecurity_HASLEGALNAME, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_HASTICKERSYMBOL
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
GROUP BY oListedSecurity.HASTICKERSYMBOL, oListedSecurity.HASLEGALNAME
HAVING MIN(oMonetaryAmount.HASAMOUNT) = (
    SELECT MIN(oInnerMonetaryAmount.HASAMOUNT)
    FROM {{schema}}.LISTEDSECURITY oInnerListedSecurity
    INNER JOIN {{schema}}.MONETARYAMOUNT oInnerMonetaryAmount ON oInnerListedSecurity.HASLASTTRADEDVALUE=oInnerMonetaryAmount.MONETARYAMOUNTID
)
