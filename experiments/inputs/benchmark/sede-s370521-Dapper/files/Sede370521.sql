SELECT  CONVERT(date, p.CreationDate,126) as "Date", count(1) AS questions, SUM(p.AnswerCount) as Answers
FROM {{schema}}.posts p
    WHERE p.tags LIKE '%oracle%'
      GROUP BY CONVERT(date, p.CreationDate,126)
        ORDER BY 1 DESC;
