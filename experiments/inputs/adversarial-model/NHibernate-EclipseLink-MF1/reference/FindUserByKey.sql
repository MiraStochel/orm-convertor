SELECT u.UserId, u.Login
FROM {{schema}}.[User] AS u
WHERE u.[Key] = @key
