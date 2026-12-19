SELECT  tags, 
       title, 
       acceptedanswerid, 
       creationdate,
       'http://dba.stackexchange.com/questions/' + CAST(id AS varchar) AS URL
  FROM {{schema}}.posts 
 WHERE tags LIKE '%' + @mainTag + '-%' 
   AND tags NOT LIKE '%<' + @mainTag + '>%'
 ORDER BY creationdate DESC
