WITH  Tags_CTE
AS
(
SELECT _Date, REPLACE(REPLACE(_Tags,'<',''),'>','') as _Tag, count(*) as _Count
FROM
	(
		SELECT a.Id as _ID, CAST(a.creationdate as date) as _Date, a.Title as _Title, value as _Tags
		FROM {{schema}}.Posts a
		CROSS APPLY 
		STRING_SPLIT(REPLACE(a.Tags,'><',','),',')
		WHERE a.creationdate >= '2018-01-01'-- AND a.creationdate < '2018-08-01'
	) Tags_CTE
GROUP BY _Date, REPLACE(REPLACE(_Tags,'<',''),'>','')
)
SELECT _Tag, SUM(_Count) _AUG_2018_Count
FROM Tags_CTE
GROUP BY _Tag
ORDER BY 2 DESC
