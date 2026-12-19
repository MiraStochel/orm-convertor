SELECT TOP (10) m1.CreatorPersonId AS Person1Id, COUNT(DISTINCT m2.Id) AS MessageCount
FROM {{schema}}.Tag AS t
JOIN {{schema}}.Message_hasTag_Tag AS mt1 ON mt1.TagId = t.Id
JOIN {{schema}}.Message AS m1 ON m1.Id = mt1.MessageId
JOIN {{schema}}.Message_hasTag_Tag AS mt2 ON mt2.TagId = t.Id
JOIN {{schema}}.Message AS m2 ON m2.Id = mt2.MessageId
JOIN {{schema}}.Message AS c ON c.ParentMessageId = m2.Id
JOIN {{schema}}.Message_hasTag_Tag AS ct ON ct.MessageId = c.Id AND ct.TagId = t.Id
JOIN {{schema}}.Forum_hasMember_Person AS fm2 ON fm2.ForumId = m1.ContainerForumId AND fm2.PersonId = m2.CreatorPersonId
JOIN {{schema}}.Forum_hasMember_Person AS fm3 ON fm3.ForumId = m1.ContainerForumId AND fm3.PersonId = c.CreatorPersonId
WHERE t.Name = @tag
  AND m2.CreatorPersonId <> c.CreatorPersonId
  AND m2.ContainerForumId <> m1.ContainerForumId
  AND m2.CreationDate > DATEADD(hour, @delta, m1.CreationDate)
  AND NOT EXISTS (
      SELECT fm1.PersonId FROM {{schema}}.Forum_hasMember_Person AS fm1
      WHERE fm1.ForumId = m2.ContainerForumId AND fm1.PersonId = m1.CreatorPersonId)
GROUP BY m1.CreatorPersonId
ORDER BY MessageCount DESC, m1.CreatorPersonId ASC
