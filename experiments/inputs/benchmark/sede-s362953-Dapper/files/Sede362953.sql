SELECT  COUNT(UserId) AS Earned, Name, 
  CASE
    WHEN Class = 1 THEN 'Gold'
    WHEN Class = 2 THEN 'Silver'
    WHEN Class = 3 THEN 'Bronze'
  END AS Class
FROM {{schema}}.Badges
WHERE TagBased = 0
GROUP BY Name, Class
ORDER BY Earned DESC
