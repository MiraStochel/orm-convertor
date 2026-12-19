SELECT 
  q.CloseQuestion,
  q.QuestionTotal,
  ROUND(((q.CloseQuestion * 100) / q.QuestionTotal), 1) as ClosePercentage
FROM (
  SELECT
    SUM (
      CASE WHEN 
        ClosedDate IS NOT NULL 
        AND PostTypeID = 1 
        AND CreationDate BETWEEN @fromdate AND @todate
      THEN 1 END
    ) AS CloseQuestion,
    SUM (
      CASE WHEN
        PostTypeId = 1
        AND CreationDate BETWEEN @fromdate AND @todate
      THEN 1 END
    ) AS QuestionTotal
  FROM {{schema}}.Posts
) q
