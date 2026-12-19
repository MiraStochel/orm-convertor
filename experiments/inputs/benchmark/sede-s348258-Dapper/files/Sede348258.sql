SELECT 
  'Pure [identification-request]' AS "Type",
  SUM(ViewCount) AS "Views"
FROM
  {{schema}}.Posts
WHERE
  PostTypeId = 1
  AND Tags = '<identification-request>'


UNION

SELECT
  'Pure non-[identification-request]' AS "Type",
  SUM(ViewCount) AS "Views"
FROM
  {{schema}}.Posts
WHERE
  PostTypeId = 1
  AND Tags NOT LIKE '%<identification-request>%'
