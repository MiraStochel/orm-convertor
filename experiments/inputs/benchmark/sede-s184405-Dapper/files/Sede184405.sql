SELECT  p.parentId as Question, p.OwnerUserId as Answerer, COUNT(*) as Upvotes
from {{schema}}.Posts as p
        INNER JOIN {{schema}}.Votes as v ON  v.PostId = p.Id and 
                                  v.VoteTypeId = 1
where
      p.ParentId is not null and
      p.PostTypeId = 2 and
      p.ParentId in
      (
      SELECT p.Id as Post from {{schema}}.Posts as p
        where p.viewCount > 0 and p.PostTypeId=1) 
group by p.parentId, p.OwnerUserId
