SELECT COUNT(oOuterPerson.HASPERSONNAME) AS AggResult1
FROM {{schema}}.PERSON oOuterPerson
WHERE oOuterPerson.HASPERSONNAME IN(
    SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
    FROM {{schema}}.HOLDING oHolding
    INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oHolding.REFERSTO=oListedSecurity.LISTEDSECURITYID
    INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT FinancialServiceAccount1 ON oHolding.ISHELDBY=FinancialServiceAccount1.FINANCIALSERVICEACCOUNTID
    INNER JOIN {{schema}}.PERSON oPerson ON FinancialServiceAccount1.ISOWNEDBY=oPerson.PERSONID
    WHERE oListedSecurity.HASLEGALNAME = 'International Business Machines Corporation'
    GROUP BY oPerson.HASPERSONNAME,oListedSecurity.HASTICKERSYMBOL,oListedSecurity.HASLEGALNAME
    HAVING SUM(oHolding.HASCOUNT) > 1000.0)
