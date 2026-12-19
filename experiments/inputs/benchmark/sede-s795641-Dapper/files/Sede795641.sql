SELECT  
  t.tagName,
  e.body as 'Excerpt',
  t.count as "Number"
from {{schema}}.tags t
left join {{schema}}.Posts e
  on t.ExcerptPostId = e.Id

order by t.count desc
