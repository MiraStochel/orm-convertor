SELECT  TagName as [Tag] , 
COUNT(TagName) AS [Total]
FROM {{schema}}.PostTags
INNER JOIN {{schema}}.Tags ON PostTags.TagId = Tags.Id
INNER JOIN {{schema}}.Posts ON PostTags.PostId = Posts.Id
INNER JOIN {{schema}}.Users ON Posts.OwnerUserId = Users.Id

WHERE 
Users.Location LIKE '%Algeria%'
OR 
Users.Location LIKE '%Algiers%'

GROUP BY TagName
ORDER BY TOTAL DESC
