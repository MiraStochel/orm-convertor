SELECT  count(p.id) as nb, tagname
from {{schema}}.posts p
inner join {{schema}}.posttags pt on pt.postid = p.id
inner join {{schema}}.tags t on pt.tagid = t.id
group by tagname
order by nb desc
