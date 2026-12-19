SELECT TOP (20) f.Title AS ForumTitle, COUNT(DISTINCT m.Id) AS PostCount
FROM {{schema}}.Forum_hasMember_Person AS fm
LEFT JOIN {{schema}}.Message AS m ON m.ContainerForumId = fm.ForumId AND m.CreatorPersonId = fm.PersonId AND m.ParentMessageId IS NULL
JOIN {{schema}}.Forum AS f ON f.Id = fm.ForumId
WHERE fm.JoinDate > @minDate
  AND fm.PersonId <> @personId
  AND fm.PersonId IN (SELECT k2.Person2Id FROM {{schema}}.Person_knows_Person AS k2
                      WHERE k2.Person1Id = @personId
                         OR k2.Person1Id IN (SELECT k1.Person2Id FROM {{schema}}.Person_knows_Person AS k1 WHERE k1.Person1Id = @personId))
GROUP BY f.Id, f.Title
ORDER BY PostCount DESC, f.Id ASC
