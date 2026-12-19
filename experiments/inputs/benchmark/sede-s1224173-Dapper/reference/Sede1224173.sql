SELECT  
    count(*) as QuestionCount, 
    CAST(DATEPART (yyyy , Posts.CreationDate) AS INT) as Year
from {{schema}}.Posts
join {{schema}}.PostTags on Posts.Id = PostTags.PostId
join {{schema}}.Tags on Tags.Id = PostTags.TagId
where Tags.TagName = 'hibernate' or Tags.TagName = 'jpa'
group by DATEPART (yyyy , Posts.CreationDate)
order by Year Desc
