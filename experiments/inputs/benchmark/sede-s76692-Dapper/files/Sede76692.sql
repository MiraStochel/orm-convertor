WITH  repPerPostUser as
(
  SELECT 
      u.id,
      CAST (u.Reputation as decimal(15,5)) / 
        CAST (CASE 
                WHEN COUNT(p.id) = 0 THEN 1 
                ELSE COUNT(p.id) 
                END AS decimal(15,5)) RepPerPost
              
          

  FROM
    {{schema}}.users u
    INNER JOIN {{schema}}.posts p
    ON u.id = p.OwnerUserId
  GROUP BY
    u.id, u.reputation
)
SELECT
  AVG(RepPerPost) Mean_RepPerPost,
  MAX(RepPerPost) Max_RepPerPost,
  MIN(RepPerPost) Min_RepPerPost,
  STDEV(RepPerPost) Std_Dev_RepPerPost
FROM
  repPerPostUser
