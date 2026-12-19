WITH  summary AS (
  SELECT
    VoteTypeId,
    CreationDate,
    ROW_NUMBER() OVER(PARTITION BY VoteTypeId ORDER BY CreationDate DESC) AS r
  from
    {{schema}}.votes
)
select
  VoteTypeId,
  CreationDate
from summary
where r = 1
order by VoteTypeId
