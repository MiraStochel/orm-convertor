SELECT  p.CommentCount, AVG(CAST(p.Score as Float)) as AvgScore
From {{schema}}.posts p
group by CommentCount
order by CommentCount ASC
