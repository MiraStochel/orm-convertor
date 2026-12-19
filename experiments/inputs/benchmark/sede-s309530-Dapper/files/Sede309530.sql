SELECT  t.TagName, p.Body
from {{schema}}.Posts p
left join {{schema}}.Tags t
on t.WikiPostId = p.Id
where t.Id > 0
and p.PostTypeId = 5
and len(p.Body) < 5000
order by t.TagName asc
