SELECT  * from {{schema}}.Posts 
where PostTypeId = @type
order by Id asc
