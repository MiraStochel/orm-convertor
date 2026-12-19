SELECT  Title, Body
 from {{schema}}.Posts
  where Tags like '%<java>%' and Body like '%<code>%'
