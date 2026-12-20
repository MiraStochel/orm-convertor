SELECT  
        BH.*,
    'http://stackoverflow.com/questions/' + CONVERT(varchar,BH.PostID) + '/' AS PostLink,
        Posts.*
FROM
        (SELECT
                PH.PostId,
                MAX(PH.CreationDate) AS LastBump,
                COUNT(1) AS BumpCount,
                (SELECT Max(CreationDate) AS AnswerDate FROM {{schema}}.Posts AP WHERE AP.ParentID=PH.PostId AND AP.Score=0) AS LastAnswer
        FROM
                {{schema}}.PostHistory PH
        GROUP BY
                PostId) BH
LEFT JOIN
        {{schema}}.Posts ON Posts.Id=BH.PostId
WHERE 
        Posts.AcceptedAnswerID IS NULL
        AND Posts.Score>=0
        AND NOT EXISTS (SELECT * FROM {{schema}}.Posts AP WHERE AP.ParentID=Posts.Id AND AP.Score>0)
        AND BH.BumpCount>1
ORDER BY
        BumpCount DESC,
        Score DESC
