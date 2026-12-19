SELECT  us.*,tuser.Score
FROM {{schema}}.Users us

JOIN 
(SELECT Answers.OwnerUserId AS UserId, SUM(Answers.Score) AS Score
     FROM {{schema}}.Tags 
    JOIN {{schema}}.PostTags ON Tags.Id = PostTags.TagId
    JOIN {{schema}}.Posts ON Posts.Id = PostTags.PostId  
    JOIN {{schema}}.Posts Answers ON Answers.ParentId = Posts.Id 
   WHERE Tags.TagName = @TagName
  GROUP BY Answers.OwnerUserId
) tuser ON tuser.UserId = us.Id
ORDER BY Score DESC;
