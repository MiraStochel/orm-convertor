SELECT    Top 10 u2.displayname,
         count(*) AS "ANSWERS"
  from   {{schema}}.Posts p2, {{schema}}.Users u2,
         (SELECT  p1.id
            from  {{schema}}.Posts p1, {{schema}}.PostTypes ptypes1, {{schema}}.PostTags ptags1, {{schema}}.Tags t1
           where  p1.posttypeid = ptypes1.id
             and  ptypes1.id = 1
             and  p1.id = ptags1.postid
             and  ptags1.tagid = t1.id
             and  t1.tagname = @TagName
         ) AS q2
where    p2.parentid = q2.id
  and    p2.owneruserid = u2.id
  and    p2.CreationDate >= @startdate
  and    p2.CreationDate <= @enddate
group by u2.displayname
order by ANSWERS DESC
