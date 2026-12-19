SELECT  PostTypeId, Name, Counts
  from (SELECT PostTypeId,  count(*) as Counts
        from {{schema}}.Posts 
        group by PostTypeId) p 
        inner join {{schema}}.PostTypes pt 
    on p.PostTypeId = pt.Id
