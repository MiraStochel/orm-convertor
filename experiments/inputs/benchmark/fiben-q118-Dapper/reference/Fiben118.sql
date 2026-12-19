SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName,oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate, oSecuritiesTransaction.HASCOUNT AS oSecuritiesTransaction_hasCount
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oSecuritiesTransaction.ISFACILITATEDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oSecuritiesTransaction.hasSettlementDate >= '2016-01-01 00:00:00.000'
  AND oSecuritiesTransaction.hasSettlementDate <= '2016-12-31 23:59:00.000'
  AND oListedSecurity.HASLEGALNAME IN (
    SELECT oInnerListedSecurity.HASLEGALNAME AS oInnerListedSecurity_hasLegalName
    FROM {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT innerFinancialServiceAccount1 ON oInnerSecuritiesTransaction.ISFACILITATEDBY=innerFinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON innerFinancialServiceAccount1.ISOWNEDBY=oInnerPerson.PERSONID
    WHERE oInnerSecuritiesTransaction.HASTYPE = '2'
      AND oInnerPerson.HASPERSONNAME = 'Koji Lucas'
      AND oInnerSecuritiesTransaction.hasSettlementDate >= '2016-01-01 00:00:00.000'
      AND oInnerSecuritiesTransaction.hasSettlementDate <= '2016-12-31 23:59:00.000'
)
