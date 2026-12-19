SELECT TOP (10) m.Id AS MessageId, COALESCE(m.Content, m.ImageFile) AS MessageContent,
       m.CreationDate AS MessageCreationDate, r.Id AS OriginalPostId,
       a.Id AS OriginalPostAuthorId, a.FirstName AS OriginalPostAuthorFirstName,
       a.LastName AS OriginalPostAuthorLastName
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS r ON r.Id = m.RootPostId
JOIN {{schema}}.Person AS a ON a.Id = r.CreatorPersonId
WHERE m.CreatorPersonId = @personId
ORDER BY m.CreationDate DESC, m.Id DESC
