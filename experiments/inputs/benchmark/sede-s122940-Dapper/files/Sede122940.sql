SELECT  TagName, count(*) frequency
from {{schema}}.Posts 
join {{schema}}.PostTags pt on pt.PostId = Posts.Id
join {{schema}}.Tags t on t.Id = pt.TagId
Where upper(TagName) like '%LDAP%'
or upper(TagName) like '%UNBOUNDID%'
group by tagName
order  by frequency desc
