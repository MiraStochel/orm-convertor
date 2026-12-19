WITH  EligiblePosts As (
    Select OwnerUserId, PostTypeId, Count(*) as [Count] From {{schema}}.Posts
   Where (PostTypeId = 1 OR PostTypeId = 2) Group By OwnerUserId, PostTypeId
)
       

Select 
   (Select Count(Distinct OwnerUserId) 
       From EligiblePosts Where PostTypeId = 1) as DistinctAskers,
   (Select Count(Distinct OwnerUserId)
       From EligiblePosts Where PostTypeId = 2) as DistinctAnswerers
