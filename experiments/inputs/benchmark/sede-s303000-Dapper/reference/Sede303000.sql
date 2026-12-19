SELECT  *
FROM
    {{schema}}.Users
WHERE
    Reputation >= 100000
ORDER BY
    Reputation DESC;
