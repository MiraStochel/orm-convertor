WITH  ByUser as (
 select OwnerUserId
      , cast(count(AcceptedAnswerId) as float) 
        / cast(count(*) as float) as AcceptRate
   from {{schema}}.posts p
   join {{schema}}.users u
     on p.OwnerUserId = u.id
  where u.Reputation > 200
    and p.PostTypeId = 1
  group by OwnerUserId
 having count(*) >= 4
        )
 select cast(100 * AcceptRate as int) as AcceptRate
      , count(*) as Count
   from ByUser
  group by cast(100 * AcceptRate as int)
  order by cast(100 * AcceptRate as int) asc
