SELECT 
  Id,
  CreationDate,
  CommunityOwnedDate,
  AnswerCount
From
  {{schema}}.Posts
Where
  Year(CreationDate) = 2011 And
  PostTypeId = 1
Order By
  CreationDate;
