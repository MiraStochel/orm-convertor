SELECT  Body
FROM {{schema}}.Posts
WHERE Body LIKE ('%http%' + @ext + '%')
  AND CreationDate >= @Date1 AND CreationDate <= @Date2
ORDER BY Id ASC
