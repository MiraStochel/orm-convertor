SELECT  datepart(hour, Posts.CreationDate) Hour, count(Posts.Id) Questions
  from {{schema}}.Posts
  where PostTypeid = 2 -- 2 = answer
  group by datepart(hour, Posts.CreationDate)
  order by datepart(hour, Posts.CreationDate)
--order by count(posts.id) desc
