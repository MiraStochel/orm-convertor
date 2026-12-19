SELECT  
    TagName,
    COUNT(*) AS UpVotes 
FROM {{schema}}.Tags
    INNER JOIN {{schema}}.PostTags ON PostTags.TagId = Tags.id
    INNER JOIN {{schema}}.Posts ON Posts.ParentId = PostTags.PostId
    INNER JOIN {{schema}}.Votes ON Votes.PostId = Posts.Id and VoteTypeId = 2
WHERE 
    TagName in
        (SELECT 
         TOP 10 t.TagName from {{schema}}.Tags t
         inner join {{schema}}.PostTags pt on pt.TagId=t.Id
         inner join {{schema}}.Posts p on pt.PostId=p.Id
         group by t.TagName
         order by count(*) desc)    
GROUP BY TagName
