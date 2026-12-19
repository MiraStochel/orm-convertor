SELECT  case when q.body like '%<code>%' then 'yes'
            else 'no' end as IncludesCode
     , count(*) as Count
  from {{schema}}.posts q
 where q.posttypeid = 1
   and q.viewcount > 10
   and ( q.score < 0
         or q.closeddate is not null )
   and q.answercount > 0
   and q.creationdate > ( SELECT max(creationdate)
                           from {{schema}}.posts ) - 30
   and not exists ( SELECT 1
                      from {{schema}}.posts
                     where parentid = q.id
                       and posttypeid = 2
                       and ( score > 0
                            or id = q.acceptedanswerid )
                            )
 group by case when q.body like '%<code>%' then 'yes'
               else 'no' end
