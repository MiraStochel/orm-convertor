SELECT  CreationDate AS "date", count(1) AS "questions" FROM {{schema}}.Posts WHERE PostTypeId = 1
group by CreationDate order by CreationDate ASC
