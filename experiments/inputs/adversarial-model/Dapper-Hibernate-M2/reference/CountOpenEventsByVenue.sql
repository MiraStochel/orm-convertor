SELECT e.VenueId, COUNT(*) AS Events
FROM {{schema}}.Events AS e
WHERE e.IsCancelled = 0
GROUP BY e.VenueId
