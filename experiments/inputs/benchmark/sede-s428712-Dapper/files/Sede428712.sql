SELECT 
DATEADD(mm, (Year(Posts.CreationDate) - 1900) * 12 + Month(Posts.CreationDate) - 1, 0) AS Month,
Tags.TagName,
COUNT(*) AS Questions

FROM {{schema}}.Tags
LEFT JOIN {{schema}}.PostTags ON PostTags.TagId = Tags.Id
LEFT JOIN {{schema}}.Posts ON Posts.Id = PostTags.PostId
LEFT JOIN {{schema}}.PostTypes ON PostTypes.Id = Posts.PostTypeId

WHERE
Tags.TagName IN ('ibm-bluemix') 
AND PostTypes.Name = 'Question' 
AND CreationDate > '1/01/2015 12:00AM'  

GROUP BY
Year(Posts.CreationDate), Month(Posts.CreationDate), Tags.TagName

ORDER BY
Year(Posts.CreationDate), Month(Posts.CreationDate), Tags.TagName
