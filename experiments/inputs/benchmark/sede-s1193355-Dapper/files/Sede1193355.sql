SELECT  AnswerCount, Body, CommentCount,
      CreationDate, FavoriteCount, Posts.Id AS Posts_ID,
      LastActivityDate, OwnerUserId, PostTypeId,
      Score, Tags, Title, ViewCount 
from {{schema}}.Posts
where PostTypeId = 1 AND CreationDate >= '2016-01-01'
