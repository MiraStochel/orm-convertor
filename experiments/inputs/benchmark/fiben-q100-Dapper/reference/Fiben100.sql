SELECT oPerson.HASPERSONNAME AS oPerson_hasPersonName, oFinancialServiceAccount.HASACCOUNTNUMBER AS oFinancialServiceAccount_hasAccountNumber
FROM {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount
INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISMANAGEDBY=oPerson.PERSONID
WHERE oPERSON.HASPERSONNAME IN ('Alin Shindo', 'Yue Gorn')
