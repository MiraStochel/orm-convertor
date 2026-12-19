SELECT  DATENAME(yyyy, p.LastActivityDate) AS YEAR,
       DATENAME(mm, p.LastActivityDate) AS MONTH,
       MONTH(p.LastActivityDate) AS ACTIVE_MONTH_DAY,
       count(*) AS TOTAL_POSTS,
       p.AnswerCount as ANSWER_COUNT,
       p.CommentCOunt as COMMENT_COUNT
from {{schema}}.Posts p, {{schema}}.PostTags ptags, {{schema}}.Tags t, {{schema}}.PostTypes ptypes 
where p.posttypeid = ptypes.id
  and ptypes.id in (1,2)
  and p.id = ptags.postid 
  and ptags.tagid = t.id 
  and t.tagname = @TagName
group by DATENAME(yyyy, p.LastActivityDate), MONTH(p.LastActivityDate), DATENAME(mm, p.LastActivityDate), p.AnswerCount, p.CommentCount
order by DATENAME(yyyy, p.LastActivityDate) ASC, MONTH(p.LastActivityDate) ASC, DATENAME(mm, p.LastActivityDate) ASC
