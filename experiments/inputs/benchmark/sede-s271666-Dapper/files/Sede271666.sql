SELECT 
p.creationdate as Questioned, a.creationdate as Answered
from
{{schema}}.posts p,
{{schema}}.posts a,
{{schema}}.votes v
where a.parentid = p.id
and p.acceptedanswerid = v.postid
and v.postid = a.id
and v.votetypeid = 1
and p.body like '%<code>%'
