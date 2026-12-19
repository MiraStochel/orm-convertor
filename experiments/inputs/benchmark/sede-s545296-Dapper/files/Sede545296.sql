SELECT  
       num.TagName as Tag,
     row_number() over (order by num.Num desc) as TotalRank,
       num.Num as QuestionsTotal

from

(SELECT count(PostId) as Rate, TagName
from
  {{schema}}.Tags, {{schema}}.PostTags, {{schema}}.Posts
where Tags.Id = PostTags.TagId and Posts.Id = PostId
group by TagName) as rate

INNER JOIN

(SELECT count(PostId) as Num, TagName
from
  {{schema}}.Tags, {{schema}}.PostTags, {{schema}}.Posts
where Tags.Id = PostTags.TagId and Posts.Id = PostId
group by TagName
having count(PostId) > 800)
as num ON rate.TagName = num.TagName
order by rate.rate desc
;
