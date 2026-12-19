WITH  P AS (SELECT ParentId, Id, OwnerUserId,
  CASE 
    WHEN PostTypeId = 1 THEN Id
    WHEN PostTypeId = 2 THEN ParentId END AS PID
    FROM {{schema}}.Posts 

WHERE OwnerUserId IN
--User ID of accepted answerers
  (SELECT OwnerUserId FROM {{schema}}.Posts
  WHERE ID IN
  --Post Ids of chosen answers
    (SELECT P1.AcceptedAnswerId
    FROM {{schema}}.Posts P1
    WHERE P1.PostTypeId = 1 AND P1.AcceptedAnswerId IS NOT NULL)))
    
Select P.PID, Posts.OwnerUserId, T.TagName, Posts.CreationDate FROM P

INNER JOIN {{schema}}.Posts on P.PID = Posts.Id

INNER JOIN {{schema}}.PostTags PT ON PT.PostID = P.PID
INNER JOIN {{schema}}.Tags T on T.Id = PT.TagId
