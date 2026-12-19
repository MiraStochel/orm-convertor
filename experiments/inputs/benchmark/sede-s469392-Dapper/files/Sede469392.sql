SELECT  
  d,
  SUM(h2)     OVER (ORDER BY d) AS h2,
  SUM(hsqldb) OVER (ORDER BY d) AS hsqldb,
  SUM(derby)  OVER (ORDER BY d) AS derby,
  SUM(sqlite)  OVER (ORDER BY d) AS sqlite,
  SUM(firebird)  OVER (ORDER BY d) AS firebird
FROM (
  SELECT 
    CAST(CreationDate AS DATE) AS d, 
    COUNT(CASE WHEN Tags LIKE '%<h2>%'     THEN 1 END) AS h2,
    COUNT(CASE WHEN Tags LIKE '%<hsqldb>%' THEN 1 END) AS hsqldb,
    COUNT(CASE WHEN Tags LIKE '%<derby>%'  THEN 1 END) AS derby,
    COUNT(CASE WHEN Tags LIKE '%<sqlite>%'  THEN 1 END) AS sqlite,
    COUNT(CASE WHEN Tags LIKE '%<firebird>%'  THEN 1 END) AS firebird
  FROM {{schema}}.Posts
  GROUP BY CAST(CreationDate AS DATE)
) AS DailyPosts
ORDER BY d ASC
