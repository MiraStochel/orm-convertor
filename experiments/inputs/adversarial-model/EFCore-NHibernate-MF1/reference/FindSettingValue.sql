SELECT s.[Key], s.[Value]
FROM {{schema}}.Setting AS s
WHERE s.[Key] = @key
