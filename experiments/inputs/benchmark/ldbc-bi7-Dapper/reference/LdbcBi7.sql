SELECT TOP (100) rt.Name AS RelatedTagName, COUNT(DISTINCT c.Id) AS ReplyCount
FROM {{schema}}.Tag AS t
JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.TagId = t.Id
JOIN {{schema}}.Message AS c ON c.ParentMessageId = mt.MessageId
JOIN {{schema}}.Message_hasTag_Tag AS ct ON ct.MessageId = c.Id
JOIN {{schema}}.Tag AS rt ON rt.Id = ct.TagId
WHERE t.Name = @tag
  AND NOT EXISTS (
      SELECT own.TagId FROM {{schema}}.Message_hasTag_Tag AS own
      WHERE own.MessageId = c.Id AND own.TagId = t.Id)
GROUP BY rt.Name
ORDER BY ReplyCount DESC, rt.Name ASC
