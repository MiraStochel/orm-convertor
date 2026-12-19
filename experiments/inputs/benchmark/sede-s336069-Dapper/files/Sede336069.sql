SELECT  DisplayName AS Name, COUNT(Badges.Name) AS Badges FROM {{schema}}.Users,{{schema}}.Badges 
 WHERE Users.Id = Badges.UserId AND 
  Badges.Name IN 
   ('Populist') 
    GROUP BY DisplayName
ORDER BY Badges DESC
