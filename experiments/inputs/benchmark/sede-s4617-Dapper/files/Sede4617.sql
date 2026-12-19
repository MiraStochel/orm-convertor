SELECT p2.Id as QuestionId, P2.Title as QuestionTitle, Count(p3.Id) as NumberOfAnswer
FROM {{schema}}.Posts p1, {{schema}}.Posts p2, {{schema}}.Posts p3
WHERE p1.PostTypeId=2 
  AND p1.OwnerUserId=@UserId 
  AND p1.ParentId=p2.Id 
  AND P2.AcceptedAnswerId is null
  AND p3.ParentId=p2.id
GROUP BY p2.Id, P2.Title
ORDER BY NumberOfAnswer DESC
