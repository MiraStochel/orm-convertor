WITH  rs as (
SELECT YEAR(CreationDate) CreationYear,
       id
FROM {{schema}}.Users
)
SELECT CreationYear, 
       COUNT(id) User_Count
FROM rs
WHERE CreationYear >= 2000
GROUP BY CreationYear
