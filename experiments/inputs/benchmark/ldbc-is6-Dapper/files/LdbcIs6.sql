SELECT f.Id AS ForumId, f.Title AS ForumTitle, mo.Id AS ModeratorId,
       mo.FirstName AS ModeratorFirstName, mo.LastName AS ModeratorLastName
FROM {{schema}}.Message AS m
JOIN {{schema}}.Forum AS f ON f.Id = m.ContainerForumId
JOIN {{schema}}.Person AS mo ON mo.Id = f.ModeratorPersonId
WHERE m.Id = @messageId
