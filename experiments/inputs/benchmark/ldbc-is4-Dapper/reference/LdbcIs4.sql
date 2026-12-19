SELECT m.CreationDate AS MessageCreationDate, COALESCE(m.Content, m.ImageFile) AS MessageContent
FROM {{schema}}.Message AS m
WHERE m.Id = @messageId
