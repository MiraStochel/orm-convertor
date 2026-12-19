SELECT  AVG(p.Score * 1.0) Score
from {{schema}}.Posts p
LEFT JOIN {{schema}}.Votes v ON v.PostID = p.ID AND v.VoteTypeID = 8
WHERE p.PostTypeID=1 AND v.CreationDate IS NULL
