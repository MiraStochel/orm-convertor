SELECT  
(SELECT count(*)
 from {{schema}}.users
 where reputation >= 2000
) as se_reviewer,
(SELECT count(*) as cv_count
 from {{schema}}.users
 where reputation >= 3000
) as cv_reviewer
