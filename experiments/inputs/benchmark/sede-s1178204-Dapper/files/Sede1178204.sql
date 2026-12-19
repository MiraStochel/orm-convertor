SELECT  DisplayName
FROM {{schema}}.Badges b
LEFT JOIN {{schema}}.Users u ON b.UserId = u.Id
WHERE b.Name = 'Marshal' and u.Reputation > 10000
