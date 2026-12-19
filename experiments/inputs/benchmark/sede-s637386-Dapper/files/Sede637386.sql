SELECT 
    YEAR(CreationDate) as Year,
    MONTH(CreationDate) as Month,
    COUNT(CreationDate) as Count
FROM {{schema}}.Posts
WHERE PostTypeId=1
GROUP BY MONTH(CreationDate), YEAR(CreationDate)
ORDER BY YEAR(CreationDate) ASC, MONTH(CreationDate) ASC;
