SELECT  YEAR(CreationDate) as cYear, Month(CreationDate) cMonth, AVG(Reputation) as avgRep
FROM {{schema}}.Users
GROUP BY YEAR(CreationDate), Month(CreationDate)
ORDER BY 1,2
