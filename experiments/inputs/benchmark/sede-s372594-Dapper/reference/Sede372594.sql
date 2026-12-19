SELECT  t.TagName
, t.Count as tagCount
     , sum(q.answerCount) answCnt
  FROM {{schema}}.Posts q
       inner join {{schema}}.Posts a on q.AcceptedAnswerId = a.Id
       INNER JOIN {{schema}}.PostTags pt ON pt.PostId = q.id
       INNER JOIN {{schema}}.Tags t on pt.TagId = t.id
 where  q.id <> a.id
   and q.OwnerUserId <> a.OwnerUserId

   and q.creationDate >= '2014-01-01'
   and q.PostTypeId = 1 --question
   and a.PostTypeId = 2 -- answer
   --and uq.location is not NULL
GROUP BY t.TagName, t.Count
 ORDER BY answCnt DESC
