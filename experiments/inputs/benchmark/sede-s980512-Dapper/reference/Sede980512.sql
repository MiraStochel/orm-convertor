SELECT  p1.id      AS "AnsID",
  p1.ParentId     AS "QuestionId",
  p1.Creationdate AS "AnsCreationdate",
  p2.Creationdate AS "QuestionCreationdate",
  DATEDIFF(minute, p2.Creationdate, p1.Creationdate) AS Time_Difference
FROM {{schema}}.posts p1
JOIN {{schema}}.posts p2
ON p1.ParentId     = p2.Id
WHERE p1.PostTypeId=2
AND p1.parentid   IN
  (SELECT pq.id
  FROM {{schema}}.posts pq ,
    {{schema}}.users u
  WHERE pq.owneruserid= u.id
  AND pq.PostTypeId   =1);
