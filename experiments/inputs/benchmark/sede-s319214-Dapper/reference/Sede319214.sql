SELECT t.TagName, CEILING(AVG(LEN(p.Body)) / 5.1) AS average_word_length
FROM {{schema}}.Posts p INNER JOIN {{schema}}.PostTags pg
ON pg.PostId = p.Id
INNER JOIN {{schema}}.Tags t ON pg.TagId = t.id
WHERE p.PostTypeId = 1 --Is a question
GROUP BY t.TagName, t.Count
ORDER BY t.Count DESC;
