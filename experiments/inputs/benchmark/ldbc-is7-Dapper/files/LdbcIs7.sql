SELECT c.Id AS CommentId, c.Content AS CommentContent, c.CreationDate AS CommentCreationDate,
       ra.Id AS ReplyAuthorId, ra.FirstName AS ReplyAuthorFirstName, ra.LastName AS ReplyAuthorLastName,
       CASE WHEN EXISTS (SELECT k.Person1Id FROM {{schema}}.Person_knows_Person AS k
                         WHERE k.Person1Id = m.CreatorPersonId AND k.Person2Id = c.CreatorPersonId)
            THEN 1 ELSE 0 END AS ReplyAuthorKnowsOriginalMessageAuthor
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message AS c ON c.ParentMessageId = m.Id
JOIN {{schema}}.Person AS ra ON ra.Id = c.CreatorPersonId
WHERE m.Id = @messageId
ORDER BY c.CreationDate DESC, ra.Id ASC
