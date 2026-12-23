SELECT ct.PortId, ct.VoyageId, ct.SlotNumber, ct.CargoId, ct.Contents, ct.Pieces, ct.Weight
FROM {{schema}}.Containers AS ct
WHERE (ct.Pieces > 4 OR ct.Weight >= 250.5) AND ct.Contents IS NOT NULL AND NOT (ct.CargoId = 2)
