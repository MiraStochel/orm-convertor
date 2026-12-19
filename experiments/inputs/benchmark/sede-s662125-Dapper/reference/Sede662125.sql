WITH  TopTags AS (
  SELECT TOP (@TopN) Id, TagName
  FROM {{schema}}.Tags
  ORDER BY Count DESC
),
PostTagMonth AS (
  SELECT
    DATEFROMPARTS(
      DATEPART(yyyy, CreationDate),
      DATEPART(mm, CreationDate),
    1) AS Month,
    TopTags.TagName
  FROM {{schema}}.Posts, {{schema}}.PostTags, TopTags
  WHERE
    TopTags.Id = PostTags.TagId
    AND
    Posts.Id = PostTags.PostId
)
SELECT Month, TagName, COUNT(*) AS N
FROM PostTagMonth
GROUP BY Month, TagName
ORDER BY Month, TagName
