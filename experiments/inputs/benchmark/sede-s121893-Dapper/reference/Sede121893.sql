SELECT  DisplayName, Reputation
 FROM {{schema}}.Users
 WHERE Reputation > 300
ORDER BY Reputation DESC
