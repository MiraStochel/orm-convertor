SELECT  Tags, ViewCount
from {{schema}}.Posts
where CreationDate >= '2017-01-01' AND body like '%data%'
order by ViewCount desc
