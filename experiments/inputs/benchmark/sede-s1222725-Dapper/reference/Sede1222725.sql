SELECT  DISTINCT
  u.DisplayName
  ,CONCAT('https://stackoverflow.com/users/',p.OwnerUserId) AS profile_link
  --,t.TagName
FROM {{schema}}.Tags AS t
INNER JOIN
  {{schema}}.PostTags AS pt
  ON pt.TagId = t.Id
INNER JOIN
  {{schema}}.Posts AS p
  ON pt.PostId = p.Id
INNER JOIN
  {{schema}}.Users AS u
  ON p.OwnerUserId = u.Id
  AND LOWER(u.Location) LIKE '%moscow%'
    /*AND (LOWER(u.Location) LIKE '%russia%'
    OR LOWER(u.Location) LIKE '%россия%')*/
WHERE
  t.TagName IN
  ('dynamics-crm',
   'microsoft-dynamics',
   'dynamics-crm-2011',
   'dynamics-crm-4')
  
  /*(t.TagName LIKE '%dynamics-crm-2011%'
  OR t.TagName LIKE '%dynamics-crm%'
  OR t.TagName LIKE '%microsoft-dynamics%')*/
