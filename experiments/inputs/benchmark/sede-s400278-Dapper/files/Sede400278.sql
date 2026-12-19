SELECT 
  DateAdd(m, Month(Date), '2010-12-01') As [Month],
  Count(Id) As [Scholar]
From
  {{schema}}.Badges
Where
  Year(Date) = 2011 And
  Name = 'Scholar'
Group By
  Month(Date)
Order By
  Month(Date);
