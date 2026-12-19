SELECT 
  number = ROW_NUMBER() OVER (ORDER BY Year(CreationDate), DatePart(week,CreationDate) ASC),
  (CAST(SUM(CASE WHEN ((Tags LIKE '%<probability>%') OR (Tags LIKE '%<statistics>%')) THEN 1 ELSE 0 END) as float)*100/COUNT(Posts.Id)) AS [Perc]
  FROM {{schema}}.Posts WHERE (PostTypeId=1 AND CreationDate >= @Date1 AND CreationDate <= @Date2)
GROUP BY Year(CreationDate), DatePart(week,CreationDate)
ORDER BY Year(CreationDate), DatePart(week,CreationDate) ASC
