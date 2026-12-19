WITH TagClassTree AS (
    SELECT tc.Id AS TagClassId
    FROM {{schema}}.TagClass AS tc
    WHERE tc.Name = @tagClassName
    UNION ALL
    SELECT sub.Id
    FROM {{schema}}.TagClass AS sub
    JOIN TagClassTree AS tr ON sub.SubclassOfTagClassId = tr.TagClassId),
Reply AS (
    SELECT f.Id AS PersonId, f.FirstName AS FirstName, f.LastName AS LastName, c.Id AS CommentId, t.Name AS TagName
    FROM {{schema}}.Person_knows_Person AS k
    JOIN {{schema}}.Person AS f ON f.Id = k.Person2Id
    JOIN {{schema}}.Message AS c ON c.CreatorPersonId = f.Id
    JOIN {{schema}}.Message AS p ON p.Id = c.ParentMessageId
    JOIN {{schema}}.Message_hasTag_Tag AS pt ON pt.MessageId = p.Id
    JOIN {{schema}}.Tag AS t ON t.Id = pt.TagId
    JOIN TagClassTree AS tct ON tct.TagClassId = t.TypeTagClassId
    WHERE k.Person1Id = @personId
      AND p.ParentMessageId IS NULL),
ReplyCount AS (
    SELECT r.PersonId AS PersonId, r.FirstName AS FirstName, r.LastName AS LastName, COUNT(DISTINCT r.CommentId) AS ReplyCount
    FROM Reply AS r
    GROUP BY r.PersonId, r.FirstName, r.LastName),
PersonTag AS (
    SELECT DISTINCT r.PersonId AS PersonId, r.TagName AS TagName
    FROM Reply AS r),
TagNames AS (
    SELECT pt.PersonId AS PersonId, STRING_AGG(CAST(pt.TagName AS NVARCHAR(MAX)), ';') WITHIN GROUP (ORDER BY pt.TagName ASC) AS TagNames
    FROM PersonTag AS pt
    GROUP BY pt.PersonId)
SELECT TOP (20) rc.PersonId AS PersonId, rc.FirstName AS PersonFirstName, rc.LastName AS PersonLastName,
       tn.TagNames AS TagNames, rc.ReplyCount AS ReplyCount
FROM ReplyCount AS rc
JOIN TagNames AS tn ON tn.PersonId = rc.PersonId
ORDER BY rc.ReplyCount DESC, rc.PersonId ASC
