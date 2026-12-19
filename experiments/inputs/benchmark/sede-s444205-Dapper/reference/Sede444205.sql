SELECT  * 
FROM {{schema}}.Tags t
WHERE t.TagName like '%git%' ORDER BY t.TagName
