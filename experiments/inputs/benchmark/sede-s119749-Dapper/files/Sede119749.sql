SELECT 
  convert(date,
    convert(varchar, datepart(year, P.CreationDate)) + '-' +
    convert(varchar, datepart(month, P.CreationDate)) + '-' +
    '01')  monthYear,
  count(*) n
from {{schema}}.Posts P
  join {{schema}}.PostTags PT on P.Id = PT.PostId
  join {{schema}}.Tags T on PT.TagId = T.Id
where T.TagName = 'java'
group by convert(date,
    convert(varchar, datepart(year, P.CreationDate)) + '-' +
    convert(varchar, datepart(month, P.CreationDate)) + '-' +
    '01')
