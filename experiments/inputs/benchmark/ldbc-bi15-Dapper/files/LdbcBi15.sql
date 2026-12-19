WITH Interaction AS (
    SELECT m.CreatorPersonId AS AuthorId, r.CreatorPersonId AS ReplierId,
           SUM(CASE WHEN m.ParentMessageId IS NULL THEN 10 ELSE 5 END) AS Weight
    FROM {{schema}}.Message AS m
    JOIN {{schema}}.Message AS r ON r.ParentMessageId = m.Id
    JOIN {{schema}}.Forum AS mf ON mf.Id = m.ContainerForumId
    JOIN {{schema}}.Forum AS rf ON rf.Id = r.ContainerForumId
    WHERE mf.CreationDate >= @startDate AND mf.CreationDate <= @endDate
      AND rf.CreationDate >= @startDate AND rf.CreationDate <= @endDate
    GROUP BY m.CreatorPersonId, r.CreatorPersonId),
Step AS (
    SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId,
           CAST(10 AS FLOAT) / (COALESCE(i1.Weight, 0) + COALESCE(i2.Weight, 0) + 10) AS Cost
    FROM {{schema}}.Person_knows_Person AS k
    LEFT JOIN Interaction AS i1 ON i1.AuthorId = k.Person1Id AND i1.ReplierId = k.Person2Id
    LEFT JOIN Interaction AS i2 ON i2.AuthorId = k.Person2Id AND i2.ReplierId = k.Person1Id
    UNION ALL
    SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, CAST(0 AS FLOAT) AS Cost
    FROM {{schema}}.Person AS p),
L0 AS (
    SELECT p.Id AS PersonId, CAST(0 AS FLOAT) AS Cost
    FROM {{schema}}.Person AS p
    WHERE p.Id = @person1Id),
L1 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L0 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L2 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L1 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L3 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L2 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L4 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L3 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L5 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L4 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L6 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L5 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L7 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L6 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L8 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L7 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L9 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L8 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L10 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L9 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L11 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Cost) AS Cost
    FROM L10 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId)
SELECT COALESCE(l.Cost, -1) AS TotalWeight
FROM {{schema}}.Person AS p
LEFT JOIN L11 AS l ON l.PersonId = p.Id
WHERE p.Id = @person2Id
