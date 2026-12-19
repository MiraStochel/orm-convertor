SELECT 
  p.owneruserid,
  v.*,
  case votetypeid
      when 1 then 15
      end accepted,
  case votetypeid
      when 8 then -bountyamount
      when 9 then bountyamount
      end bounty,
  case votetypeid
      when 2 then 10
      when 3 then -2
      else 0
      end rep
from {{schema}}.votes v
inner join {{schema}}.posts p on p.id = v.postid
inner join {{schema}}.users u on u.id = p.owneruserid
where v.votetypeid in (1,2,3,8,9)
  and p.communityowneddate is null
order by p.owneruserid, v.id
