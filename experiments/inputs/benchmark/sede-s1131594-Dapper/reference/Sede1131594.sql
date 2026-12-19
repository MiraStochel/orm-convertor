SELECT  LEFT(CONVERT(varchar, CreationDate,112),6) as 'CreationDate',
  SUM(CASE VoteTypeId WHEN 2 THEN 1 ELSE 0 END) AS 'Upvotes',
  SUM(CASE VoteTypeId WHEN 3 THEN 1 ELSE 0 END) AS 'Downvotes'
  FROM {{schema}}.Votes
  WHERE VoteTypeId IN (2, 3)
  GROUP BY LEFT(CONVERT(varchar, CreationDate,112),6)
  ORDER BY LEFT(CONVERT(varchar, CreationDate,112),6)
