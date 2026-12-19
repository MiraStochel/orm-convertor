WITH  UserTagScore AS (
  SELECT
    A.OwnerUserId AS UserId,
    PostTags.TagId,
    SUM(A.Score) AS Score
  FROM
    {{schema}}.Posts Q,
    {{schema}}.Posts A,
    {{schema}}.PostTags
  WHERE
    A.ParentId = Q.Id
    AND
    Q.Id = PostTags.PostId
  GROUP BY
    A.OwnerUserId,
    PostTags.TagId
  HAVING SUM(A.Score) > 0
),
UserNo AS (
  SELECT COUNT(*) AS UserNo FROM {{schema}}.Users
),
UserTagRank AS (
  SELECT
    UserId,
    TagId,
    Tags.TagName,
    Score,
    DENSE_RANK() OVER (PARTITION BY TagId ORDER BY Score DESC) AS TagRank,
    COUNT(*) OVER (PARTITION BY TagId) AS UserNumWITHTag
  FROM UserTagScore, {{schema}}.Tags
  WHERE UserTagScore.TagId = Tags.Id
)
SELECT
  *,
  100.0 * TagRank / UserNumWITHTag AS TopPct
FROM UserTagRank
WHERE UserId = @AccountId
