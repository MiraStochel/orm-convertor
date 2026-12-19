SELECT  Id, CreationDate, ParentId, PostTypeId, Body from {{schema}}.Posts p WHERE len(Body) <= 300 and p.CreationDate > '2015-05-10'
