SELECT  
  OtherTags.TagName, Count(*) as Pairings
FROM {{schema}}.Tags AS MainTags
  INNER JOIN {{schema}}.PostTags as MainPostTags ON MainPostTags.TagId = MainTags.id
  INNER JOIN {{schema}}.PostTags as OtherPostTags ON MainPostTags.PostId = OtherPostTags.PostId
  INNER JOIN {{schema}}.Tags AS OtherTags ON OtherPostTags.TagId = OtherTags.id
WHERE 
  MainTags.TagName = @TagName
  AND OtherTags.TagName != @TagName
GROUP BY OtherTags.TagName
ORDER BY Pairings DESC
