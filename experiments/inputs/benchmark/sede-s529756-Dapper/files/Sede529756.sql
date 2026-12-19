SELECT  count(*) ActiveUsersLastMonth

from {{schema}}.Users

where LastAccessDate >= DATEADD(month, -1, 
                                  (SELECT max(LastAccessDate) from {{schema}}.Users)
                                )
