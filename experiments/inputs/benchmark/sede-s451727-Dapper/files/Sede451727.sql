SELECT  p.CreationDate, p.hasAnswer as has_answer, count(*) as Count
from (
  SELECT 
  YEAR(CreationDate) as CreationDate,
  case  
    when AcceptedAnswerid is not null then 'YES'
    else 'NO' end as hasAnswer
  from {{schema}}.Posts
  ) p
group by p.CreationDate, p.hasAnswer
