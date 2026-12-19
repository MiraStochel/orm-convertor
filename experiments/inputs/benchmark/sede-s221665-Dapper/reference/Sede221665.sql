SELECT   PostId, RelatedPostId from {{schema}}.PostLinks
where LinkTypeId = 1
order by PostId asc
