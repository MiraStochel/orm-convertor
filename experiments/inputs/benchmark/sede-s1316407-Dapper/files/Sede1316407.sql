SELECT 
  SUM(CASE WHEN Text LIKE '[ABCDEFGHIJKLMNOPQRSTUVWXYZ]%' THEN 1 ELSE 0 END) AS 'Upper',
  SUM(CASE WHEN Text LIKE '[abcdefghijklmnopqrstuvwxyz]%' THEN 1 ELSE 0 END) AS 'Lower'
  FROM {{schema}}.PostHistory
  WHERE PostHistoryTypeId = 2
