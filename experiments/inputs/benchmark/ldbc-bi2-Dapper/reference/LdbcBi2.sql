SELECT TOP (100) t.Name AS TagName,
       COUNT(CASE WHEN m.CreationDate < @window1End THEN m.Id END) AS CountWindow1,
       COUNT(CASE WHEN m.CreationDate >= @window1End THEN m.Id END) AS CountWindow2,
       ABS(COUNT(CASE WHEN m.CreationDate < @window1End THEN m.Id END)
           - COUNT(CASE WHEN m.CreationDate >= @window1End THEN m.Id END)) AS Diff
FROM {{schema}}.Tag AS t
JOIN {{schema}}.TagClass AS tc ON tc.Id = t.TypeTagClassId
LEFT JOIN {{schema}}.Message_hasTag_Tag AS mt ON mt.TagId = t.Id
LEFT JOIN {{schema}}.Message AS m ON m.Id = mt.MessageId AND m.CreationDate >= @window1Start AND m.CreationDate < @window2End
WHERE tc.Name = @tagClass
GROUP BY t.Id, t.Name
ORDER BY Diff DESC, t.Name ASC
