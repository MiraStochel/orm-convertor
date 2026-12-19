SELECT  Id, Body
from {{schema}}.posts
where posttypeid = 2 
and (lower(Body) like '%well actually%')
