SELECT  'site:///a/' + CAST(p.id AS NVARCHAR) + '/4918|' + CAST(p.id AS NVARCHAR) AS pLink, 
count(*) AS cCount 
FROM {{schema}}.Comments AS c 
LEFT JOIN {{schema}}.Posts AS p ON c.PostId = p.Id 
GROUP BY p.Id
HAVING @limit <= count(*)
ORDER BY 2 DESC;
