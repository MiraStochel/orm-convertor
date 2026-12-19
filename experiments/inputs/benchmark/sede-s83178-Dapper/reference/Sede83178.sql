SELECT 
    datepart(year, Posts.CreationDate) AS Year,
    datepart(month, Posts.CreationDate) AS Month,
    SUM (Score) AS SUM_SCORE,
    COUNT(*) AS COUNT_SCORE,
    AVG(CAST(Score AS DECIMAL(12,2))) AS AVG_SCORE,
    sum(case when PostTypeID < 3 then 1 else 0 end) QnA
FROM 
    {{schema}}.Posts
WHERE
    PostTypeID < 3
GROUP BY
    datepart(year, Posts.CreationDate), datepart(month, Posts.CreationDate)    
HAVING  datepart(year, Posts.CreationDate) >= 2008
ORDER BY Year, Month
