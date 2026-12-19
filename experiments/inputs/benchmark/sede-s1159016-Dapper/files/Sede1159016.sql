SELECT  TOP 100
RANK() OVER (ORDER BY SUM(Votes.BountyAmount) DESC) AS Rank,
  SUM(Votes.BountyAmount) AS BountyTotal
FROM
  {{schema}}.Votes
  INNER JOIN {{schema}}.Users ON Votes.UserId = Users.Id
  LEFT JOIN {{schema}}.Posts questions ON Votes.PostId = questions.Id
WHERE
  Votes.VoteTypeId = 8
  AND Votes.UserId > -1
  AND Users.Reputation > @MinReputation
GROUP BY
  Votes.UserId,
  Users.Id
HAVING 
  COUNT(Votes.BountyAmount) >= @MinBountyNo
ORDER BY
  SUM(Votes.BountyAmount) DESC
