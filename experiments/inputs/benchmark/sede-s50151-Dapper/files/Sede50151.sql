SELECT  Type, Title FROM (
(SELECT Id, 'Question' Type, Title FROM {{schema}}.Posts
WHERE PostTypeID=1)
UNION ALL
(SELECT A.Id, 'Answer' Type, Q.Title FROM {{schema}}.Posts A
INNER JOIN {{schema}}.Posts Q ON Q.Id=A.ParentID)
)O
LEFT JOIN (SELECT PostId FROM {{schema}}.Votes WHERE UserId=@Voter)V
 ON V.PostId=O.Id
WHERE V.PostId IS NULL
