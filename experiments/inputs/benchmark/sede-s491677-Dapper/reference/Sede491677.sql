SELECT  
    TOP 10
    DisplayName as [User],
    Count(Posts.Id) AS Questions
FROM
    {{schema}}.Posts
  INNER JOIN
    {{schema}}.Users ON Users.Id = OwnerUserId
WHERE 
    PostTypeId = 2
GROUP BY
    Users.Id, DisplayName
ORDER BY
    [Questions] DESC
