SELECT  TOP(500)  p.Id, p.Title, p.Body
FROM {{schema}}.Posts p
JOIN {{schema}}.PostTags pt ON p.Id = pt.PostId
JOIN {{schema}}.Tags t ON pt.TagId = t.Id
JOIN {{schema}}.Posts a ON p.AcceptedAnswerId = a.Id
WHERE (t.TagName = @TagName) AND
(p.AcceptedAnswerId IS NOT NULL) AND
(p.CreationDate >= @Date1) AND
(p.CreationDate <= @Date2)
