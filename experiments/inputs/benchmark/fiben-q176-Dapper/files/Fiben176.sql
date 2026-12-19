SELECT COUNT(oOuterPerson.HASPERSONNAME) AS AggResult1
FROM {{schema}}.PERSON oOuterPerson
WHERE oOuterPerson.HASPERSONNAME IN (
    SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
    FROM {{schema}}.HOLDING oHolding
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oHolding.ISHELDBY=oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
    INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
    WHERE oListedSecurity.HASTICKERSYMBOL = 'MSFT'
    GROUP BY oPerson.HASPERSONNAME
    HAVING COUNT(oFinancialServiceAccount.HASACCOUNTNUMBER) > 1.0)
