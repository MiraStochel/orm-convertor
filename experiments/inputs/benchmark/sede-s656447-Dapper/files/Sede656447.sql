SELECT  S.BumpCount, MIN(S.FirstBump) AS EarliestBump, MAX(S.LastBump) AS LatestBump
  FROM (SELECT P.ID, B.BumpCount, B.FirstBump, B.LastBump, P.Title
          FROM {{schema}}.Posts AS P
          JOIN (SELECT H.PostID, COUNT(*) AS BumpCount,
                       MIN(H.CreationDate) AS FirstBump,
                       MAX(H.CreationDate) AS LastBump
                  FROM {{schema}}.PostHistory AS H
                 WHERE PostHistoryTypeID  = 50
                 GROUP BY PostID
               ) AS B
            ON P.ID = B.PostID
       ) AS S
 GROUP BY S.BumpCount
 ORDER BY S.BumpCount;
