SELECT  
 count( * ) count_min_rep
from {{schema}}.users WHERE reputation = '1';
