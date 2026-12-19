SELECT  
  count(*) PostsLastMonth, 
  3 Moderators, 
  (count(*) / 3) PostsLastMonthPerMod

from {{schema}}.Posts

where LastActivityDate >= DATEADD(month, -1, 
                                  (SELECT max(LastActivityDate) from {{schema}}.Posts)
                                )
