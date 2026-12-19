SELECT pc.MessageCount, COUNT(*) AS PersonCount
FROM (SELECT p.Id AS PersonId, COUNT(m.Id) AS MessageCount
      FROM {{schema}}.Person AS p
      LEFT JOIN {{schema}}.Message AS m ON m.CreatorPersonId = p.Id
           AND m.Content IS NOT NULL
           AND m.Length < @lengthThreshold
           AND m.CreationDate > @startDate
           AND m.RootPostLanguage IN @languages
      GROUP BY p.Id) AS pc
GROUP BY pc.MessageCount
ORDER BY PersonCount DESC, pc.MessageCount DESC
