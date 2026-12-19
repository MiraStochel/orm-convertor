SELECT  
    Id,
    PostTypeId,
    AcceptedAnswerId,
    AnswerCount,
    CreationDate,
    Score,
    LEN(Body) AS QLength
from {{schema}}.Posts
where PostTypeId = 2
order by CreationDate DESC
