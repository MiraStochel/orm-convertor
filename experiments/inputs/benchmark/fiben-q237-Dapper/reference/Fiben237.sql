WITH numOfficersPerCorp AS (
    SELECT oCorporation.HASLEGALNAME AS corp, COUNT(oContract.CONTRACTID) AS numOfficers
    FROM {{schema}}.CONTRACT oContract
    INNER JOIN {{schema}}.CORPORATION oCorporation ON oContract.ISMANAGEDBY=oCorporation.CORPORATIONID
    WHERE oContract.HASPOSITION = 'Officer'
    GROUP BY oCorporation.HASLEGALNAME
)
SELECT corp, numOfficers, industry, industryAverage
FROM (
    SELECT corp, numOfficers, oCorporation.ISCLASSIFIEDBY AS industry, AVG(numOfficers) OVER(PARTITION BY oCorporation.ISCLASSIFIEDBY) industryAverage
    FROM numOfficersPerCorp
    INNER JOIN {{schema}}.CORPORATION oCorporation ON corp = oCorporation.HASLEGALNAME
) AS perCorporation
WHERE numOfficers > industryAverage
