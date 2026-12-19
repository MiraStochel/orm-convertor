SELECT 
  AVG(CAST(ROUND(Reputation, -FLOOR(LOG(Reputation, 10))) AS BigInt)) AS UserReputation,
  AVG(CAST(Posts.Score AS Float)) AS AverageQuestionScore
FROM
  {{schema}}.Posts
INNER JOIN
  {{schema}}.Users ON (Users.Id = Posts.OwnerUserId)
WHERE
  PostTypeId = 1
GROUP BY
 ROUND(Reputation, -FLOOR(LOG(Reputation, 10)))
ORDER BY
  UserReputation
