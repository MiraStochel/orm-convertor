SELECT TOP (100) m.CreatorPersonId AS Person1Id,
       (SELECT COUNT(*) FROM {{schema}}.Person_likes_Message AS l3
        JOIN {{schema}}.Message AS m2 ON m2.Id = l3.MessageId
        WHERE m2.CreatorPersonId IN (
            SELECT l2.PersonId FROM {{schema}}.Person_likes_Message AS l2
            JOIN {{schema}}.Message AS m1 ON m1.Id = l2.MessageId
            JOIN {{schema}}.Message_hasTag_Tag AS mt1 ON mt1.MessageId = m1.Id
            WHERE m1.CreatorPersonId = m.CreatorPersonId AND mt1.TagId = t.Id)) AS AuthorityScore
FROM {{schema}}.Tag AS t
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.TagId = t.Id
JOIN {{schema}}.Message AS m ON m.Id = mt.MessageId
WHERE t.Name = @tag
GROUP BY m.CreatorPersonId, t.Id
ORDER BY AuthorityScore DESC, m.CreatorPersonId ASC
