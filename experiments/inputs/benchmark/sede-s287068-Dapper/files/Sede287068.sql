SELECT  
 MIN(Score) as min,
 MAX(Score) as max,
 AVG(Score) as avg
FROM {{schema}}.Posts
WHERE PostTypeId = 2
