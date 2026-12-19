SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oSecuritiesTransaction.ISFACILITATEDBY=oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oListedSecurity.HASTICKERSYMBOL = 'IBM'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2019-12-31 23:59:00.000'
UNION
SELECT oInnerPerson.HASPERSONNAME AS oInnerPerson_hasPersonName
FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount ON oInnerSecuritiesTransaction.ISFACILITATEDBY=oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerFinancialServiceAccount.ISOWNEDBY=oInnerPerson.PERSONID
WHERE oInnerSecuritiesTransaction.HASTYPE = '2'
  AND oInnerListedSecurity.hasLegalName = 'Microsoft'
  AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2015-01-01 00:00:00.000'
  AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2019-12-31 23:59:00.000'
