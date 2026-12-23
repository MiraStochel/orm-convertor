SELECT ct.Contents AS Goods, v.ShipperId AS ShipperId
FROM {{schema}}.Containers AS ct
INNER JOIN {{schema}}.Voyages AS v ON v.PortId = ct.PortId AND v.VoyageId = ct.VoyageId
WHERE v.ShipperId > 0
