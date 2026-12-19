SELECT 
  Users.Reputation,
  CONVERT(DECIMAL(10,1),COUNT(DISTINCT questions.Id))/CONVERT(DECIMAL(10,1),COUNT(DISTINCT answers.Id)) AS QuestionsPerAnswer
FROM
  {{schema}}.Users
INNER JOIN
  {{schema}}.Posts questions
  ON Users.Id = questions.OwnerUserId AND questions.PostTypeId = 1
INNER JOIN
  {{schema}}.Posts answers
  ON Users.Id = answers.OwnerUserId AND answers.PostTypeId = 2
GROUP BY 
  Users.Id, Users.Reputation
ORDER BY
  Users.Reputation DESC
