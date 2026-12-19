SELECT  t.TagName, p.Body
from {{schema}}.Posts p
left join {{schema}}.Tags t
on t.ExcerptPostId = p.Id
where t.Id > 0
and p.PostTypeId = 4
and len(p.Body) < 35
order by t.TagName asc
