SELECT  Count(Id) as QuestionAnswered from {{schema}}.Posts

where 
PostTypeId = 2 and CreationDate between '2017-07-01' and '2017-07-31'
