WITH  
T as (select 
          CASE
            WHEN Users.Location LIKE '%,%' THEN LOWER(RTRIM(LTRIM(RIGHT(location, Charindex(',', Reverse(Location))-1))))
            ELSE LOWER(RTRIM(LTRIM(Location)))
          END as loc,
      count(*) as 'count',
      sum(score) as 'score'
      from {{schema}}.Posts
        INNER JOIN {{schema}}.Users ON OwnerUserId = Users.id
        where Tags like ('%' + @TagNameInput + '%')
      group by Location ) 
select loc,
      sum(count) as total,
      sum(score) as score,
      
      CASE
        when sum(count) = 0 and sum(score) = 0 then 0
        WHEN sum(count) = 0 and sum(score) > 0 THEN sum(score) 
        when sum(score) = 0 and sum(count) > 0 then 0
        else sum(score) * 1.0 / sum(count)
      END as 'degree'
from T group by loc order by score desc
