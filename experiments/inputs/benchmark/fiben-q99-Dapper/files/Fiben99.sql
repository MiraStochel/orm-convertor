SELECT oPerson_hasPersonName, tickerSymbol, sDate
FROM (
    SELECT runs.*, MAX(monthnum) OVER (PARTITION BY oPerson_personID, groupnum) AS lastmonth, MIN(monthnum) OVER (PARTITION BY oPerson_personID, groupnum) AS firstmonth
    FROM (
        SELECT months.*, monthnum - DENSE_RANK() OVER (PARTITION BY oPerson_personID
            ORDER BY monthnum
        ) AS groupnum
        FROM (
            SELECT oPerson.PERSONID AS oPerson_personID, oPerson.HASPERSONNAME AS oPerson_hasPersonName, oListedSecurity.HASTICKERSYMBOL AS tickerSymbol, oSecuritiesTransaction.HASSETTLEMENTDATE AS sDate, MONTH(oSecuritiesTransaction.HASSETTLEMENTDATE) AS monthnum
            FROM {{schema}}.SECURITIESTRANSACTION oSecuritiesTransaction
            INNER JOIN {{schema}}.LISTEDSECURITY oListedSecurity ON oSecuritiesTransaction.REFERSTO=oListedSecurity.LISTEDSECURITYID
            INNER JOIN {{schema}}.FINANCIALSERVICEACCOUNT oFinancialServiceAccount ON oSecuritiesTransaction.ISFACILITATEDBY=oFinancialServiceAccount.FINANCIALSERVICEACCOUNTID
            INNER JOIN {{schema}}.PERSON oPerson ON oFinancialServiceAccount.ISOWNEDBY=oPerson.PERSONID
            WHERE oSecuritiesTransaction.HASTYPE = '1'
              AND oSecuritiesTransaction.HASSETTLEMENTDATE BETWEEN '2016-01-01 00:00:00.000' AND '2016-12-31 23:59:00.000'
        ) months
    ) runs
) stretches
WHERE lastmonth - firstmonth >= 2
