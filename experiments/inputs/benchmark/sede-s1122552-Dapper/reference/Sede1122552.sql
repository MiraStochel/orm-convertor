SELECT Count(Id) AS 'COUNT_ID' FROM {{schema}}.Posts 
WHERE Year(CreationDate) = 2017
GROUP BY Tags
ORDER BY COUNT_ID DESC
