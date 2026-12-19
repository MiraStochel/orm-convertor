SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName
FROM {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
WHERE oPerson.HASPERSONNAME NOT IN (
    SELECT oInnerPerson.HASPERSONNAME AS oInnerPerson_hasPersonName
    FROM {{schema}}.FINANCIALSERVICEACCOUNT oInnerFinancialServiceAccount
    INNER JOIN {{schema}}.PERSON oInnerPerson ON oInnerFinancialServiceAccount.ISMANAGEDBY=oInnerPerson.PERSONID
)
