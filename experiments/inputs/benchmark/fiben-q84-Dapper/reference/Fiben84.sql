SELECT MIN(oMonetaryAmount.HASAMOUNT) AS AggResult1, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
GROUP BY oListedSecurity.HASTICKERSYMBOL,oListedSecurity.HASLEGALNAME
