SELECT  *
from {{schema}}.users
where users.location like '%Moldova%' or users.location like '%Romania%'
