SELECT       CEILING( DATEDIFF( HOUR, CreationDate, ClosedDate ) / 24 ) AS DaysToClose
        ,   COUNT(*) AS QuestionCount
FROM        {{schema}}.Posts
WHERE       PostTypeId = 1
        AND CreationDate BETWEEN '2013-01-01' AND '2013-12-31'
        AND NOT ClosedDate IS NULL
GROUP BY    CEILING( DATEDIFF( HOUR, CreationDate, ClosedDate ) / 24 )
