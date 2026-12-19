WITH  
  Posts_WITH_Tag1 AS
  ( SELECT posts.title as title, posts.tags as tags, p.PostId as PostId, (1.*(COUNT(*) OVER (PARTITION BY 1))) as cnt
       FROM {{schema}}.PostTags p
       JOIN {{schema}}.Tags t ON t.Id = p.TagId
       JOIN {{schema}}.Posts posts ON posts.Id = p.PostId 
      WHERE t.TagName = @FirstTag
   ),
   
  Posts_WITH_Tag2 AS
  ( SELECT p.PostId as PostId, (1.*(COUNT(*) OVER (PARTITION BY 1))) as cnt
      FROM {{schema}}.PostTags p
        JOIN {{schema}}.Tags t ON t.Id = p.TagId
      WHERE t.TagName = @SecondTag
   ),
   
   Posts_WITH_Both AS
   ( select p1.title as title, p1.tags as tags, p1.PostID as PostID, (1.*(COUNT(*) OVER (PARTITION BY 1))) as cnt
     from Posts_WITH_Tag1 p1
       Inner join Posts_WITH_Tag2 p2 ON p1.PostID=p2.PostID
   )
 Select * from Posts_WITH_Both
