SELECT  Badges.Class, COUNT(Users.DisplayName) As NumberOfUsers
FROM {{schema}}.Badges INNER JOIN {{schema}}.Users ON Badges.UserId = Users.Id
WHERE Badges.Date LIKE '%2015%'
GROUP BY Badges.Class
