SELECT oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName
FROM {{schema}}.LISTEDSECURITY oListedSecurity
INNER JOIN {{schema}}.MONETARYAMOUNT oMonetaryAmount ON oListedSecurity.HASLASTTRADEDVALUE=oMonetaryAmount.MONETARYAMOUNTID
WHERE oMonetaryAmount.HASAMOUNT > 120.0
UNION
SELECT oInnerListedSecurity.HASLEGALNAME AS oInnerListedSecurity_hasLegalName
FROM {{schema}}.MONETARYAMOUNT oInnerMonetaryAmount
INNER JOIN {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction ON oInnerMonetaryAmount.MONETARYAMOUNTID=oInnerSecuritiesTransaction.HASPRICE
INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
WHERE oInnerSecuritiesTransaction.HASTYPE = '1'
  AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
GROUP BY oInnerListedSecurity.HASLEGALNAME
HAVING AVG(oInnerMonetaryAmount.HASAMOUNT) > 100.0
