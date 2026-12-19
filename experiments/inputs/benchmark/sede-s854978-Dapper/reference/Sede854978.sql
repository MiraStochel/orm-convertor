SELECT  
       num.TagName as Tag,
       row_number() over (order by rate.Rate desc) as MayRank,
       row_number() over (order by num.Num desc) as TotalRank,
       rate.Rate as QuestionsInMay,
       num.Num as QuestionsTotal

from

(SELECT count(PostId) as Rate, TagName
from
  {{schema}}.Tags, {{schema}}.PostTags, {{schema}}.Posts
where Tags.Id = PostTags.TagId and Posts.Id = PostId
and Posts.CreationDate < '2018-06-01'
and Posts.CreationDate >= '2018-05-01'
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
