WITH PersonScore AS (
    SELECT p.Id AS PersonId,
           CASE WHEN i.PersonId IS NULL THEN 0 ELSE 100 END + COUNT(DISTINCT mt.MessageId) AS Score
    FROM {{schema}}.Person AS p
    JOIN {{schema}}.Tag AS t ON t.Name = @tag
    LEFT JOIN {{schema}}.Person_hasInterest_Tag AS i ON i.PersonId = p.Id AND i.TagId = t.Id
    LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = p.Id AND m.CreationDate > @startDate AND m.CreationDate < @endDate
    LEFT JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.MessageId = m.Id AND mt.TagId = t.Id
    WHERE i.PersonId IS NOT NULL OR mt.MessageId IS NOT NULL
    GROUP BY p.Id, i.PersonId)
SELECT TOP (100) ps.PersonId AS PersonId, ps.Score AS Score, COALESCE(SUM(fs.Score), 0) AS FriendsScore
FROM PersonScore AS ps
LEFT JOIN {{schema}}.Person_knows_Person AS k ON k.Person1Id = ps.PersonId
LEFT JOIN PersonScore AS fs ON fs.PersonId = k.Person2Id
GROUP BY ps.PersonId, ps.Score
ORDER BY ps.Score + COALESCE(SUM(fs.Score), 0) DESC, ps.PersonId ASC
