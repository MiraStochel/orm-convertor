SELECT  iif(v.CreationDate < ph.CreationDate, 'pre', 'post') epoch,
       vt.Name, 
       --PostTypeId,
       count(*) votes
from {{schema}}.PostHistory ph
     join {{schema}}.Posts p on ph.PostId = isnull(p.ParentId, p.Id)
     join {{schema}}.Votes v on v.PostId = p.Id
     join {{schema}}.VoteTypes vt on VoteTypeId = vt.Id
where PostHistoryTypeId in (52) -- HNQ add
group by iif(v.CreationDate < ph.CreationDate, 'pre', 'post'), 
         vt.Name, 
         --PostTypeId,
         vt.Id
order by vt.Id, epoch desc
