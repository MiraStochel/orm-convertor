SELECT  sum(len(Body) - len(replace(Body, ' ', '')) + 1) as NumbofWords
from {{schema}}.Posts p
where p.OwnerUserId = @UserId
