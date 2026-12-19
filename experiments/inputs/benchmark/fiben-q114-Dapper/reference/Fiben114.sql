SELECT oHolding.HASCOUNT AS oHolding_hasCount, oHolding.HASDESCRIPTION AS oHolding_hasDescription, oListedSecurity.HASTICKERSYMBOL AS oListedSecurity_hasTickerSymbol, oListedSecurity.HASLEGALNAME AS oListedSecurity_hasLegalName, oFinancialServiceAccount.HASACCOUNTNUMBER AS oFinancialServiceAccount_hasAccountNumber, oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.HOLDING oHolding
INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oHolding.ISHELDBY=oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
WHERE oListedSecurity.HASLEGALNAME IN (
    SELECT oInnerListedSecurity.HASLEGALNAME AS oInnerListedSecurity_hasLegalName
    FROM {{schema}}.HOLDING oInnerHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oInnerListedSecurity ON oInnerHolding.REFERSTO=oInnerListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount ON oInnerHolding.ISHELDBY=oInnerFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerFinancialServiceAccount.ISOWNEDBY=oInnerPerson.PERSONID
    WHERE oInnerPerson.HASPERSONNAME = 'Samual Sensen'
)
