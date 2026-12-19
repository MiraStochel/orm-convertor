SELECT TOP (100) m.CreatorPersonId AS PersonId,
       COUNT(DISTINCT r.Id) AS ReplyCount,
       (SELECT COUNT(*) FROM {{schema}}.Person_likes_Message AS l
        JOIN {{schema}}.Message_hasTag_Tag AS lt ON lt.MessageId = l.MessageId
        JOIN {{schema}}.Message AS lm ON lm.Id = l.MessageId
        WHERE lm.CreatorPersonId = m.CreatorPersonId AND lt.TagId = t.Id) AS LikeCount,
       COUNT(DISTINCT m.Id) AS MessageCount,
       COUNT(DISTINCT m.Id) + 2 * COUNT(DISTINCT r.Id)
       + 10 * (SELECT COUNT(*) FROM {{schema}}.Person_likes_Message AS l
               JOIN {{schema}}.Message_hasTag_Tag AS lt ON lt.MessageId = l.MessageId
               JOIN {{schema}}.Message AS lm ON lm.Id = l.MessageId
               WHERE lm.CreatorPersonId = m.CreatorPersonId AND lt.TagId = t.Id) AS Score
FROM {{schema}}.Message AS m
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id
JOIN {{schema}}.Tag AS t ON t.Id = mt.TagId
LEFT JOIN {{schema}}.Message AS r ON r.ParentMessageId = m.Id
WHERE t.Name = @tag
GROUP BY m.CreatorPersonId, t.Id
ORDER BY Score DESC, m.CreatorPersonId ASC
