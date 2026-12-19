SELECT   t.tagName 
,       COUNT(*) as NrOfQuestions 
,       AVG(RepGain) as AvgRepGain
FROM    {{schema}}.tags t
JOIN    {{schema}}.posttags pt
ON      pt.tagid = t.id
JOIN    (
        SELECT  pp.id
        ,       SUM(case when v.votetypeid = 2 then 10
                         when v.votetypeid = 2 then -2
                         else null 
                    end) As RepGain
        FROM    {{schema}}.posts pp
        JOIN    {{schema}}.posts pa
        ON      pa.parentid = pp.id
        JOIN    {{schema}}.votes v
        ON      v.postid = pa.id
        GROUP BY
                pp.id
        ) as pv
ON      pv.id = pt.postid
GROUP BY
        t.tagName
HAVING
        COUNT(*) > 1000
ORDER BY
        AVG(RepGain) DESC
