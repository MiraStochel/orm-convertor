SELECT  CommentCount, avg(Score) as AverageScore
    FROM {{schema}}.Posts

    GROUP BY CommentCount
    ORDER BY CommentCount
