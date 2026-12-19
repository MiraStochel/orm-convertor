SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate, oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASCOUNT AS oSecuritiesTransaction_hasCount
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oSecuritiesTransaction.ISFACILITATEDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
WHERE oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
  AND oSecuritiesTransaction.HASTYPE = '2'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
  AND oSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
  AND MONTH(oSecuritiesTransaction.HASSETTLEMENTDATE) = 1+ (
    SELECT TOP (1) MONTH(oInnerSecuritiesTransaction.HASSETTLEMENTDATE)
    FROM {{schema}}.MONETARYAMOUNT oInnerMonetaryAmount
    INNER JOIN {{schema}}.SECURITIESTRANSACTION oInnerSecuritiesTransaction ON oInnerMonetaryAmount.MONETARYAMOUNTID=oInnerSecuritiesTransaction.HASPRICE
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerSecuritiesTransaction.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    WHERE oInnerListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
      AND oInnerSecuritiesTransaction.HASTYPE = '1'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE >= '2016-01-01 00:00:00.000'
      AND oInnerSecuritiesTransaction.HASSETTLEMENTDATE <= '2016-12-31 23:59:00.000'
    ORDER BY oInnerMonetaryAmount.HASAMOUNT, MONTH(oInnerSecuritiesTransaction.HASSETTLEMENTDATE))
