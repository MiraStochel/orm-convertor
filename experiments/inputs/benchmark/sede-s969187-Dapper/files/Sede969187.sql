SELECT  @userid as uid, a.rank as rank, b.below, c.total,
CAST(a.rank as decimal(10,2))/CAST(c.total as decimal(10,2)) as percentile

from 
(SELECT count(*)+1 AS rank 
from {{schema}}.users 
where reputation > 
(SELECT reputation 
from {{schema}}.users 
where id = @userid)) a, 

(SELECT count(*) AS below 
from {{schema}}.users 
where reputation < 
(SELECT reputation 
from {{schema}}.users 
where id = @userid)) b, 

(SELECT count(*) AS total 
from {{schema}}.users
where reputation > 100) c
;
