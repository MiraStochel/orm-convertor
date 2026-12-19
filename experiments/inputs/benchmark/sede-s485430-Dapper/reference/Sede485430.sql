SELECT  TOP 100
   Id,
   DisplayName,
   Reputation,
   WebsiteUrl,
   Location
FROM
   {{schema}}.Users
WHERE
    Location like N'%Morgantown%' 
ORDER BY
   reputation DESC
