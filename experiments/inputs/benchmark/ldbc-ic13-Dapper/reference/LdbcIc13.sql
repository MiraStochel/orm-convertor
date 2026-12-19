WITH Step AS (
    SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId, 1 AS Steps
    FROM {{schema}}.Person_knows_Person AS k
    UNION ALL
    SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, 0 AS Steps
    FROM {{schema}}.Person AS p),
L0 AS (
    SELECT p.Id AS PersonId, 0 AS Steps
    FROM {{schema}}.Person AS p
    WHERE p.Id = @person1Id),
L1 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L0 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L2 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L1 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L3 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L2 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L4 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L3 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L5 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Steps + s.Steps) AS Steps
    FROM L4 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId)
SELECT COALESCE(l.Steps, -1) AS ShortestPathLength
FROM {{schema}}.Person AS p
LEFT JOIN L5 AS l ON l.PersonId = p.Id
WHERE p.Id = @person2Id
