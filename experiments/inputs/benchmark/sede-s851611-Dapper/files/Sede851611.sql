SELECT  'AWS' AS Service, COUNT(*) AS Count
  FROM {{schema}}.Posts p 
  WHERE p.Tags LIKE '%amazon%' OR p.Tags LIKE '%aws%'
UNION ALL
(
  SELECT 'IBM' AS Service, COUNT(*) AS Count
  FROM {{schema}}.Posts p 
  WHERE p.Tags LIKE '%ibm-cloud%'
)
