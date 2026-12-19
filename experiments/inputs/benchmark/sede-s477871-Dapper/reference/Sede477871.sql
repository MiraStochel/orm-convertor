SELECT  location, Count(*) as pop from {{schema}}.Users
  where location like ('%' + @Location + '%')
  group by location
  order by pop DESC
