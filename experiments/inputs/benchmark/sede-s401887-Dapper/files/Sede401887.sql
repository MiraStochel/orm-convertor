SELECT  p.Id, p.Title, p.PostTypeId, p.CreationDate, p.ClosedDate,
p.Score, p.ViewCount, p.AnswerCount, p.Tags,
p.OwnerUserId, p.OwnerDisplayName, owner.Location, owner.Reputation,
c.Id as AnswerId, c.Score AnswerScore, 
responseOwner.Id as ResponseOwnerId, 
responseOwner.DisplayName as ResponseOwnerDisplayName,
responseOwner.Location as ResponseOwnerLocation,
responseOwner.UpVotes, responseOwner.DownVotes
from {{schema}}.Posts p
INNER JOIN {{schema}}.Posts c ON c.Id=p.AcceptedAnswerId
INNER JOIN {{schema}}.Users owner ON p.OwnerUserId=owner.Id
INNER JOIN {{schema}}.Users responseOwner ON c.OwnerUserId=responseOwner.Id
