SELECT  TOP 100 *, CASE WHEN Voter = 9140 THEN 1 ELSE 0 END AS b FROM (
  SELECT JSON_VALUE(Text, '$.Voters[0].Id') AS Voter, Id, CreationDate
  FROM {{schema}}.PostHistory
  WHERE PostHistoryTypeId IN (10, 11)

  UNION

  SELECT JSON_VALUE(Text, '$.Voters[1].Id') AS Voter, Id, CreationDate
  FROM {{schema}}.PostHistory
  WHERE PostHistoryTypeId IN (10, 11)

  UNION

  SELECT JSON_VALUE(Text, '$.Voters[2].Id') AS Voter, Id, CreationDate
  FROM {{schema}}.PostHistory
  WHERE PostHistoryTypeId IN (10, 11)

  UNION

  SELECT JSON_VALUE(Text, '$.Voters[3].Id') AS Voter, Id, CreationDate
  FROM {{schema}}.PostHistory
  WHERE PostHistoryTypeId IN (10, 11)

  UNION

  SELECT JSON_VALUE(Text, '$.Voters[4].Id') AS Voter, Id, CreationDate
  FROM {{schema}}.PostHistory
  WHERE PostHistoryTypeId IN (10, 11)) p
WHERE Id IS NOT NULL;
