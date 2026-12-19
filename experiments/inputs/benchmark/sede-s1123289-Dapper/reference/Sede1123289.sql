SELECT  TOP 10 LEN(p.body) as len, p.body, p.id
from {{schema}}.Posts as p
where p.score>-1 AND PostTypeId=1 AND LEN(p.body)>0
ORDER BY len asc
