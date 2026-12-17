SELECT o.OrderId, u.Login
FROM {{schema}}.[Order] AS o
JOIN {{schema}}.[User] AS u ON u.UserId = o.UserId
JOIN {{schema}}.[Group] AS g ON g.GroupId = u.GroupId
WHERE g.Name = @groupName
