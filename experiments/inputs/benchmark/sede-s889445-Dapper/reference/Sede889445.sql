SELECT  top (@num) u.Id as User_Link, sum(p.Score) as Question_score from {{schema}}.Users u
inner join {{schema}}.Posts p
on p.OwnerUserId = u.Id
where p.PostTypeId = 1
group by u.Id
order by Question_score desc
