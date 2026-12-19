SELECT  tt.tagname, count(*) [count] 
from {{schema}}.posttags pt -- tags on posts
inner join {{schema}}.tags st on st.id = pt.tagid -- SELECTion tag
inner join {{schema}}.posttags ptt on ptt.postid = pt.postid -- other tags
inner join {{schema}}.tags tt on tt.id =  ptt.tagid -- other tag names
where st.tagname = @tagname
and tt.tagname <> @tagname
group by tt.tagname
order by count(*) desc
