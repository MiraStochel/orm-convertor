SELECT 
    *
FROM
    {{schema}}.Users
WHERE
    LOWER(Location) LIKE '%india%'
    OR UPPER(Location) LIKE '%INDIA%'
    or Location like '%India%'
    AND Reputation >= 1000
ORDER BY
    Reputation DESC;
