SELECT  t.*
FROM {{schema}}.tags t
WHERE t.count > 1
  AND (  t.excerptpostid IS NULL
      OR t.wikipostid IS NULL
      )
ORDER BY
  t.count DESC,
  t.id DESC;
