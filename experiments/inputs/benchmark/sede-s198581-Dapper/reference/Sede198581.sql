SELECT  Posts.OwnerUserId, Posts.Id, Posts.PostTypeId, Posts.ParentId, Posts.CreationDate, Users.Reputation, users.LastAccessDate
from   {{schema}}.Posts, {{schema}}.Users
where  Posts.CreationDate = (SELECT min(CreationDate) from {{schema}}.Posts p where p.OwnerUserId = Posts.OwnerUserId) and Posts.OwnerUserId = Users.Id
order by Users.Reputation desc
