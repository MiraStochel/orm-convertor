SELECT 
  u.DisplayName,
  u.Reputation,
  a.AnswersCount,
  u.Reputation / a.AnswersCount as RepPerAnswer
from {{schema}}.Users u
join
(
    SELECT
      count(1) as AnswersCount,
      OwnerUserId
    from {{schema}}.Posts
    where PostTypeId = 2
    group by OwnerUserId
) a
  on u.id = a.OwnerUserId
  WHERE u.Reputation > 1000
order by u.Reputation desc
