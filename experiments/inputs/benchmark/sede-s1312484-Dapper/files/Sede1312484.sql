SELECT  
  MonthIndex, SUM(PostsAnswersCount) AS TotalPosts
FROM (
  SELECT 
    Posts.Id AS CurrentId, 
    Posts.Title AS CurrentTitle, 
    1 + Posts.AnswerCount AS PostsAnswersCount, 
    MONTH(Posts.CreationDate) AS CreationMonthCurrent, 
    YEAR(Posts.CreationDate) AS CreationYearCurrent,
    DATEDIFF(month, '2008-07-01', CreationDate) AS MonthIndex
  FROM {{schema}}.Posts
  WHERE Posts.PostTypeId = 1
) AS PostsAnswersCounts
GROUP BY MonthIndex
ORDER BY MonthIndex
