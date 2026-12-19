SELECT 
  PostTypes.Name AS PostType,
  AVG(Posts.Score) AS AvgScore
FROM
  {{schema}}.Posts,
  {{schema}}.PostTypes 
WHERE
  PostTypes.Id = 1
    AND
  Posts.ClosedDate IS NULL
    AND
  PostTypes.Id = Posts.PostTypeId 
GROUP BY PostTypes.Name
