WITH Step AS (
    SELECT k.Person1Id AS FromPersonId, k.Person2Id AS ToPersonId, MIN(ABS(s1.ClassYear - s2.ClassYear) + 1) AS Weight
    FROM {{schema}}.Person_knows_Person AS k
    JOIN {{schema}}.Person_studyAt_University AS s1 ON s1.PersonId = k.Person1Id
    JOIN {{schema}}.Person_studyAt_University AS s2 ON s2.PersonId = k.Person2Id AND s2.UniversityId = s1.UniversityId
    GROUP BY k.Person1Id, k.Person2Id
    UNION ALL
    SELECT p.Id AS FromPersonId, p.Id AS ToPersonId, 0 AS Weight
    FROM {{schema}}.Person AS p),
L0 AS (
    SELECT p.Id AS PersonId, 0 AS Cost
    FROM {{schema}}.Person AS p
    WHERE p.Id = @person2Id),
L1 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Weight) AS Cost
    FROM L0 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L2 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Weight) AS Cost
    FROM L1 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L3 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Weight) AS Cost
    FROM L2 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L4 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Weight) AS Cost
    FROM L3 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L5 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Weight) AS Cost
    FROM L4 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L6 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Weight) AS Cost
    FROM L5 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId),
L7 AS (
    SELECT s.ToPersonId AS PersonId, MIN(l.Cost + s.Weight) AS Cost
    FROM L6 AS l
    JOIN Step AS s ON s.FromPersonId = l.PersonId
    GROUP BY s.ToPersonId)
SELECT TOP (20) wa.PersonId AS Person1Id, MIN(l.Cost) AS TotalWeight
FROM {{schema}}.Person_workAt_Company AS wa
JOIN {{schema}}.Organisation AS o ON o.Id = wa.CompanyId
JOIN L7 AS l ON l.PersonId = wa.PersonId
WHERE o.Name = @company AND wa.PersonId <> @person2Id
GROUP BY wa.PersonId
ORDER BY TotalWeight ASC, wa.PersonId ASC
