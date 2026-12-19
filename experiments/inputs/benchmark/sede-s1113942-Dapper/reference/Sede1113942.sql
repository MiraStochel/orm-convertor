SELECT  avg(datediff(SECOND,p.CreationDate, sed.ApprovalDate)*1.0) as seconds_to_approved_answer
from {{schema}}.SuggestedEdits sed
left join {{schema}}.Posts p
on p.Id = sed.PostId
where YEAR(p.CreationDate) = '2017'
