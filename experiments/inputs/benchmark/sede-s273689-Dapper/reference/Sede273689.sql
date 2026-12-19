SELECT  udfp.owneruserid, count(c.id) as numwelcomes
from (
  SELECT p.owneruserid, min(p.creationdate) as dfp
  from {{schema}}.posts p
  where p.posttypeid < 3 -- Q/A
  group by p.owneruserid
  ) udfp
left outer join {{schema}}.posts p on
      p.owneruserid = udfp.owneruserid
  and p.posttypeid < 3
left outer join {{schema}}.comments c on
      upper(c.text) like '%WELCOME%'
  and c.postid = p.id
  and datediff(hh, udfp.dfp, c.creationdate) < 24
group by udfp.owneruserid

having count(c.id) > 0
order by count(c.id) desc
