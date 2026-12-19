SELECT  body, score, CreationDate
from {{schema}}.Posts
where
PostTypeId = 1
and CreationDate between @Startdate and @Enddate
