SELECT SUM(oSecuritiesTransaction.HASCOUNT) AS AggResult1, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oSecuritiesTransaction.ISFACILITATEDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
GROUP BY oPerson.HASPERSONNAME,oListedSecurity.HASTICKERSYMBOL,oListedSecurity.HASLEGALNAME,oPerson.PERSONID
HAVING SUM(oSecuritiesTransaction.HASCOUNT) > (
    SELECT SUM(oInnerSecuritiesTransaction.HASCOUNT) AS AggResult1
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON FinancialServiceAccount1.ISOWNEDBY=oInnerPerson.PERSONID
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    WHERE oInnerPerson.HASFIRSTNAME = 'Susann'
      AND oInnerPerson.HASLASTNAME = 'Ramsak'
      AND oInnerListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
)
