SELECT  
MAX(t.Count) AS TagCount, 
'site://questions/tagged/' + MAX(t.TagName) + '|' + MAX(t.TagName) AS TagLink, 
COALESCE('site://users/' + CAST(p.OwnerUserId AS NVARCHAR) + '|' + u.DisplayName, p.OwnerDisplayName) AS UserLink,
COUNT(p.Id) AS UTQnCount
FROM {{schema}}.Tags AS t 
JOIN {{schema}}.PostTags as a ON a.TagId = t.Id
JOIN {{schema}}.Posts AS q ON q.Id = a.PostId 
JOIN {{schema}}.Posts AS p ON p.ParentId = q.Id 
LEFT JOIN {{schema}}.users AS u ON u.Id = p.OwnerUserId
WHERE p.PostTypeId = 2
GROUP BY t.Id, p.OwnerUserId, p.OwnerdisplayName, u.DisplayName
HAVING @MinCount <= COUNT(p.Id)
ORDER BY MAX(t.Count) DESC, t.Id DESC, COUNT(p.Id) DESC;
