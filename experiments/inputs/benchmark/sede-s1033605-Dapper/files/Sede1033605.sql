SELECT 
  DATEFROMPARTS(
    DATEPART(yyyy, CreationDate),
    DATEPART(mm, CreationDate),
    1) AS Month,
  COUNT(*) AS Count
FROM {{schema}}.Posts
WHERE PostTypeId = 1
GROUP BY DATEFROMPARTS(
  DATEPART(yyyy, CreationDate),
  DATEPART(mm, CreationDate),
  1)
ORDER BY Month;
