SELECT  min(a.UserId) as UserId,min(a.RegisterdDate) as RegisteredDate
,min(a.FirstQuestion) as FirstQuestion from 
(SELECT a.Id as UserId,a.CreationDate as RegisterdDate, b.CreationDate
as FirstQuestion from {{schema}}.Users a Join {{schema}}.Posts b on a.Id=b.OwnerUserId 
where b.PostTypeId=1) a group by a.UserId order by a.UserId
