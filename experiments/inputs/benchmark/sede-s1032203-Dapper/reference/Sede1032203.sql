SELECT  TOP(100)
  ROW_NUMBER() OVER (ORDER BY SUM(Votes.BountyAmount) DESC, Users.ID) AS rnSum
  ,ROW_NUMBER() OVER (ORDER BY COUNT(*) DESC, Users.ID) AS rnCount
  ,Users.ID
  ,Users.DisplayName
  ,Users.Reputation
  ,SUM(Votes.BountyAmount) AS BountyOfferedTotal
  ,COUNT(*) AS BountyOfferedCount
FROM
  {{schema}}.Votes
  INNER JOIN {{schema}}.Posts ON Posts.ID = Votes.PostID
  INNER JOIN {{schema}}.Users ON Users.ID = Posts.OwnerUserID
WHERE
  Votes.BountyAmount IS NOT NULL
  AND Votes.VoteTypeID = 8 -- BountyStart
  AND Posts.PostTypeID = 1 -- Question
  AND Votes.CreationDate between '01/01/2017' AND '12/31/2017'
GROUP BY
  Users.ID
  ,Users.DisplayName
  ,Users.Reputation
ORDER BY BountyOfferedTotal DESC, Users.ID
;
