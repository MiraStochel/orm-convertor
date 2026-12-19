SELECT  (ACC.cYear - 2011) * 12 +  ACC.cMonth as Monthy, (1.0 * ACC.AccAnswers / TOT.TotAnswers) as Percentage
FROM
(SELECT YEAR(Users.CreationDate) as cYear, Month(Users.CreationDate) cMonth, COUNT(Users.Id) as AccAnswers
FROM {{schema}}.Posts as A 
     JOIN 
     {{schema}}.Posts as B
     on A.AcceptedAnswerId = B.Id 
     JOIN 
     {{schema}}.Users 
     on Users.Id = B.OwnerUserId 
     GROUP BY YEAR(Users.CreationDate), Month(Users.CreationDate)) AS ACC
JOIN 
(SELECT YEAR(Users.CreationDate) as cYear, Month(Users.CreationDate) cMonth, COUNT(Users.Id) as TotAnswers
FROM {{schema}}.Posts as A 
     JOIN 
     {{schema}}.Users 
     on Users.Id = A.OwnerUserId 
     WHERE A.PostTypeId = 2
     GROUP BY YEAR(Users.CreationDate), Month(Users.CreationDate)) AS TOT
ON ACC.cYear = TOT.cYear AND ACC.cMonth = TOT.cMonth
ORDER BY 1,2
