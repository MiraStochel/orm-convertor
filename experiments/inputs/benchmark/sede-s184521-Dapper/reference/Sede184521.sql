WITH  TaggedPosts AS (
SELECT ViewCount
FROM {{schema}}.Posts
WHERE PostTypeId = 1 and Tags LIKE ('%' + @tagSubstring + '%')
),MostViewedQuestions AS (
  SELECT Count = Count(*) 
  FROM TaggedPosts 
  WHERE ViewCount > @nviews
)
SELECT Count, CAST(Count AS decimal(20, 5)) * 100.0 / (SELECT Count(*) FROM TaggedPosts) as Percentile
FROM MostViewedQuestions
