SELECT  [Month], Title, id, [link], ViewCount, Score from
(
  SELECT CAST(
    cast(CONVERT(varchar(3),DATENAME(mm, CreationDate)) as varchar) + '-' +
      cast(DATEPART(YYYY, CreationDate) as varchar) as varchar) [Month],
    Title,
    p.Id, 
    'https://stackoverflow.com/questions/' + CAST(p.Id AS nvarchar) [link],
    ViewCount,
    Score
  from {{schema}}.Posts p 
  join {{schema}}.PostTags pt on pt.PostId = p.Id
  join {{schema}}.Tags t on t.Id = pt.TagId 
  where TagName LIKE '%docker%'
  group by p.id, p.CreationDate, Title, ViewCount, Score
) as X
order by [Month] asc
