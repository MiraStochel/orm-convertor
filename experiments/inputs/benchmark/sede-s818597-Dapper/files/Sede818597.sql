SELECT 
  --tags,
  count(id) as num
  
from 
  {{schema}}.posts

where 
  tags like '%vba%' or tags like '%excel%'

/*group by
  tags
  
order by
  count(id) desc*/
