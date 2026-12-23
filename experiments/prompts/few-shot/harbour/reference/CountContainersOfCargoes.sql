SELECT ct.CargoId AS CargoId, SUM(ct.Pieces) AS PieceCount, COUNT(*) AS ContainerCount
FROM {{schema}}.Containers AS ct
GROUP BY ct.CargoId
HAVING SUM(ct.Pieces) > 12
