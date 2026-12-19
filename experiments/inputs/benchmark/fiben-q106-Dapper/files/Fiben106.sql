SELECT oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oSecuritiesTransaction.HASTYPE AS oSecuritiesTransaction_hasType, oSecuritiesTransaction.HASSETTLEMENTDATE AS oSecuritiesTransaction_hasSettlementDate, oSecuritiesTransaction.HASCOUNT AS oSecuritiesTransaction_hasCount, oPerson.HASPERSONNAME AS oPerson_hasPersonName, oFinancialServiceAccount.HASACCOUNTNUMBER AS oFinancialServiceAccount_hasAccountNumber
FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oSecuritiesTransaction.ISFACILITATEDBY=oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
WHERE oSecuritiesTransaction.HASTYPE = '1'
  AND oPerson.HASPERSONNAME IN ('Aad Heyker' , 'Aashu Linzer')
