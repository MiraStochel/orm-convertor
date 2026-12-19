SELECT 
   c.post_count
  ,c.cum_posts
  ,100.0* c.cum_posts / max(c.cum_posts) 
     over (order by c.post_count desc) cum_posts_pctg
  ,c.cum_users
  ,100.0* c.cum_users / max(c.cum_users) 
     over (order by c.post_count desc) cum_users_pctg
from(
  SELECT
    b.post_count
   ,1.0*sum(b.post_count) over (order by b.post_count desc) 
      as cum_posts
   ,1.0*sum(b.users_having_post_count) over (order by b.post_count desc) 
      as cum_users
  from (
    SELECT 
       a.post_count
      ,count(a.user_id) as users_having_post_count
    from (
      SELECT
         OwnerUserId as user_id
        ,count(Id) as post_count
      from {{schema}}.Posts
      where OwnerUserId is not null
      group by OwnerUserId
    ) as a
    group by a.post_count
  ) as b
) as c
order by 1 desc
;
