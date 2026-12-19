SELECT  
  count(*) PostsLastMonth, 
  19 Moderators, 
  (count(*) / 19) PostsLastMonthPerMod

from {{schema}}.Posts

where LastActivityDate >= DATEADD(month, -1, 
                                  (SELECT max(LastActivityDate) from {{schema}}.Posts)
                                )
