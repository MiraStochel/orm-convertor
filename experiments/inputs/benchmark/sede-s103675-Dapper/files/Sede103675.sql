SELECT  (
  SELECT SUM(p.score * p.PostTypeId * 5)
  from {{schema}}.Posts p
  where p.OwnerUserId = u.Id
) as computed_rep, u.Reputation as real_rep, u.DisplayName as alias
from {{schema}}.Users u order by computed_rep desc
