SELECT  TOP 2 q.id, 
             q.title, 
             q.body           q_body, 
             q.parentid       qpid, 
             q.acceptedanswerid, 
             q.score          q_score, 
             q.answercount, 
             q.tags, 
             q.viewcount, 
             answers.parentid aa_pid, 
             answers.id       aa_id, 
             answers.body     aa_body, 
             answers.score    AS aa_score, 
             answers.posttypeid 
FROM {{schema}}.posts answers 
  INNER JOIN {{schema}}.posts q 
    ON answers.parentid = q.id 
WHERE  (answers.id = q.acceptedanswerid)
