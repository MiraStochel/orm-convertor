SELECT  tagname, tagid, count(*) cnt
from {{schema}}.posttags pt left join {{schema}}.tags t on pt.tagid=t.id 
where postid in (
  SELECT pt2.postid from {{schema}}.posttags pt2 
  left join {{schema}}.tags t2 on pt2.tagid=t2.id 
  where t2.tagname like '%excel%' )
group by tagid, tagname
having count(*)>1
order by cnt desc
