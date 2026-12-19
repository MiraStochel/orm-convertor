SELECT  *
  from {{schema}}.Users
 where lower(location) like ('%' + @country + '%')
 order by Reputation desc
