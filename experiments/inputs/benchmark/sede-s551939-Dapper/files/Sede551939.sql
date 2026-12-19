SELECT  TOP(10) Reputation, DisplayName, Location FROM {{schema}}.Users 
WHERE Location LIKE '%Cyprus%' AND Reputation > 0
ORDER BY Reputation DESC
