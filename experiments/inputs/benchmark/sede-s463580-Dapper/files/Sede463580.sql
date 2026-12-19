SELECT  vt.DisplayName
    , DaysAbove200 = COUNT(vt.VoteDate)
FROM (
SELECT VoteNums.DisplayName
    , VoteNums.VoteDate
FROM (
SELECT u.DisplayName
    , VoteDate = CONVERT(DATE, v.CreationDate)
    , VoteRep = CASE vt.Name 
        WHEN 'AcceptedByOriginator' THEN 15
        WHEN 'UpMod' THEN 10
        WHEN 'DownMod' THEN -2
        ELSE 0
      END
FROM {{schema}}.Users u
    INNER JOIN {{schema}}.Posts p ON (u.Id = p.OwnerUserId) 
    INNER JOIN {{schema}}.Votes v ON p.Id = v.PostId
    INNER JOIN {{schema}}.VoteTypes vt ON v.VoteTypeId = vt.Id
    ) VoteNums
GROUP BY VoteNums.DisplayName
    , VoteNums.VoteDate
HAVING SUM(VoteNums.VoteRep) >= 200
) vt
GROUP BY vt.DisplayName
ORDER BY COUNT(vt.VoteDate) DESC;
