SELECT  top 250
    Posts.Id, 
    Posts.Body, 
    Posts.CreationDate,
    Posts.Score,
    Posts.AnswerCount,
    Posts.CommentCount,
    Posts.FavoriteCount,
    Posts.ViewCount,
    Posts.AcceptedAnswerId,
    Posts.Tags [Tags]
FROM {{schema}}.Tags    
    JOIN {{schema}}.PostTags ON PostTags.TagId = Tags.Id
    JOIN {{schema}}.Posts ON Posts.Id = PostTags.PostId 
WHERE    
Posts.PostTypeId=1
and
Tags.TagName = 'C#'

Group By Posts.Id, Posts.Body, Posts.CreationDate, Posts.Score, Posts.AnswerCount, Posts.CommentCount, Posts.FavoriteCount, Posts.ViewCount, Posts.AcceptedAnswerId, Posts.tags

Order By [ViewCount] Desc
