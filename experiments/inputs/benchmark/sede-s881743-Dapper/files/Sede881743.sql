SELECT  * from {{schema}}.Posts where CreationDate >= @MinDate and CreationDate <= @MaxDate and Tags IS NOT NULL
-- MinDate: The minimum date chosen for the data
-- MaxDate: The maximum date chosen for the data
