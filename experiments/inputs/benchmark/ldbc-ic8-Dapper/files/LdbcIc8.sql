SELECT TOP (20) a.Id AS CommentAuthorId, a.FirstName AS CommentAuthorFirstName,
       a.LastName AS CommentAuthorLastName, c.CreationDate AS CommentCreationDate,
       c.Id AS CommentId, c.Content AS CommentContent
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS c ON c.ParentMessageId = m.Id
JOIN {{schema}}.Person AS a ON a.Id = c.CreatorPersonId
WHERE m.CreatorPersonId = @personId
ORDER BY c.CreationDate DESC, c.Id ASC
