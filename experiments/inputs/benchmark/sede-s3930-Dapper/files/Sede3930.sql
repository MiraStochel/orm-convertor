WITH  topTags As (
  Select Top 40 t.tagId
  From {{schema}}.postTags t
  Group By t.tagId
  Order By Count(*) Desc
)

select t.TagName, count(*) as Count from {{schema}}.Posts q
join {{schema}}.PostTags pt on q.id = pt.PostId
join {{schema}}.Tags t on t.id = pt.TagId

where pt.TagId in (select * from topTags)
and q.CommunityOwnedDate is null

group by t.TagName
order by Count desc
