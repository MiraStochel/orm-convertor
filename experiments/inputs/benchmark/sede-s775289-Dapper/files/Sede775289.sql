SELECT  * FROM {{schema}}.Users
WHERE LOWER(Location) LIKE '%bangalore%' 
Order by Reputation DESC;
