SELECT  
    A.Id, A.PostTypeId, A.Title, A.Body, A.ParentId, A.Tags, A.CreationDate
from 
	{{schema}}.Posts A
left join {{schema}}.Users U ON A.OwnerUserId = U.id
where
	U.Reputation > @num 
	and A.PostTypeId = 1 
	and A.CreationDate > 2018
