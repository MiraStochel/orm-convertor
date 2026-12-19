SELECT  TOP 100
    DisplayName,
    Reputation,
    Location
FROM
    {{schema}}.Users
WHERE
   LOWER(Location) LIKE '%india%'
    OR UPPER(Location) LIKE '%IND'
ORDER BY
    Reputation DESC;
