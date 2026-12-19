SELECT  DisplayName, Reputation
from
  (SELECT NTILE(100) OVER (ORDER BY Reputation DESC) as percentile, 
          DisplayName, Reputation
    FROM {{schema}}.Users) as q
    where percentile <= @SELECTTopPercentile
