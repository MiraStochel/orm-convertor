SELECT  date1, AVG(diff1) as cnt
FROM (

  SELECT 
    DATEDIFF(day, d.CreationDate, d.ClosedDate) as [diff1],
    FORMAT (d.CreationDate, 'yy-MM') as [date1],
    FORMAT (d.ClosedDate, 'yy-MM') as [date2],
    (d.Id) as id
  FROM {{schema}}.Posts d  -- d=duplicate
    LEFT JOIN {{schema}}.PostHistory ph ON ph.PostId = d.Id
    LEFT JOIN {{schema}}.PostLinks pl ON pl.PostId = d.Id
    LEFT JOIN {{schema}}.Posts o ON o.Id = pl.RelatedPostId  -- o=original
  WHERE
    d.PostTypeId = 1  -- 1=Question
    AND ph.PostHistoryTypeId = 10  -- 10=Post Closed
    
  ) as t1
group by date1
order by date1
