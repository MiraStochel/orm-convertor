SELECT  COUNT(CASE WHEN p.PostTypeId=1 THEN 1 END) as [Questions],
       COUNT(CASE WHEN p.PostTypeId=2 THEN 1 END) as [Answers]
FROM {{schema}}.Posts p
WHERE p.PostTypeId = 1 OR p.PostTypeId = 2
GROUP BY p.OWNERUSERID
