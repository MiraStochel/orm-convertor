SELECT  p.Id,
  p.Title, p.ViewCount
FROM {{schema}}.Posts AS p
INNER JOIN {{schema}}.Tags AS t
  ON t.TagName = @TagName
INNER JOIN {{schema}}.PostTags AS pt
  ON pt.PostId = p.Id
  AND pt.TagId = t.Id
WHERE p.PostTypeId = 1
  AND p.Body LIKE ('%' + @SearchTerm + '%')
  OR p.Title LIKE ('%' + @SearchTerm + '%')
ORDER BY p.CreationDate DESC
