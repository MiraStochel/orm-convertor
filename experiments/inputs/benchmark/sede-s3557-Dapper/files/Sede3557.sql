SELECT  (SELECT count(*) from {{schema}}.posts where PostTypeId=1) as questions, 
(SELECT count(*) from {{schema}}.posts where PostTypeId=2) as answers
