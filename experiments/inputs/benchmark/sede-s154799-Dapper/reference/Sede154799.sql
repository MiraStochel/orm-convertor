SELECT  A.TagName, A.Answers, B.UpVotes, (1.0*B.UpVotes/A.Answers) as [Ratio]
from (
SELECT
    TagName,
    COUNT(*) AS Answers 
FROM {{schema}}.Tags
    INNER JOIN {{schema}}.PostTags ON PostTags.TagId = Tags.id
    INNER JOIN {{schema}}.Posts ON Posts.ParentId = PostTags.PostId
GROUP BY TagName 

) A
inner join (
SELECT
    TagName,
    COUNT(*) AS UpVotes 
FROM {{schema}}.Tags
    INNER JOIN {{schema}}.PostTags ON PostTags.TagId = Tags.id
    INNER JOIN {{schema}}.Posts ON Posts.ParentId = PostTags.PostId
    INNER JOIN {{schema}}.Votes ON Votes.PostId = Posts.Id and VoteTypeId = 2
GROUP BY TagName 
) B on A.TagName = B.TagName
where A.Answers > 20
order by Ratio desc
