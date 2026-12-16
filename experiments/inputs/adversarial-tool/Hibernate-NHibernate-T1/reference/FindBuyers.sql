SELECT p.PartyId, p.Name, p.CreditLimit
FROM {{schema}}.ShopParties AS p
WHERE p.PartyType = 'B'
