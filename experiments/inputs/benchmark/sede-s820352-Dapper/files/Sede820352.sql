SELECT  ps.Id, ps.Title, ps.ViewCount, ps.Score  
from {{schema}}.Posts ps
where PostTypeId = 1 /* 1 = question, 2 = answer */
  and ViewCount >= 10
order by Score DESC
