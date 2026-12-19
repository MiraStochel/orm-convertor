select Id, Reputation, DisplayName, Location, LastAccessDate, Views 
from {{schema}}.Users
where Location like ('%' + @Location + '%')
order by Reputation desc
