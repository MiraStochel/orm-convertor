SELECT  
   TOP 1000000                        -- adjust!
   Body, Tags  
FROM {{schema}}.Posts 
WHERE 
   CreationDate>'2018-08-01' and      -- adjust!
   CreationDate<'2019-08-01' and      -- adjust!
   Tags <> ''
