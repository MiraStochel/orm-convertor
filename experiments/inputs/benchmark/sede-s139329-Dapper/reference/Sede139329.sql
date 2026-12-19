SELECT
u.Displayname AS Name, 
COUNT(*) AS TotalAns,
AccAns,
ROUND(((AccAns+0.0) / COUNT(*)+0.0),2) AS PercAcc,
u.Reputation AS Rep,
a.OwnerUserId
FROM {{schema}}.Posts AS a 
  JOIN {{schema}}.Users AS u ON a.OwnerUserId = u.Id
  LEFT JOIN 
      (
       SELECT COUNT(*) AS AccAns, t.OwnerUserId
       FROM {{schema}}.Posts AS t
       WHERE t.Id IN (SELECT AcceptedAnswerId FROM {{schema}}.Posts)
       GROUP BY t.OwnerUserId
      ) AS t2 ON t2.OwnerUserId=a.OwnerUserId
WHERE PostTypeID = 2
GROUP BY a.OwnerUserID, u.Displayname, u.Reputation, AccAns
ORDER BY Rep DESC
