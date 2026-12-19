SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.PERSON oPerson
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
  AND oPerson.HASPERSONNAME NOT IN (
    SELECT oInnerPerson.HASPERSONNAME AS oInnerPerson_hasPersonName
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount ON oInnerSecuritiesTransaction.ISFACILITATEDBY=oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerFinancialServiceAccount.ISOWNEDBY=oInnerPerson.PERSONID
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '1'
      AND oInnerListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2019-12-31 23:59:00.000'
)
