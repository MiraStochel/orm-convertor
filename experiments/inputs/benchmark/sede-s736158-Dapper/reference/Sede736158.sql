SELECT  TagName, Count(Id) numUsers FROM
(SELECT 
  t.TagName, 
  u.Id FROM {{schema}}.Users u
      INNER JOIN {{schema}}.Posts answer 
        ON u.Id = answer.OwnerUserId
      INNER JOIN {{schema}}.Posts question
        ON answer.ParentId = question.Id
      INNER JOIN {{schema}}.PostTags m
        ON question.Id = m.PostId
      INNER JOIN {{schema}}.Tags t
        ON m.TagId = t.Id
   WHERE question.AnswerCount > 0
   GROUP BY t.TagName, u.Id) AS X
GROUP BY TagName
ORDER BY numUsers DESC
