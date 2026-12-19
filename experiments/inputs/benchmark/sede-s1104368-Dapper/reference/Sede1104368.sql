SELECT  * 
FROM {{schema}}.Users
WHERE 
LOWER(AboutMe) LIKE '%' + @keyword + '%' 
AND reputation >1
AND NOT LOWER(AboutMe) LIKE '%' + @keyword + 's%'
ORDER BY reputation DESC
