SELECT  tags.tagname,
  cast(sum(case when posts.score<1 then 1 else 0 end) as real)/cast(count(*) as real) as fraction_of_nonpositive_Qs
from ({{schema}}.posttags inner join {{schema}}.tags on posttags.tagid=tags.id)
  inner join {{schema}}.posts on posts.id=posttags.postid
where tags.count>9
group by tags.tagname
order by fraction_of_nonpositive_Qs desc,tagname
