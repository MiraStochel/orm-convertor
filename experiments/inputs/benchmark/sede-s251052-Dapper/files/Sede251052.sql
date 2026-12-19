SELECT  * from {{schema}}.Users where Reputation > @Points and  WebsiteUrl <> '' and
    LOWER(Location) LIKE ('%' + @Location + '%')
    ORDER BY Reputation;
