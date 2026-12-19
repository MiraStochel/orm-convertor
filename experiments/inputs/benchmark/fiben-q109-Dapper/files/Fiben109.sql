SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
WHERE oPerson.HASPERSONNAME NOT IN (
    SELECT oInnerPerson.HASPERSONNAME AS oInnerPerson_hasPersonName
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY=innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISOWNEDBY=oInnerPerson.PERSONID
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '1'
      AND oInnerListedSecurity.HASLEGALNAME = 'Alphabet Inc.'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2019-01-01 00:00:00.000'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2019-12-31 23:59:00.000'
)
