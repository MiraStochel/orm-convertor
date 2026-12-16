-- Shop.Infrastructure.EncryptedStringType (outside the input) stores the UTF-8 text as Base64 and reads it back
SELECT c.CustomerId, c.Name, x.Email
FROM {{schema}}.ShopCustomers AS c
CROSS APPLY (SELECT CAST(CAST(N'' AS XML).value('xs:base64Binary(sql:column("c.Email"))', 'VARBINARY(200)') AS VARCHAR(200)) AS Email) AS x
WHERE x.Email = @email
