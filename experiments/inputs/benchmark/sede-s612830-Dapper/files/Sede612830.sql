SELECT  
  COUNT(*) as Tag_Count
FROM {{schema}}.Tags t
WHERE
  t.Count >= 50
