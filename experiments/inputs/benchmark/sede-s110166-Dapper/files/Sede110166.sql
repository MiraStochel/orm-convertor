SELECT 
   ot.TagName,
   Count(*) c
      
FROM {{schema}}.postTags pt  
     INNER JOIN {{schema}}.tags t
     ON pt.TagId = t.Id
     INNER JOIN {{schema}}.PostTags opt
     ON pt.PostID = opt.PostID
        and pt.TagID <> opt.TagId
     INNER JOIN {{schema}}.Tags ot
     ON opt.TagID = ot.ID
     
WHERE 
  t.tagName = 'node.js'
GROUP BY
  ot.TagName
ORDER BY 
count(*) desc
