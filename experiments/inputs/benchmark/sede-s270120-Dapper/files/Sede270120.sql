SELECT 
    ViewCount/100 AS Hundred_Views -- integer math automatically floors
  , count(*) AS Nquestions
From {{schema}}.Posts 
where posttypeid = 1 -- only questions
group by ViewCount/100
order by ViewCount/100
