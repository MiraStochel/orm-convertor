SELECT  b.name tag, count(*) holders
FROM {{schema}}.Badges b, {{schema}}.Users u
WHERE b.class=1 and b.tagBased = 1 and u.Id=b.UserId 
GROUP BY b.name
ORDER BY holders DESC
