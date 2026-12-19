SELECT  id as Post_Link, score from {{schema}}.posts as p
where posttypeid=2
and score=(SELECT max(score) from {{schema}}.posts
  where posttypeid=2
  and p.parentid=parentid)
and owneruserid=@userID
and score > 0
order by score desc
