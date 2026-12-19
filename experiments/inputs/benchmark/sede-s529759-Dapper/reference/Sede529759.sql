SELECT  
  count(*) PostsLastMonth, 
  1 Moderators, 
  (count(*) / 1) PostsLastMonthPerMod

from {{schema}}.Posts

where LastActivityDate >= DATEADD(month, -1, 
                                  (SELECT max(LastActivityDate) from {{schema}}.Posts)
                                )
