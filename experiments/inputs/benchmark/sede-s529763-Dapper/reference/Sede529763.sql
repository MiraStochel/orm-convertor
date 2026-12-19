SELECT  
  count(*) PostsLastMonth, 
  6 Moderators, 
  (count(*) / 6) PostsLastMonthPerMod

from {{schema}}.Posts

where LastActivityDate >= DATEADD(month, -1, 
                                  (SELECT max(LastActivityDate) from {{schema}}.Posts)
                                )
